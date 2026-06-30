using SafeCleaner.Views.Pages;
using Wpf.Ui.Controls;

namespace SafeCleaner.Services;

public interface INavigationService
{
    void Navigate(Type pageType);
    void NavigateToDashboard();
    void NavigateToAnalyze();
    void NavigateToResults();
    void NavigateToHistory();
    void NavigateToSettings();
    void NavigateToAbout();
    void NavigateToSupport();
    void NavigateToDiskAnalyzer();
    void NavigateToStartupManager();
    void SetNavigationControl(NavigationView navigationView);
}

public class NavigationService : INavigationService
{
    private NavigationView? _navigationView;

    public void SetNavigationControl(NavigationView navigationView)
    {
        _navigationView = navigationView;
    }

    public void Navigate(Type pageType) => _navigationView?.Navigate(pageType);
    public void NavigateToDashboard() => Navigate(typeof(DashboardPage));
    public void NavigateToAnalyze() => Navigate(typeof(AnalyzePage));
    public void NavigateToResults() => Navigate(typeof(CleanupResultsPage));
    public void NavigateToHistory() => Navigate(typeof(HistoryPage));
    public void NavigateToSettings() => Navigate(typeof(SettingsPage));
    public void NavigateToAbout() => Navigate(typeof(AboutPage));
    public void NavigateToSupport() => Navigate(typeof(SupportPage));
    public void NavigateToDiskAnalyzer() => Navigate(typeof(DiskAnalyzerPage));
    public void NavigateToStartupManager() => Navigate(typeof(StartupManagerPage));
}

/// <summary>
/// Resolves page types to page instances from DI container.
/// </summary>
public interface IPageService
{
    Type? GetPageType(string pageTag);
}

public class PageService : IPageService
{
    private readonly IServiceProvider _serviceProvider;

    public PageService(IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
    }

    public Type? GetPageType(string pageTag)
    {
        return pageTag switch
        {
            "Dashboard" => typeof(DashboardPage),
            "Analyze" => typeof(AnalyzePage),
            "Results" => typeof(CleanupResultsPage),
            "History" => typeof(HistoryPage),
            "Support" => typeof(SupportPage),
            "DiskAnalyzer" => typeof(DiskAnalyzerPage),
            "StartupManager" => typeof(StartupManagerPage),
            "Settings" => typeof(SettingsPage),
            "About" => typeof(AboutPage),
            _ => null
        };
    }
}
