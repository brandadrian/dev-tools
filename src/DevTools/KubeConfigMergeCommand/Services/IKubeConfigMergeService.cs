namespace DevTools.KubeConfigMergeCommand.Services;

using Models;

public interface IKubeConfigMergeService
{
    /// <summary>
    /// Merges .yaml kubeconfig files from a directory into a single configuration.
    /// </summary>
    Task<MergeResult> MergeConfigsAsync(string configDirectory, CancellationToken cancellationToken = default);
}
