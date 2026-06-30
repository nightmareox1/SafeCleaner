namespace SafeCleaner.Models;

public class StorageInfo
{
    public string DriveName { get; set; } = string.Empty;
    public string DriveLabel { get; set; } = string.Empty;
    public long TotalBytes { get; set; }
    public long UsedBytes { get; set; }
    public long FreeBytes { get; set; }
    public double UsedPercentage => TotalBytes > 0 ? (double)UsedBytes / TotalBytes * 100 : 0;
    public double FreePercentage => TotalBytes > 0 ? (double)FreeBytes / TotalBytes * 100 : 0;
}
