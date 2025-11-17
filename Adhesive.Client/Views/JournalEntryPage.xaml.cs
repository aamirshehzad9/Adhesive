using Microsoft.Maui.Controls;
using Adhesive.Client.ViewModels;

namespace Adhesive.Client.Views;

public partial class JournalEntryPage : ContentPage
{
    public JournalEntryPage(JournalEntryViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}
