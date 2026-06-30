using SafeCleaner.ViewModels;
using System.Windows;
using System.Windows.Controls;

namespace SafeCleaner.Views.Pages;

public partial class StartupManagerPage : Page
{
    private readonly StartupManagerViewModel _viewModel;

    public StartupManagerPage(StartupManagerViewModel viewModel)
    {
        _viewModel = viewModel;
        DataContext = viewModel;
        InitializeComponent();
    }

    private async void Page_Loaded(object sender, RoutedEventArgs e)
    {
        await _viewModel.LoadStartupAppsCommand.ExecuteAsync(null);
    }
}
