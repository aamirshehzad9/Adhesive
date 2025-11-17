using Adhesive.Client.Models;
using Adhesive.Client.Services;
using System.Collections.ObjectModel;
using System.Windows.Input;
using Microsoft.Maui.Controls;

namespace Adhesive.Client.ViewModels;

public class DashboardViewModel : BaseViewModel
{
    private readonly ApiService _apiService;
    private readonly ConnectivityService _connectivityService;
    private int _customerCount;
    private int _accountCount;
    private string _lastSyncTime = string.Empty;

    public int CustomerCount
    {
        get => _customerCount;
        set => SetProperty(ref _customerCount, value);
    }

    public int AccountCount
    {
        get => _accountCount;
        set => SetProperty(ref _accountCount, value);
    }

    public string LastSyncTime
    {
        get => _lastSyncTime;
        set => SetProperty(ref _lastSyncTime, value);
    }

    public bool IsOnline => _connectivityService.IsOnline;

    public ICommand LoadDataCommand { get; }

    public DashboardViewModel(ApiService apiService, ConnectivityService connectivityService)
    {
        _apiService = apiService;
        _connectivityService = connectivityService;
        LoadDataCommand = new Command(async () => await LoadData());

        _connectivityService.PropertyChanged += (s, e) =>
        {
            if (e.PropertyName == nameof(ConnectivityService.IsOnline))
            {
                OnPropertyChanged(nameof(IsOnline));
            }
        };
    }

    public async Task LoadData()
    {
        IsLoading = true;
        try
        {
            var customers = await _apiService.GetCustomersAsync();
            CustomerCount = customers.Count;

            var accounts = await _apiService.GetAccountsAsync();
            AccountCount = accounts.Count;

            LastSyncTime = DateTime.Now.ToString("g");
        }
        finally
        {
            IsLoading = false;
        }
    }
}
