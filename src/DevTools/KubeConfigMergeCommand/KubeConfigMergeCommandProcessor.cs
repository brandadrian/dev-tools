namespace DevTools.KubeConfigMergeCommand;

using Services;

public class KubeConfigMergeCommandProcessor(IKubeConfigMergeService kubeConfigMergeService)
{
    public async Task<int> ExecuteAsync(string? configDirectory, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(configDirectory))
        {
            PrintColoredMessage("No kubeconfig directory provided", ConsoleColor.Red);
            return 1;
        }

        var mergeResult = await kubeConfigMergeService.MergeConfigsAsync(configDirectory, cancellationToken);

        if (mergeResult.Success)
        {
            PrintColoredMessage("\nKubeconfig merge completed successfully!", ConsoleColor.Green);
            Console.WriteLine();
            PrintColoredMessage("=== Merged Kubeconfig Summary ===", ConsoleColor.Cyan);
            Console.WriteLine($"  Output Path:     {mergeResult.OutputPath}");
            Console.WriteLine($"  Configs Merged:  {mergeResult.MergedConfigCount}");
            
            if (!string.IsNullOrEmpty(mergeResult.BackupPath))
            {
                Console.WriteLine($"  Backup Created:  {mergeResult.BackupPath}");
            }

            PrintColoredMessage("===================================", ConsoleColor.Cyan);
            Console.WriteLine();
            return 0;
        }

        PrintColoredMessage($"Merge failed: {mergeResult.ErrorMessage}", ConsoleColor.Red);
        return 1;
    }

    private static void PrintColoredMessage(string message, ConsoleColor color)
    {
        Console.ForegroundColor = color;
        Console.WriteLine(message);
        Console.ResetColor();
    }
}
