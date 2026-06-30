namespace SafeCleaner.Constants;

public static class AppConstants
{
    public const string AppName = "SafeCleaner";
    public const string AppVersion = "1.0.0";
    public const string AppDeveloper = "SafeCleaner Team";
    public const string AppLicense = "MIT License";
    public const string AppDescription = "A safe, lightweight Windows cleaning utility";
    public const string PrivacyPolicy = "SafeCleaner does not collect, transmit, or share any personal data. All operations are performed locally on your machine. No telemetry, no analytics, no network connections.";

    public static readonly string AppDataPath = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), AppName);

    public static readonly string SettingsFilePath = Path.Combine(AppDataPath, "settings.json");
    public static readonly string HistoryFilePath = Path.Combine(AppDataPath, "history.json");
    public static readonly string LogsDirectory = Path.Combine(AppDataPath, "logs");
}
