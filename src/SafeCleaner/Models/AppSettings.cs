namespace SafeCleaner.Models;

public class AppSettings
{
    public bool ConfirmBeforeCleaning { get; set; } = true;
    public bool CreateRestorePoint { get; set; } = false;
    public bool AutoCheckUpdates { get; set; } = true;
    public bool CleanupNotifications { get; set; } = true;

    // Configurable URLs for Support page
    public string PaypalDonationUrl { get; set; } = "https://www.paypal.com/donate/?hosted_button_id=PB566TQLHXPA2";
    public string GithubUrl { get; set; } = "https://github.com/safecleaner/safecleaner";
    public string BugReportUrl { get; set; } = "https://github.com/safecleaner/safecleaner/issues";
    public string FeatureSuggestUrl { get; set; } = "https://github.com/safecleaner/safecleaner/discussions";

    // Backup dictionary of disabled registry startup items: Key is AppName, Value is CommandPath
    public Dictionary<string, string> BackupDisabledStartupRegistry { get; set; } = [];

    public AppSettings Clone() => new()
    {
        ConfirmBeforeCleaning = ConfirmBeforeCleaning,
        CreateRestorePoint = CreateRestorePoint,
        AutoCheckUpdates = AutoCheckUpdates,
        CleanupNotifications = CleanupNotifications,
        PaypalDonationUrl = PaypalDonationUrl,
        GithubUrl = GithubUrl,
        BugReportUrl = BugReportUrl,
        FeatureSuggestUrl = FeatureSuggestUrl,
        BackupDisabledStartupRegistry = new Dictionary<string, string>(BackupDisabledStartupRegistry)
    };

    public static AppSettings Default => new();
}
