using Microsoft.Maui.Controls;
using Adhesive.Client.ViewModels;

namespace Adhesive.Client.Views;

public partial class AccountsPage : ContentPage
{
    public AccountsPage(AccountsViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
        Loaded += async (s, e) => await viewModel.LoadAccounts();
    }
}
