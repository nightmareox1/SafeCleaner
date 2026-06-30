using SafeCleaner.ViewModels;
using System.Windows;
using System.Windows.Controls;

namespace SafeCleaner.Views.Pages;

public partial class HistoryPage : Page
{
    private readonly HistoryViewModel _viewModel;

    public HistoryPage(HistoryViewModel viewModel)
    {
        _viewModel = viewModel;
        DataContext = viewModel;
        InitializeComponent();
    }

    private async void Page_Loaded(object sender, RoutedEventArgs e)
    {
        await _viewModel.LoadDataCommand.ExecuteAsync(null);
    }
}
