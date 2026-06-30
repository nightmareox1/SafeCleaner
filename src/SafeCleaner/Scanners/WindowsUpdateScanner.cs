using Microsoft.Extensions.Logging;

namespace SafeCleaner.Scanners;

public class WindowsUpdateScanner : BaseFolderScanner
{
    public WindowsUpdateScanner(ILogger<WindowsUpdateScanner> logger) : base(logger) { }

    public override string CategoryId => "windows_update";
    public override string CategoryName => "Windows Update Cache";
    public override string IconGlyph => "\uE895";

    protected override IEnumerable<string> GetTargetPaths()
    {
        yield return Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.Windows),
            "SoftwareDistribution", "Download");
    }
}
