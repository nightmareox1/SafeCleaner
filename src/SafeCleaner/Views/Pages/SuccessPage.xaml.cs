using SafeCleaner.ViewModels;
using System.Windows;
using System.Windows.Controls;

namespace SafeCleaner.Views.Pages;

public partial class SuccessPage : Page
{
    private readonly SuccessViewModel _viewModel;
    private readonly CleaningViewModel _cleaningViewModel;

    public SuccessPage(SuccessViewModel viewModel, CleaningViewModel cleaningViewModel)
    {
        _viewModel = viewModel;
        _cleaningViewModel = cleaningViewModel;
        DataContext = viewModel;
        InitializeComponent();
    }

    private void Page_Loaded(object sender, RoutedEventArgs e)
    {
        if (_cleaningViewModel.Result != null)
        {
            _viewModel.LoadFromResult(_cleaningViewModel.Result);
        }
    }
}
