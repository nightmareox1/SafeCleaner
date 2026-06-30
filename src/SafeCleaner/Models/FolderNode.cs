using System.Collections.Generic;

namespace SafeCleaner.Models;

public class FolderNode
{
    public string Name { get; set; } = string.Empty;
    public string FullPath { get; set; } = string.Empty;
    public long SizeBytes { get; set; }
    public bool IsFile { get; set; }
    public double Percentage { get; set; } // Percentage of the parent's size
    public List<FolderNode> Children { get; set; } = [];

    // Helper formatted size
    public string SizeText => Helpers.FileSizeFormatter.Format(SizeBytes);
    
    // Icon glyph depending on file vs folder
    public string IconGlyph => IsFile ? "\uE7C3" : "\uE8B7"; // Page icon vs folder icon
}
