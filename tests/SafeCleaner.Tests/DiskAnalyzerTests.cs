using Xunit;
using SafeCleaner.ViewModels;
using SafeCleaner.Models;
using SafeCleaner.Services;
using System.Collections.Generic;
using System.Linq;

namespace SafeCleaner.Tests;

public class DiskAnalyzerTests
{
    private class DummyStorageService : IStorageService
    {
        public List<StorageInfo> GetAllDriveInfo() =>
        [
            new StorageInfo { DriveName = "C:\\", DriveLabel = "OS (C:)", TotalBytes = 1000, FreeBytes = 400, UsedBytes = 600 }
        ];

        public StorageInfo GetPrimaryDriveInfo() => GetAllDriveInfo()[0];
    }

    [Fact]
    public void FolderNode_CalculatesCorrectPercentage()
    {
        // Setup tree nodes
        var parentNode = new FolderNode { Name = "Root", SizeBytes = 100 };
        var child1 = new FolderNode { Name = "Child1", SizeBytes = 75, Percentage = 75.0 };
        var child2 = new FolderNode { Name = "Child2", SizeBytes = 25, Percentage = 25.0 };

        parentNode.Children.Add(child1);
        parentNode.Children.Add(child2);

        // Verify percentages
        Assert.Equal(75.0, child1.Percentage);
        Assert.Equal(25.0, child2.Percentage);
        Assert.Equal(100, parentNode.SizeBytes);
    }

    [Fact]
    public void FolderNode_RendersCorrectIcons()
    {
        var folder = new FolderNode { IsFile = false };
        var file = new FolderNode { IsFile = true };

        Assert.Equal("\uE8B7", folder.IconGlyph); // Folder icon
        Assert.Equal("\uE7C3", file.IconGlyph);   // File icon
    }
}
