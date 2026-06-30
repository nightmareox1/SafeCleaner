namespace SafeCleaner.Constants;

/// <summary>
/// Whitelist of approved cleanup paths. Every delete operation MUST validate against this list.
/// This is the core safety mechanism — no file outside these paths can ever be deleted.
/// </summary>
public static class SafePaths
{
    private static readonly string UserTemp = Path.GetTempPath().TrimEnd(Path.DirectorySeparatorChar);
    private static readonly string WindowsTemp = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Windows), "Temp");
    private static readonly string LocalAppData = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
    private static readonly string WindowsDir = Environment.GetFolderPath(Environment.SpecialFolder.Windows);

    public static readonly string[] ApprovedPaths =
    [
        // User temp files
        UserTemp,

        // Windows temp files
        WindowsTemp,

        // Thumbnail cache
        Path.Combine(LocalAppData, "Microsoft", "Windows", "Explorer"),

        // Windows Update download cache
        Path.Combine(WindowsDir, "SoftwareDistribution", "Download"),

        // Delivery Optimization cache
        Path.Combine(WindowsDir, "ServiceProfiles", "NetworkService", "AppData", "Local",
            "Microsoft", "Windows", "DeliveryOptimization", "Cache"),

        // DirectX Shader cache
        Path.Combine(LocalAppData, "D3DSCache"),

        // NVIDIA Shader caches
        Path.Combine(LocalAppData, "NVIDIA", "DXCache"),
        Path.Combine(LocalAppData, "NVIDIA", "GLCache"),

        // Browser caches — Chrome
        Path.Combine(LocalAppData, "Google", "Chrome", "User Data"),

        // Browser caches — Edge
        Path.Combine(LocalAppData, "Microsoft", "Edge", "User Data"),

        // Browser caches — Firefox
        Path.Combine(LocalAppData, "Mozilla", "Firefox", "Profiles"),

        // Browser caches — Brave
        Path.Combine(LocalAppData, "BraveSoftware", "Brave-Browser", "User Data"),

        // Browser caches — Opera
        Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "Opera Software", "Opera Stable"),

        // Temporary log files
        Path.Combine(WindowsDir, "Logs"),

        // Crash dumps
        Path.Combine(LocalAppData, "CrashDumps"),
        Path.Combine(WindowsDir, "Minidump"),

        // Windows Error Reporting temp
        Path.Combine(LocalAppData, "Microsoft", "Windows", "WER"),
        Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData),
            "Microsoft", "Windows", "WER"),
    ];

    /// <summary>
    /// Paths that must NEVER be deleted — acts as an explicit blocklist for extra safety.
    /// </summary>
    public static readonly string[] ForbiddenPaths =
    [
        Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
        Environment.GetFolderPath(Environment.SpecialFolder.MyPictures),
        Environment.GetFolderPath(Environment.SpecialFolder.MyVideos),
        Environment.GetFolderPath(Environment.SpecialFolder.MyMusic),
        Environment.GetFolderPath(Environment.SpecialFolder.Desktop),
        Path.Combine(WindowsDir, "System32"),
        Path.Combine(WindowsDir, "SysWOW64"),
        Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles)),
        Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFilesX86)),
        @"C:\Boot",
        @"C:\Recovery",
    ];
}
