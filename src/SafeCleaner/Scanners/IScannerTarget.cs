using SafeCleaner.Models;

namespace SafeCleaner.Scanners;

/// <summary>
/// Interface for individual cleanup target scanners.
/// Each implementation scans a specific safe location and can clean it.
/// </summary>
public interface IScannerTarget
{
    string CategoryId { get; }
    string CategoryName { get; }
    string IconGlyph { get; }
    Task<CleanupCategory> ScanAsync(IProgress<ScanProgress>? progress, CancellationToken ct);
    Task<CleanupCategoryResult> CleanAsync(IProgress<CleanProgress>? progress, CancellationToken ct);
}
