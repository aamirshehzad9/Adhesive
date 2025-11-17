using Adhesive.Client.Models;
using Adhesive.Client.Services;
using System.Collections.ObjectModel;
using System.Windows.Input;
using Microsoft.Maui.Controls;

namespace Adhesive.Client.ViewModels;

public class CustomersViewModel : BaseViewModel
{
    private readonly ApiService _apiService;
    private string _searchText = "";
    private ObservableCollection<Customer>? _customers;

    public ObservableCollection<Customer> Customers
    {
        get => _customers ??= new();
        set => SetProperty(ref _customers, value);
    }

    public string SearchText
    {
        get => _searchText;
        set
        {
            SetProperty(ref _searchText, value);
            FilterCustomers();
        }
    }

    public ICommand LoadCustomersCommand { get; }

    public CustomersViewModel(ApiService apiService)
    {
        _apiService = apiService;
        LoadCustomersCommand = new Command(async () => await LoadCustomers());
    }

    public async Task LoadCustomers()
    {
        IsLoading = true;
        try
        {
            var customers = await _apiService.GetCustomersAsync();
            Customers = new ObservableCollection<Customer>(customers);
        }
        finally
        {
            IsLoading = false;
        }
    }

    private void FilterCustomers()
    {
        if (string.IsNullOrWhiteSpace(_searchText))
        {
            // reload
            return;
        }

        var filtered = Customers.Where(c =>
            c.Name.Contains(_searchText, StringComparison.OrdinalIgnoreCase) ||
            c.City.Contains(_searchText, StringComparison.OrdinalIgnoreCase)
        ).ToList();

        Customers = new ObservableCollection<Customer>(filtered);
    }
}
