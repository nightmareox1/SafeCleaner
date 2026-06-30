using Microsoft.Extensions.Logging;

namespace SafeCleaner.Scanners;

public class UserTempScanner : BaseFolderScanner
{
    public UserTempScanner(ILogger<UserTempScanner> logger) : base(logger) { }

    public override string CategoryId => "user_temp";
    public override string CategoryName => "Temporary Files";
    public override string IconGlyph => "\uE74D";

    protected override IEnumerable<string> GetTargetPaths()
    {
        yield return Path.GetTempPath().TrimEnd(Path.DirectorySeparatorChar);
    }
}
