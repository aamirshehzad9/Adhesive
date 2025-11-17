using Microsoft.Maui.Controls;
using Adhesive.Client.ViewModels;

namespace Adhesive.Client.Views;

public partial class DashboardPage : ContentPage
{
    public DashboardPage(DashboardViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
        Loaded += async (s, e) => await viewModel.LoadData();
    }
}
