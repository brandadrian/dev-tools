using System.CommandLine;

namespace DevTools.KubeConfigMergeCommand.Commands;

public class KubeConfigMergeCommand : Command
{
    public KubeConfigMergeCommand(KubeConfigMergeCommandProcessor processor) : base("kube-merge", "Merge multiple kubeconfig files into a single configuration")
    {
        var configDirectoryOption = new Option<string>("--config")
        {
            Description = "Directory containing .yaml kubeconfig files to merge",
            Required = true
        };

        Add(configDirectoryOption);

        SetAction(async (parseResult, cancellationToken) =>
        {
            var configDirectory = parseResult.GetValue(configDirectoryOption);

            return await processor.ExecuteAsync(configDirectory, cancellationToken);
        });
    }
}

