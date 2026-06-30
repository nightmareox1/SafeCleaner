namespace SafeCleaner.Models;

public class CleanupResult
{
    public long BytesRecovered { get; set; }
    public int FilesRemoved { get; set; }
    public TimeSpan Duration { get; set; }
    public DateTime CleanupDate { get; set; } = DateTime.Now;
    public string CleanupType { get; set; } = "Deep Clean";
    public CleanupStatus Status { get; set; } = CleanupStatus.Success;
    public List<CleanupCategoryResult> CategoryResults { get; set; } = [];
    public List<string> Errors { get; set; } = [];
}

public class CleanupCategoryResult
{
    public string CategoryId { get; set; } = string.Empty;
    public string CategoryName { get; set; } = string.Empty;
    public long BytesRecovered { get; set; }
    public int FilesRemoved { get; set; }
    public int FilesSkipped { get; set; }
    public List<string> Errors { get; set; } = [];
}

public enum CleanupStatus
{
    Success,
    Partial,
    Failed,
    Cancelled
}
