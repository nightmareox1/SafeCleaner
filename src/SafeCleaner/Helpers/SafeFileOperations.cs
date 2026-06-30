using Microsoft.Extensions.Logging;

namespace SafeCleaner.Helpers;

/// <summary>
/// Safe wrappers around file system operations. Every delete goes through here.
/// Validates path safety, handles access errors, and logs all operations.
/// </summary>
public static class SafeFileOperations
{
    public static (bool Success, long BytesFreed) TryDeleteFile(string filePath, ILogger? logger = null)
    {
        if (!PathValidator.IsPathSafe(filePath))
        {
            logger?.LogWarning("BLOCKED: Attempted to delete file outside safe paths: {Path}", filePath);
            return (false, 0);
        }

        try
        {
            if (!File.Exists(filePath))
                return (false, 0);

            var fileInfo = new FileInfo(filePath);
            var size = fileInfo.Length;

            // Clear read-only attribute if set
            if (fileInfo.IsReadOnly)
                fileInfo.IsReadOnly = false;

            File.Delete(filePath);
            logger?.LogInformation("Deleted file: {Path} ({Size} bytes)", filePath, size);
            return (true, size);
        }
        catch (UnauthorizedAccessException)
        {
            logger?.LogWarning("Access denied: {Path}", filePath);
            return (false, 0);
        }
        catch (IOException ex)
        {
            logger?.LogWarning("IO error deleting {Path}: {Message}", filePath, ex.Message);
            return (false, 0);
        }
        catch (Exception ex)
        {
            logger?.LogError(ex, "Unexpected error deleting {Path}", filePath);
            return (false, 0);
        }
    }

    public static (bool Success, long BytesFreed, int FilesRemoved) TryDeleteDirectory(
        string dirPath, bool recursive, ILogger? logger = null)
    {
        if (!PathValidator.IsPathSafe(dirPath))
        {
            logger?.LogWarning("BLOCKED: Attempted to delete directory outside safe paths: {Path}", dirPath);
            return (false, 0, 0);
        }

        try
        {
            if (!Directory.Exists(dirPath))
                return (false, 0, 0);

            long totalSize = 0;
            int fileCount = 0;

            if (recursive)
            {
                var dirInfo = new DirectoryInfo(dirPath);
                foreach (var file in dirInfo.EnumerateFiles("*", SearchOption.AllDirectories))
                {
                    try
                    {
                        totalSize += file.Length;
                        fileCount++;
                    }
                    catch { /* Skip inaccessible files during size calculation */ }
                }
            }

            Directory.Delete(dirPath, recursive);
            logger?.LogInformation("Deleted directory: {Path} ({Files} files, {Size} bytes)", dirPath, fileCount, totalSize);
            return (true, totalSize, fileCount);
        }
        catch (UnauthorizedAccessException)
        {
            logger?.LogWarning("Access denied to directory: {Path}", dirPath);
            return (false, 0, 0);
        }
        catch (IOException ex)
        {
            logger?.LogWarning("IO error deleting directory {Path}: {Message}", dirPath, ex.Message);
            return (false, 0, 0);
        }
        catch (Exception ex)
        {
            logger?.LogError(ex, "Unexpected error deleting directory {Path}", dirPath);
            return (false, 0, 0);
        }
    }

    /// <summary>
    /// Calculates the total size of a directory, handling access errors gracefully.
    /// </summary>
    public static (long TotalBytes, int FileCount) GetDirectorySize(string dirPath)
    {
        long totalSize = 0;
        int fileCount = 0;

        try
        {
            if (!Directory.Exists(dirPath))
                return (0, 0);

            var dirInfo = new DirectoryInfo(dirPath);
            foreach (var file in dirInfo.EnumerateFiles("*", SearchOption.AllDirectories))
            {
                try
                {
                    totalSize += file.Length;
                    fileCount++;
                }
                catch { /* Skip inaccessible files */ }
            }
        }
        catch { /* Directory inaccessible */ }

        return (totalSize, fileCount);
    }
}
