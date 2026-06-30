using SafeCleaner.ViewModels;
using System.Windows;
using System.Windows.Controls;

namespace SafeCleaner.Views.Pages;

public partial class SettingsPage : Page
{
    private readonly SettingsViewModel _viewModel;

    public SettingsPage(SettingsViewModel viewModel)
    {
        _viewModel = viewModel;
        DataContext = viewModel;
        InitializeComponent();
    }

    private async void Page_Loaded(object sender, RoutedEventArgs e)
    {
        await _viewModel.LoadSettingsCommand.ExecuteAsync(null);
    }
}
