using Microsoft.Maui.Controls;
using Adhesive.Client.ViewModels;

namespace Adhesive.Client.Views;

public partial class CustomersPage : ContentPage
{
    public CustomersPage(CustomersViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
        Loaded += async (s, e) => await viewModel.LoadCustomers();
    }
}
