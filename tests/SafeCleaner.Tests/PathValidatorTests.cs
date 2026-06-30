using Xunit;
using SafeCleaner.Helpers;
using SafeCleaner.Constants;
using System;
using System.IO;

namespace SafeCleaner.Tests;

public class PathValidatorTests
{
    [Fact]
    public void IsPathSafe_NullOrEmpty_ReturnsFalse()
    {
        Assert.False(PathValidator.IsPathSafe(null!));
        Assert.False(PathValidator.IsPathSafe(string.Empty));
        Assert.False(PathValidator.IsPathSafe("   "));
    }

    [Fact]
    public void IsPathSafe_ForbiddenPaths_ReturnsFalse()
    {
        // Check documents, system32, profile folders
        var myDocs = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
        var system32 = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Windows), "System32");
        var recovery = @"C:\Recovery";

        Assert.False(PathValidator.IsPathSafe(myDocs));
        Assert.False(PathValidator.IsPathSafe(system32));
        Assert.False(PathValidator.IsPathSafe(recovery));

        // Subfolders under forbidden paths
        Assert.False(PathValidator.IsPathSafe(Path.Combine(myDocs, "subfolder")));
        Assert.False(PathValidator.IsPathSafe(Path.Combine(system32, "drivers")));
    }

    [Fact]
    public void IsPathSafe_ApprovedPaths_ReturnsTrue()
    {
        var tempPath = Path.GetTempPath();
        Assert.True(PathValidator.IsPathSafe(tempPath));

        var windowsTemp = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Windows), "Temp");
        Assert.True(PathValidator.IsPathSafe(windowsTemp));

        // Subfolders under approved paths
        Assert.True(PathValidator.IsPathSafe(Path.Combine(tempPath, "some_cleaner_temp_file.tmp")));
        Assert.True(PathValidator.IsPathSafe(Path.Combine(windowsTemp, "nested", "file.log")));
    }

    [Fact]
    public void IsPathSafe_RandomUserFolders_ReturnsFalse()
    {
        // Any folder not whitelisted should be blocked
        var userProfile = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
        var safeFakePath = Path.Combine(userProfile, "ImportantProjectData");

        Assert.False(PathValidator.IsPathSafe(safeFakePath));
        Assert.False(PathValidator.IsPathSafe(@"C:\Windows\System32\cmd.exe"));
        Assert.False(PathValidator.IsPathSafe(@"C:\Program Files\dotnet\dotnet.exe"));
    }
}
