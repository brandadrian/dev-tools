namespace DevTools.KubeConfigMergeCommand.Models;

public class MergeResult
{
    public bool Success { get; set; }

    public string OutputPath { get; set; } = string.Empty;

    public string? BackupPath { get; set; }

    public int MergedConfigCount { get; set; }

    public List<string> Contexts { get; set; } = [];

    public List<string> Clusters { get; set; } = [];

    public string? CurrentContext { get; set; }

    public string? ErrorMessage { get; set; }
}
