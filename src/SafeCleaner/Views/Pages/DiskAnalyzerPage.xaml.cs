using SafeCleaner.ViewModels;
using System.Windows;
using System.Windows.Controls;

namespace SafeCleaner.Views.Pages;

public partial class DiskAnalyzerPage : Page
{
    private readonly DiskAnalyzerViewModel _viewModel;

    public DiskAnalyzerPage(DiskAnalyzerViewModel viewModel)
    {
        _viewModel = viewModel;
        DataContext = viewModel;
        InitializeComponent();
    }

    private void Page_Loaded(object sender, RoutedEventArgs e)
    {
        _viewModel.LoadDrivesCommand.Execute(null);
    }
}
