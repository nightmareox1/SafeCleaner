using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SafeCleaner.Models;
using SafeCleaner.Services;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.IO;

namespace SafeCleaner.ViewModels;

public partial class DiskAnalyzerViewModel : ObservableObject
{
    private readonly IStorageService _storageService;
    private CancellationTokenSource? _cts;

    [ObservableProperty]
    private bool _isScanning;

    [ObservableProperty]
    private string _currentPath = string.Empty;

    [ObservableProperty]
    private string _statusText = "Select a drive and start scan";

    [ObservableProperty]
    private StorageInfo? _selectedDrive;

    [ObservableProperty]
    private ObservableCollection<StorageInfo> _drives = [];

    [ObservableProperty]
    private FolderNode? _currentNode;

    [ObservableProperty]
    private ObservableCollection<FolderNode> _currentChildren = [];

    [ObservableProperty]
    private ObservableCollection<FolderNode> _breadcrumbs = [];

    private FolderNode? _rootNode;
    private readonly Stack<FolderNode> _navigationHistory = new();

    public DiskAnalyzerViewModel(IStorageService storageService)
    {
        _storageService = storageService;
    }

    [RelayCommand]
    public void LoadDrives()
    {
        Drives.Clear();
        var systemDrives = _storageService.GetAllDriveInfo();
        foreach (var drive in systemDrives)
        {
            Drives.Add(drive);
        }
        if (Drives.Count > 0 && SelectedDrive == null)
        {
            SelectedDrive = Drives[0];
        }
    }

    [RelayCommand]
    private async Task StartScanAsync()
    {
        if (SelectedDrive == null || IsScanning) return;

        _cts = new CancellationTokenSource();
        IsScanning = true;
        StatusText = "Analyzing disk storage...";
        CurrentPath = SelectedDrive.DriveName;
        _navigationHistory.Clear();
        CurrentNode = null;
        CurrentChildren.Clear();
        Breadcrumbs.Clear();

        try
        {
            var drivePath = SelectedDrive.DriveName;
            _rootNode = await Task.Run(() => BuildTree(drivePath, _cts.Token), _cts.Token);
            
            CurrentNode = _rootNode;
            UpdateCurrentDirectoryView();
            StatusText = "Scan complete";
        }
        catch (OperationCanceledException)
        {
            StatusText = "Scan cancelled";
        }
        catch (Exception ex)
        {
            StatusText = $"Scan failed: {ex.Message}";
        }
        finally
        {
            IsScanning = false;
            _cts?.Dispose();
            _cts = null;
        }
    }

    [RelayCommand]
    private void CancelScan()
    {
        _cts?.Cancel();
    }

    [RelayCommand]
    private void DrillDown(FolderNode node)
    {
        if (node == null || node.IsFile) return;

        if (CurrentNode != null)
        {
            _navigationHistory.Push(CurrentNode);
        }

        CurrentNode = node;
        UpdateCurrentDirectoryView();
    }

    [RelayCommand]
    private void GoBack()
    {
        if (_navigationHistory.Count > 0)
        {
            CurrentNode = _navigationHistory.Pop();
            UpdateCurrentDirectoryView();
        }
    }

    [RelayCommand]
    private void NavigateToBreadcrumb(FolderNode targetNode)
    {
        if (targetNode == null || targetNode == CurrentNode) return;

        // Reconstruct history
        var tempHistory = new List<FolderNode>();
        var search = _rootNode;

        // Re-walk from root to build breadcrumb stack
        if (BuildHistoryPath(search, targetNode, tempHistory))
        {
            _navigationHistory.Clear();
            foreach (var node in tempHistory)
            {
                _navigationHistory.Push(node);
            }
            CurrentNode = targetNode;
            UpdateCurrentDirectoryView();
        }
    }

    private bool BuildHistoryPath(FolderNode? current, FolderNode target, List<FolderNode> path)
    {
        if (current == null) return false;
        if (current == target) return true;

        path.Add(current);
        foreach (var child in current.Children)
        {
            if (BuildHistoryPath(child, target, path))
                return true;
        }
        path.RemoveAt(path.Count - 1);
        return false;
    }

    private void UpdateCurrentDirectoryView()
    {
        if (CurrentNode == null) return;

        CurrentChildren.Clear();
        foreach (var child in CurrentNode.Children)
        {
            CurrentChildren.Add(child);
        }

        // Rebuild breadcrumbs list for binding
        Breadcrumbs.Clear();
        var list = new List<FolderNode> { CurrentNode };
        foreach (var node in _navigationHistory)
        {
            list.Insert(0, node);
        }
        foreach (var node in list)
        {
            Breadcrumbs.Add(node);
        }
    }

    private FolderNode BuildTree(string path, CancellationToken ct)
    {
        ct.ThrowIfCancellationRequested();
        
        var node = new FolderNode
        {
            Name = Path.GetFileName(path),
            FullPath = path,
            IsFile = false
        };

        if (string.IsNullOrEmpty(node.Name))
            node.Name = path;

        try
        {
            var dirInfo = new DirectoryInfo(path);

            // Files
            foreach (var file in dirInfo.EnumerateFiles())
            {
                ct.ThrowIfCancellationRequested();
                var fileNode = new FolderNode
                {
                    Name = file.Name,
                    FullPath = file.FullName,
                    SizeBytes = file.Length,
                    IsFile = true
                };
                node.Children.Add(fileNode);
                node.SizeBytes += file.Length;
            }

            // Subdirectories
            foreach (var dir in dirInfo.EnumerateDirectories())
            {
                ct.ThrowIfCancellationRequested();
                CurrentPath = dir.FullName;

                try
                {
                    var childNode = BuildTree(dir.FullName, ct);
                    node.Children.Add(childNode);
                    node.SizeBytes += childNode.SizeBytes;
                }
                catch { /* Skip inaccessible subdirectory */ }
            }
        }
        catch { /* Skip inaccessible root */ }

        // Sort children largest first
        node.Children = node.Children.OrderByDescending(c => c.SizeBytes).ToList();

        // Calculate percentages
        if (node.SizeBytes > 0)
        {
            foreach (var child in node.Children)
            {
                child.Percentage = (double)child.SizeBytes / node.SizeBytes * 100;
            }
        }

        return node;
    }
}
