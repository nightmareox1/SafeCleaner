using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SafeCleaner.Helpers;
using SafeCleaner.Models;
using SafeCleaner.Services;

namespace SafeCleaner.ViewModels;

public partial class SuccessViewModel : ObservableObject
{
    private readonly INavigationService _navigationService;

    [ObservableProperty]
    private string _recoveredStorage = "0 B";

    [ObservableProperty]
    private string _filesRemoved = "0";

    [ObservableProperty]
    private string _duration = "0s";

    [ObservableProperty]
    private string _statusMessage = "Cleanup Completed";

    [ObservableProperty]
    private string _statusDescription = "Your system is now optimized and secure. Unnecessary files have been securely removed.";

    public SuccessViewModel(INavigationService navigationService)
    {
        _navigationService = navigationService;
    }

    public void LoadFromResult(CleanupResult result)
    {
        RecoveredStorage = FileSizeFormatter.Format(result.BytesRecovered);
        FilesRemoved = result.FilesRemoved.ToString("N0");

        if (result.Duration.TotalMinutes >= 1)
            Duration = $"{(int)result.Duration.TotalMinutes}m {result.Duration.Seconds}s";
        else
            Duration = $"{result.Duration.Seconds}s";

        StatusMessage = result.Status switch
        {
            CleanupStatus.Success => "Cleanup Completed",
            CleanupStatus.Partial => "Cleanup Partially Completed",
            CleanupStatus.Cancelled => "Cleanup Cancelled",
            _ => "Cleanup Finished"
        };
    }

    [RelayCommand]
    private void ReturnToDashboard()
    {
        _navigationService.NavigateToDashboard();
    }
}
