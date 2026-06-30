using SafeCleaner.ViewModels;
using System.Windows;
using System.Windows.Controls;

namespace SafeCleaner.Views.Pages;

public partial class CleanupResultsPage : Page
{
    private readonly CleanupResultsViewModel _viewModel;
    private readonly AnalyzeViewModel _analyzeViewModel;

    public CleanupResultsPage(CleanupResultsViewModel viewModel, AnalyzeViewModel analyzeViewModel)
    {
        _viewModel = viewModel;
        _analyzeViewModel = analyzeViewModel;
        DataContext = viewModel;
        InitializeComponent();
    }

    private void Page_Loaded(object sender, RoutedEventArgs e)
    {
        // Load scan results from AnalyzeViewModel
        if (_analyzeViewModel.LastScanResult != null)
        {
            _viewModel.LoadFromScanResult(_analyzeViewModel.LastScanResult);
        }
    }
}
