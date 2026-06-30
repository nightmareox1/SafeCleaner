using System.IO;
using Microsoft.Extensions.Logging;

namespace SafeCleaner.Scanners;

public class TempLogScanner : BaseFolderScanner
{
    public TempLogScanner(ILogger<TempLogScanner> logger) : base(logger) { }

    public override string CategoryId => "temp_logs";
    public override string CategoryName => "Temporary Logs";
    public override string IconGlyph => "\uE7C3";

    protected override IEnumerable<string> GetTargetPaths()
    {
        yield return Path.GetTempPath().TrimEnd(Path.DirectorySeparatorChar);
        yield return Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.Windows), "Logs");
    }

    protected override bool ShouldIncludeFile(FileInfo file)
    {
        var ext = file.Extension.ToLowerInvariant();
        if (ext != ".log" && ext != ".tmp" && ext != ".etl")
            return false;

        // Only include log files older than 24 hours to avoid deleting active logs
        return file.LastWriteTime < DateTime.Now.AddHours(-24);
    }
}
