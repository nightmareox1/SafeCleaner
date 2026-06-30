using SafeCleaner.ViewModels;
using System.Windows.Controls;

namespace SafeCleaner.Views.Pages;

public partial class DashboardPage : Page
{
    private readonly DashboardViewModel _viewModel;

    public DashboardPage(DashboardViewModel viewModel)
    {
        _viewModel = viewModel;
        DataContext = viewModel;
        InitializeComponent();
    }

    private async void Page_Loaded(object sender, System.Windows.RoutedEventArgs e)
    {
        await _viewModel.LoadDataCommand.ExecuteAsync(null);
    }
}
