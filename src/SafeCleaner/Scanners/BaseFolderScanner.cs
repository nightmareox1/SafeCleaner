using System.IO;
using SafeCleaner.Helpers;
using SafeCleaner.Models;
using Microsoft.Extensions.Logging;

namespace SafeCleaner.Scanners;

/// <summary>
/// Base class for directory-based scanners with common scan/clean logic.
/// </summary>
public abstract class BaseFolderScanner : IScannerTarget
{
    protected readonly ILogger Logger;

    protected BaseFolderScanner(ILogger logger)
    {
        Logger = logger;
    }

    public abstract string CategoryId { get; }
    public abstract string CategoryName { get; }
    public abstract string IconGlyph { get; }

    /// <summary>
    /// Returns the directories to scan. Override in derived classes.
    /// </summary>
    protected abstract IEnumerable<string> GetTargetPaths();

    /// <summary>
    /// Optional file filter. Return true to include the file. Default includes all files.
    /// </summary>
    protected virtual bool ShouldIncludeFile(FileInfo file) => true;

    /// <summary>
    /// Optional search pattern. Default is "*".
    /// </summary>
    protected virtual string SearchPattern => "*";

    public virtual async Task<CleanupCategory> ScanAsync(IProgress<ScanProgress>? progress, CancellationToken ct)
    {
        var category = new CleanupCategory
        {
            Id = CategoryId,
            Name = CategoryName,
            IconGlyph = IconGlyph,
            Status = ScanStatus.Scanning
        };

        await Task.Run(() =>
        {
            foreach (var targetPath in GetTargetPaths())
            {
                ct.ThrowIfCancellationRequested();

                if (!Directory.Exists(targetPath))
                    continue;

                try
                {
                    var dirInfo = new DirectoryInfo(targetPath);
                    foreach (var file in dirInfo.EnumerateFiles(SearchPattern, SearchOption.AllDirectories))
                    {
                        ct.ThrowIfCancellationRequested();

                        try
                        {
                            if (!ShouldIncludeFile(file))
                                continue;

                            category.FilePaths.Add(file.FullName);
                            category.SizeBytes += file.Length;
                            category.FileCount++;

                            if (category.FileCount % 100 == 0)
                            {
                                progress?.Report(new ScanProgress
                                {
                                    CategoryId = CategoryId,
                                    CurrentPath = file.DirectoryName ?? targetPath,
                                    TotalSizeBytes = category.SizeBytes,
                                    FileCount = category.FileCount,
                                    Status = ScanStatus.Scanning
                                });
                            }
                        }
                        catch { /* Skip inaccessible files */ }
                    }
                }
                catch (UnauthorizedAccessException)
                {
                    Logger.LogWarning("Access denied to {Path}", targetPath);
                }
                catch (Exception ex) when (ex is not OperationCanceledException)
                {
                    Logger.LogWarning(ex, "Error scanning {Path}", targetPath);
                }
            }
        }, ct);

        category.Status = ScanStatus.Complete;

        progress?.Report(new ScanProgress
        {
            CategoryId = CategoryId,
            TotalSizeBytes = category.SizeBytes,
            FileCount = category.FileCount,
            Status = ScanStatus.Complete
        });

        return category;
    }

    public virtual async Task<CleanupCategoryResult> CleanAsync(IProgress<CleanProgress>? progress, CancellationToken ct)
    {
        var result = new CleanupCategoryResult
        {
            CategoryId = CategoryId,
            CategoryName = CategoryName
        };

        // First scan to get file list if not already scanned
        var category = await ScanAsync(null, ct);

        await Task.Run(() =>
        {
            foreach (var filePath in category.FilePaths)
            {
                ct.ThrowIfCancellationRequested();

                var (success, bytesFreed) = SafeFileOperations.TryDeleteFile(filePath, Logger);
                if (success)
                {
                    result.FilesRemoved++;
                    result.BytesRecovered += bytesFreed;
                }
                else
                {
                    result.FilesSkipped++;
                }

                progress?.Report(new CleanProgress
                {
                    CategoryId = CategoryId,
                    CurrentOperation = $"Cleaning {CategoryName}...",
                    FilesRemoved = result.FilesRemoved,
                    BytesRecovered = result.BytesRecovered
                });
            }

            // Try to remove empty subdirectories
            foreach (var targetPath in GetTargetPaths())
            {
                if (!Directory.Exists(targetPath)) continue;

                try
                {
                    foreach (var dir in Directory.GetDirectories(targetPath, "*", SearchOption.AllDirectories)
                        .OrderByDescending(d => d.Length)) // Deepest first
                    {
                        try
                        {
                            if (Directory.Exists(dir) && !Directory.EnumerateFileSystemEntries(dir).Any())
                            {
                                if (PathValidator.IsPathSafe(dir))
                                    Directory.Delete(dir);
                            }
                        }
                        catch { /* Skip directories that can't be removed */ }
                    }
                }
                catch { /* Skip inaccessible directories */ }
            }
        }, ct);

        return result;
    }
}
