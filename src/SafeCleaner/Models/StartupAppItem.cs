namespace SafeCleaner.Models;

public class StartupAppItem
{
    public string Name { get; set; } = string.Empty;
    public string Command { get; set; } = string.Empty;
    public string LocationText { get; set; } = string.Empty;
    public bool IsEnabled { get; set; }
    public bool IsRegistry { get; set; }
    public string FilePath { get; set; } = string.Empty; // For shortcut file paths
}
