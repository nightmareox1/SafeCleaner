using SafeCleaner.ViewModels;
using System.Windows.Controls;

namespace SafeCleaner.Views.Pages;

public partial class AboutPage : Page
{
    public AboutPage(AboutViewModel viewModel)
    {
        DataContext = viewModel;
        InitializeComponent();
    }
}
