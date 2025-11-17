using Microsoft.Maui.Controls;
using Adhesive.Client.ViewModels;

namespace Adhesive.Client.Views;

public partial class SyncPage : ContentPage
{
    public SyncPage(SyncViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}
