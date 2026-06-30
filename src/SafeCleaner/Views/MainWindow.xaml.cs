using Wpf.Ui;
using Wpf.Ui.Abstractions;
using Wpf.Ui.Controls;

namespace SafeCleaner.Views;

public partial class MainWindow : FluentWindow
{
    public MainWindow(
        SafeCleaner.Services.INavigationService appNavigationService,
        INavigationViewPageProvider pageProvider)
    {
        InitializeComponent();

        // Attach the DI page provider to NavigationView so it can resolve pages
        RootNavigation.SetPageProviderService(pageProvider);

        // Wire our app-level navigation service to use the NavigationView control
        appNavigationService.SetNavigationControl(RootNavigation);

        Loaded += (_, _) =>
        {
            // Navigate to Dashboard on startup
            RootNavigation.Navigate(typeof(Pages.DashboardPage));
        };
    }
}
