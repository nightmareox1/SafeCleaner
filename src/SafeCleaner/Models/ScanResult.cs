namespace SafeCleaner.Models;

public class ScanProgress
{
    public string CategoryId { get; set; } = string.Empty;
    public string CurrentPath { get; set; } = string.Empty;
    public long TotalSizeBytes { get; set; }
    public int FileCount { get; set; }
    public ScanStatus Status { get; set; }
}

public class CleanProgress
{
    public string CategoryId { get; set; } = string.Empty;
    public string CurrentOperation { get; set; } = string.Empty;
    public int FilesRemoved { get; set; }
    public long BytesRecovered { get; set; }
    public int TotalFiles { get; set; }
    public double Percentage => TotalFiles > 0 ? (double)FilesRemoved / TotalFiles * 100 : 0;
}

public class ScanResult
{
    public List<CleanupCategory> Categories { get; set; } = [];
    public long TotalRecoverableBytes => Categories.Sum(c => c.SizeBytes);
    public int TotalFileCount => Categories.Sum(c => c.FileCount);
    public DateTime ScanDate { get; set; } = DateTime.Now;
    public TimeSpan Duration { get; set; }
    public bool WasCancelled { get; set; }
}
