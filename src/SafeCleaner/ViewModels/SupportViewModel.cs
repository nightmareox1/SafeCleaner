using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SafeCleaner.Services;
using System.Diagnostics;

namespace SafeCleaner.ViewModels;

public partial class SupportViewModel : ObservableObject
{
    private readonly ISettingsService _settingsService;

    [ObservableProperty]
    private string _paypalUrl = string.Empty;

    [ObservableProperty]
    private string _githubUrl = string.Empty;

    [ObservableProperty]
    private string _bugReportUrl = string.Empty;

    [ObservableProperty]
    private string _featureSuggestUrl = string.Empty;

    [ObservableProperty]
    private bool _isGithubEnabled;

    [ObservableProperty]
    private bool _isBugReportEnabled;

    [ObservableProperty]
    private bool _isFeatureSuggestEnabled;

    public SupportViewModel(ISettingsService settingsService)
    {
        _settingsService = settingsService;
    }

    [RelayCommand]
    private async Task InitializeAsync()
    {
        await _settingsService.LoadAsync();
        var s = _settingsService.CurrentSettings;

        PaypalUrl = s.PaypalDonationUrl;
        GithubUrl = s.GithubUrl;
        BugReportUrl = s.BugReportUrl;
        FeatureSuggestUrl = s.FeatureSuggestUrl;

        IsGithubEnabled = !string.IsNullOrWhiteSpace(GithubUrl);
        IsBugReportEnabled = !string.IsNullOrWhiteSpace(BugReportUrl);
        IsFeatureSuggestEnabled = !string.IsNullOrWhiteSpace(FeatureSuggestUrl);
    }

    [RelayCommand]
    private void Donate() => OpenUrl(PaypalUrl);

    [RelayCommand]
    private void OpenGithub() => OpenUrl(GithubUrl);

    [RelayCommand]
    private void OpenBugReport() => OpenUrl(BugReportUrl);

    [RelayCommand]
    private void OpenFeatureSuggest() => OpenUrl(FeatureSuggestUrl);

    private static void OpenUrl(string url)
    {
        if (string.IsNullOrWhiteSpace(url)) return;

        // Safety check: ensure it's a web URL
        if (!url.StartsWith("https://", StringComparison.OrdinalIgnoreCase) &&
            !url.StartsWith("http://", StringComparison.OrdinalIgnoreCase))
        {
            return;
        }

        try
        {
            var psi = new ProcessStartInfo
            {
                FileName = url,
                UseShellExecute = true
            };
            Process.Start(psi);
        }
        catch
        {
            // Fail silently or log
        }
    }
}
