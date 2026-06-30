using System.IO;
using Microsoft.Extensions.Logging;

namespace SafeCleaner.Scanners;

public class ThumbnailCacheScanner : BaseFolderScanner
{
    public ThumbnailCacheScanner(ILogger<ThumbnailCacheScanner> logger) : base(logger) { }

    public override string CategoryId => "thumbnail_cache";
    public override string CategoryName => "Thumbnail Cache";
    public override string IconGlyph => "\uEB9F";

    protected override IEnumerable<string> GetTargetPaths()
    {
        yield return Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "Microsoft", "Windows", "Explorer");
    }

    protected override bool ShouldIncludeFile(FileInfo file)
    {
        // Only target thumbcache files and icon cache
        var name = file.Name.ToLowerInvariant();
        return name.StartsWith("thumbcache_") ||
               name.StartsWith("iconcache_") ||
               name == "thumbcache_idx.db";
    }
}
