using Adhesive.Client.Models;
using Adhesive.Client.Services;
using System.Collections.ObjectModel;
using System.Windows.Input;
using Microsoft.Maui.Controls;

namespace Adhesive.Client.ViewModels;

public class AccountsViewModel : BaseViewModel
{
    private readonly ApiService _apiService;
    private ObservableCollection<Account>? _accounts;

    public ObservableCollection<Account> Accounts
    {
        get => _accounts ??= new();
        set => SetProperty(ref _accounts, value);
    }

    public ICommand LoadAccountsCommand { get; }

    public AccountsViewModel(ApiService apiService)
    {
        _apiService = apiService;
        LoadAccountsCommand = new Command(async () => await LoadAccounts());
    }

    public async Task LoadAccounts()
    {
        IsLoading = true;
        try
        {
            var accounts = await _apiService.GetAccountsAsync();
            Accounts = new ObservableCollection<Account>(accounts);
        }
        finally
        {
            IsLoading = false;
        }
    }
}
