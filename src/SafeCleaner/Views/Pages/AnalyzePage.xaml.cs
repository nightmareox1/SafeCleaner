using SafeCleaner.ViewModels;
using System.Windows;
using System.Windows.Controls;

namespace SafeCleaner.Views.Pages;

public partial class AnalyzePage : Page
{
    private readonly AnalyzeViewModel _viewModel;

    public AnalyzePage(AnalyzeViewModel viewModel)
    {
        _viewModel = viewModel;
        DataContext = viewModel;
        InitializeComponent();
    }

    private void Page_Loaded(object sender, RoutedEventArgs e)
    {
        // Don't auto-start — user clicks "Start Analysis" button
    }
}
