using System.Text.Json.Serialization;

namespace SafeCleaner.Models;

public class CleanupHistoryEntry
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public DateTime Date { get; set; } = DateTime.Now;
    public string CleanupType { get; set; } = "Deep Clean";
    public long BytesRecovered { get; set; }
    public int FilesRemoved { get; set; }
    public TimeSpan Duration { get; set; }
    public CleanupStatus Status { get; set; } = CleanupStatus.Success;

    [JsonIgnore]
    public string FormattedDate => Date.ToString("MMM dd, yyyy • HH:mm");

    [JsonIgnore]
    public string FormattedDuration
    {
        get
        {
            if (Duration.TotalMinutes >= 1)
                return $"{(int)Duration.TotalMinutes}m {Duration.Seconds}s";
            return $"{Duration.Seconds}s";
        }
    }

    [JsonIgnore]
    public string StatusText => Status switch
    {
        CleanupStatus.Success => "Success",
        CleanupStatus.Partial => "Partial",
        CleanupStatus.Failed => "Failed",
        CleanupStatus.Cancelled => "Cancelled",
        _ => "Unknown"
    };
}
