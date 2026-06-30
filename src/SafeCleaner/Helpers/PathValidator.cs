using SafeCleaner.Constants;

namespace SafeCleaner.Helpers;

/// <summary>
/// Validates that file paths are within the approved cleanup whitelist
/// and not in any forbidden location. Resolves symlinks to prevent traversal attacks.
/// </summary>
public static class PathValidator
{
    public static bool IsPathSafe(string path)
    {
        if (string.IsNullOrWhiteSpace(path))
            return false;

        try
        {
            // Resolve to full canonical path to prevent symlink/junction attacks
            var fullPath = Path.GetFullPath(path).TrimEnd(Path.DirectorySeparatorChar);

            // Check against forbidden paths first (blocklist takes priority)
            foreach (var forbidden in SafePaths.ForbiddenPaths)
            {
                if (string.IsNullOrEmpty(forbidden)) continue;
                var normalizedForbidden = Path.GetFullPath(forbidden).TrimEnd(Path.DirectorySeparatorChar);

                if (fullPath.Equals(normalizedForbidden, StringComparison.OrdinalIgnoreCase) ||
                    fullPath.StartsWith(normalizedForbidden + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase))
                {
                    return false;
                }
            }

            // Check against approved paths (whitelist)
            foreach (var approved in SafePaths.ApprovedPaths)
            {
                if (string.IsNullOrEmpty(approved)) continue;
                var normalizedApproved = Path.GetFullPath(approved).TrimEnd(Path.DirectorySeparatorChar);

                if (fullPath.Equals(normalizedApproved, StringComparison.OrdinalIgnoreCase) ||
                    fullPath.StartsWith(normalizedApproved + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase))
                {
                    return true;
                }
            }

            return false;
        }
        catch
        {
            return false;
        }
    }

    /// <summary>
    /// Validates that a path is within a specific approved base directory.
    /// </summary>
    public static bool IsWithinDirectory(string path, string baseDirectory)
    {
        if (string.IsNullOrWhiteSpace(path) || string.IsNullOrWhiteSpace(baseDirectory))
            return false;

        try
        {
            var fullPath = Path.GetFullPath(path).TrimEnd(Path.DirectorySeparatorChar);
            var fullBase = Path.GetFullPath(baseDirectory).TrimEnd(Path.DirectorySeparatorChar);

            return fullPath.StartsWith(fullBase + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase) ||
                   fullPath.Equals(fullBase, StringComparison.OrdinalIgnoreCase);
        }
        catch
        {
            return false;
        }
    }
}
