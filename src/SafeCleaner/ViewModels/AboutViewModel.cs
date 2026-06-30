using CommunityToolkit.Mvvm.ComponentModel;
using SafeCleaner.Constants;

namespace SafeCleaner.ViewModels;

public partial class AboutViewModel : ObservableObject
{
    [ObservableProperty]
    private string _appName = AppConstants.AppName;

    [ObservableProperty]
    private string _version = $"Version {AppConstants.AppVersion}";

    [ObservableProperty]
    private string _developer = AppConstants.AppDeveloper;

    [ObservableProperty]
    private string _license = AppConstants.AppLicense;

    [ObservableProperty]
    private string _description = AppConstants.AppDescription;

    [ObservableProperty]
    private string _privacyPolicy = AppConstants.PrivacyPolicy;
}
