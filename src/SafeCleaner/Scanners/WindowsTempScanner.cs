using Microsoft.Extensions.Logging;

namespace SafeCleaner.Scanners;

public class WindowsTempScanner : BaseFolderScanner
{
    public WindowsTempScanner(ILogger<WindowsTempScanner> logger) : base(logger) { }

    public override string CategoryId => "windows_temp";
    public override string CategoryName => "Windows Temp";
    public override string IconGlyph => "\uE770";

    protected override IEnumerable<string> GetTargetPaths()
    {
        yield return Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.Windows), "Temp");
    }
}
