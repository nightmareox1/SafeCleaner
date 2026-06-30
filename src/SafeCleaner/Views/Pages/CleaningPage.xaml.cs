using SafeCleaner.ViewModels;
using System.Windows.Controls;

namespace SafeCleaner.Views.Pages;

public partial class CleaningPage : Page
{
    private readonly CleaningViewModel _viewModel;

    public CleaningPage(CleaningViewModel viewModel)
    {
        _viewModel = viewModel;
        DataContext = viewModel;
        InitializeComponent();
    }

    private async void Page_Loaded(object sender, System.Windows.RoutedEventArgs e)
    {
        if (!_viewModel.IsCleaning)
        {
            await _viewModel.StartCleaningAsync(_viewModel.CategoriesToClean);
        }
    }
}
