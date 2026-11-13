namespace DevTools.KubeConfigMergeCommand.Services;

using System.Diagnostics;
using Models;

public class KubeConfigMergeService : IKubeConfigMergeService
{
    public async Task<MergeResult> MergeConfigsAsync(string configDirectory, CancellationToken cancellationToken = default)
    {
        var result = new MergeResult();

        try
        {
            var expandedDirectory = Environment.ExpandEnvironmentVariables(configDirectory);

            if (!Directory.Exists(expandedDirectory))
            {
                result.ErrorMessage = $"Kubeconfig directory not found: {expandedDirectory}";
                return result;
            }

            var expandedPaths = Directory.EnumerateFiles(expandedDirectory)
                .Where(path => string.Equals(Path.GetExtension(path), ".yaml", StringComparison.OrdinalIgnoreCase))
                .OrderBy(path => path, StringComparer.Ordinal)
                .ToList();

            if (expandedPaths.Count == 0)
            {
                result.ErrorMessage = $"No .yaml kubeconfig files found in: {expandedDirectory}";
                return result;
            }

            var outputPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), ".kube", "config");
            outputPath = Environment.ExpandEnvironmentVariables(outputPath);

            var outputDir = Path.GetDirectoryName(outputPath);

            if (!Directory.Exists(outputDir))
            {
                Directory.CreateDirectory(outputDir!);
            }

            if (File.Exists(outputPath))
            {
                var timestamp = DateTime.Now.ToString("yyyyMMdd_HHmmss");
                result.BackupPath = $"{outputPath}.backup.{timestamp}";
                File.Copy(outputPath, result.BackupPath, true);
            }

            var mergeSuccess = await RunKubectlMergeAsync(expandedPaths, outputPath, cancellationToken);

            if (!mergeSuccess)
            {
                result.ErrorMessage = "Failed to merge kubeconfig files";
                return result;
            }

            result.Success = true;
            result.OutputPath = outputPath;
            result.MergedConfigCount = expandedPaths.Count;
        }
        catch (Exception ex)
        {
            result.ErrorMessage = $"Error during merge: {ex.Message}";
        }

        return result;
    }

    private static async Task<bool> RunKubectlMergeAsync(List<string> configPaths, string outputPath, CancellationToken cancellationToken)
    {
        var kubeconfigEnv = string.Join(Path.PathSeparator, configPaths);

        var processInfo = new ProcessStartInfo
        {
            FileName = "kubectl",
            Arguments = "config view --merge --flatten",
            UseShellExecute = false,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            CreateNoWindow = true,
            Environment = { ["KUBECONFIG"] = kubeconfigEnv }
        };

        try
        {
            using var process = Process.Start(processInfo);

            if (process is null)
            {
                return false;
            }

            var output = await process.StandardOutput.ReadToEndAsync(cancellationToken);
            await process.WaitForExitAsync(cancellationToken);

            if (process.ExitCode != 0 || string.IsNullOrWhiteSpace(output))
            {
                return false;
            }

            await File.WriteAllTextAsync(outputPath, output, cancellationToken);

            return true;
        }
        catch
        {
            return false;
        }
    }
}
