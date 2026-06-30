using System.Diagnostics;
using SafeCleaner.Helpers;
using SafeCleaner.Models;
using Microsoft.Extensions.Logging;

namespace SafeCleaner.Scanners;

/// <summary>
/// Scans browser cache directories. Only scans caches when the browser is not running.
/// Supports Chrome, Edge, Firefox, Brave, Opera.
/// </summary>
public class BrowserCacheScanner : IScannerTarget
{
    private readonly ILogger<BrowserCacheScanner> _logger;

    public BrowserCacheScanner(ILogger<BrowserCacheScanner> logger) => _logger = logger;

    public string CategoryId => "browser_cache";
    public string CategoryName => "Browser Cache";
    public string IconGlyph => "\uE774";

    private record BrowserInfo(string Name, string ProcessName, string[] CachePaths);

    private static IEnumerable<BrowserInfo> GetBrowsers()
    {
        var localAppData = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
        var appData = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);

        yield return new BrowserInfo("Chrome", "chrome",
        [
            Path.Combine(localAppData, "Google", "Chrome", "User Data", "Default", "Cache"),
            Path.Combine(localAppData, "Google", "Chrome", "User Data", "Default", "Code Cache"),
        ]);

        yield return new BrowserInfo("Edge", "msedge",
        [
            Path.Combine(localAppData, "Microsoft", "Edge", "User Data", "Default", "Cache"),
            Path.Combine(localAppData, "Microsoft", "Edge", "User Data", "Default", "Code Cache"),
        ]);

        yield return new BrowserInfo("Firefox", "firefox",
        [
            .. GetFirefoxCachePaths(localAppData)
        ]);

        yield return new BrowserInfo("Brave", "brave",
        [
            Path.Combine(localAppData, "BraveSoftware", "Brave-Browser", "User Data", "Default", "Cache"),
            Path.Combine(localAppData, "BraveSoftware", "Brave-Browser", "User Data", "Default", "Code Cache"),
        ]);

        yield return new BrowserInfo("Opera", "opera",
        [
            Path.Combine(appData, "Opera Software", "Opera Stable", "Cache"),
        ]);
    }

    private static IEnumerable<string> GetFirefoxCachePaths(string localAppData)
    {
        var profilesDir = Path.Combine(localAppData, "Mozilla", "Firefox", "Profiles");
        if (!Directory.Exists(profilesDir))
            yield break;

        string[] directories;
        try
        {
            directories = Directory.GetDirectories(profilesDir);
        }
        catch
        {
            yield break;
        }

        foreach (var profileDir in directories)
        {
            var cache2 = Path.Combine(profileDir, "cache2");
            if (Directory.Exists(cache2))
                yield return cache2;
        }
    }

    public async Task<CleanupCategory> ScanAsync(IProgress<ScanProgress>? progress, CancellationToken ct)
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
            foreach (var browser in GetBrowsers())
            {
                ct.ThrowIfCancellationRequested();

                // Skip if browser is running
                if (IsBrowserRunning(browser.ProcessName))
                {
                    _logger.LogInformation("Skipping {Browser} cache - browser is running", browser.Name);
                    continue;
                }

                foreach (var cachePath in browser.CachePaths)
                {
                    if (!Directory.Exists(cachePath)) continue;

                    try
                    {
                        var (size, count) = SafeFileOperations.GetDirectorySize(cachePath);
                        category.SizeBytes += size;
                        category.FileCount += count;
                        category.DirectoryPaths.Add(cachePath);

                        progress?.Report(new ScanProgress
                        {
                            CategoryId = CategoryId,
                            CurrentPath = $"Scanning {browser.Name} cache...",
                            TotalSizeBytes = category.SizeBytes,
                            FileCount = category.FileCount,
                            Status = ScanStatus.Scanning
                        });
                    }
                    catch (Exception ex)
                    {
                        _logger.LogWarning(ex, "Error scanning {Browser} cache at {Path}", browser.Name, cachePath);
                    }
                }
            }
        }, ct);

        category.Status = ScanStatus.Complete;
        return category;
    }

    public async Task<CleanupCategoryResult> CleanAsync(IProgress<CleanProgress>? progress, CancellationToken ct)
    {
        var result = new CleanupCategoryResult
        {
            CategoryId = CategoryId,
            CategoryName = CategoryName
        };

        await Task.Run(() =>
        {
            foreach (var browser in GetBrowsers())
            {
                ct.ThrowIfCancellationRequested();

                if (IsBrowserRunning(browser.ProcessName))
                {
                    _logger.LogInformation("Skipping {Browser} cleanup - browser is running", browser.Name);
                    result.Errors.Add($"{browser.Name} is running - skipped");
                    continue;
                }

                foreach (var cachePath in browser.CachePaths)
                {
                    if (!Directory.Exists(cachePath)) continue;

                    try
                    {
                        var dirInfo = new DirectoryInfo(cachePath);
                        foreach (var file in dirInfo.EnumerateFiles("*", SearchOption.AllDirectories))
                        {
                            ct.ThrowIfCancellationRequested();
                            var (success, bytes) = SafeFileOperations.TryDeleteFile(file.FullName, _logger);
                            if (success)
                            {
                                result.FilesRemoved++;
                                result.BytesRecovered += bytes;
                            }
                            else
                            {
                                result.FilesSkipped++;
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        _logger.LogWarning(ex, "Error cleaning {Browser} cache", browser.Name);
                        result.Errors.Add($"{browser.Name}: {ex.Message}");
                    }
                }
            }
        }, ct);

        return result;
    }

    private static bool IsBrowserRunning(string processName)
    {
        try
        {
            return Process.GetProcessesByName(processName).Length > 0;
        }
        catch
        {
            return false;
        }
    }
}
