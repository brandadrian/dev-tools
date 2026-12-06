using DevTools.KubeConfigMergeCommand;
using DevTools.KubeConfigMergeCommand.Models;
using DevTools.KubeConfigMergeCommand.Services;
using MergeCommand = DevTools.KubeConfigMergeCommand.Commands.KubeConfigMergeCommand;

namespace DevTools.Tests.KubeConfigMergeCommand;

public class KubeConfigMergeTests
{
    [Fact]
    public async Task Command_PassesOneDirectoryToService_ShouldSucceed()
    {
        // Arrange
        var service = new RecordingMergeService();
        var command = new MergeCommand(new KubeConfigMergeCommandProcessor(service));
        var parseResult = command.Parse(["--config", "my configs"]);

        // Act & Assert
        Assert.Empty(parseResult.Errors);
        Assert.Equal(0, await parseResult.InvokeAsync());
        Assert.Equal("my configs", service.Directory);
    }

    [Fact]
    public void Command_PassesNoOrMultipleDirectories_ShouldFail()
    {
        // Arrange
        var command = new MergeCommand(new KubeConfigMergeCommandProcessor(new RecordingMergeService()));

        // Act & Assert
        Assert.NotEmpty(command.Parse([]).Errors);
        Assert.NotEmpty(command.Parse(["--config"]).Errors);
        Assert.NotEmpty(command.Parse(["--config", "one", "two"]).Errors);
        Assert.NotEmpty(command.Parse(["--config", "one", "--config", "two"]).Errors);
    }

    [Fact]
    public async Task MergeConfigsAsync_PassesFileInsteadOfDirectory_ShouldFail()
    {
        // Arrange
        var directory = Directory.CreateTempSubdirectory();
        try
        {
            var file = Path.Combine(directory.FullName, "config.yaml");
            await File.WriteAllTextAsync(file, "");

            // Act
            var result = await new KubeConfigMergeService().MergeConfigsAsync(file);

            // Assert
            Assert.False(result.Success);
            Assert.Contains("directory not found", result.ErrorMessage);
        }
        finally
        {
            directory.Delete(true);
        }
    }

    [Fact]
    public async Task MergeConfigsAsync_PassesOtherExtensionsAndNestedFiles_ShouldSucceed()
    {
        // Arrange
        var directory = Directory.CreateTempSubdirectory();
        try
        {
            await File.WriteAllTextAsync(Path.Combine(directory.FullName, "config.yml"), "");
            await File.WriteAllTextAsync(Path.Combine(directory.FullName, "config.yaml.txt"), "");
            var nested = directory.CreateSubdirectory("nested");
            await File.WriteAllTextAsync(Path.Combine(nested.FullName, "config.yaml"), "");

            // Act
            var result = await new KubeConfigMergeService().MergeConfigsAsync(directory.FullName);

            // Assert
            Assert.False(result.Success);
            Assert.Contains("No .yaml kubeconfig files found", result.ErrorMessage);
        }
        finally
        {
            directory.Delete(true);
        }
    }

    private sealed class RecordingMergeService : IKubeConfigMergeService
    {
        public string? Directory { get; private set; }

        public Task<MergeResult> MergeConfigsAsync(string configDirectory, CancellationToken cancellationToken = default)
        {
            Directory = configDirectory;
            return Task.FromResult(new MergeResult { Success = true });
        }
    }
}
