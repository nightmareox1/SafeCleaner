namespace SafeCleaner.Models;

public enum ScanStatus
{
    Pending,
    Scanning,
    Complete,
    Error,
    Skipped
}

public class CleanupCategory
{
    public string Id { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string IconGlyph { get; set; } = string.Empty;
    public long SizeBytes { get; set; }
    public int FileCount { get; set; }
    public bool IsSelected { get; set; } = true;
    public ScanStatus Status { get; set; } = ScanStatus.Pending;
    public List<string> FilePaths { get; set; } = [];
    public List<string> DirectoryPaths { get; set; } = [];
    public string StatusText => Status switch
    {
        ScanStatus.Pending => "Pending scan...",
        ScanStatus.Scanning => "Scanning...",
        ScanStatus.Complete => "Analysis complete",
        ScanStatus.Error => "Error during scan",
        ScanStatus.Skipped => "Skipped",
        _ => string.Empty
    };
}
