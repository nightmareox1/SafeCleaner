using System.IO;
using Microsoft.Extensions.Logging;

namespace SafeCleaner.Scanners;

public class CrashDumpScanner : BaseFolderScanner
{
    public CrashDumpScanner(ILogger<CrashDumpScanner> logger) : base(logger) { }

    public override string CategoryId => "crash_dumps";
    public override string CategoryName => "Crash Dumps";
    public override string IconGlyph => "\uE783";

    protected override IEnumerable<string> GetTargetPaths()
    {
        yield return Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "CrashDumps");

        yield return Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.Windows),
            "Minidump");

        // Windows Error Reporting temp files
        yield return Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "Microsoft", "Windows", "WER");
    }

    protected override bool ShouldIncludeFile(FileInfo file)
    {
        var ext = file.Extension.ToLowerInvariant();
        return ext is ".dmp" or ".mdmp" or ".hdmp" or ".wer";
    }
}
