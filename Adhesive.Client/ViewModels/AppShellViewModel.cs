using Adhesive.Client.Services;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Microsoft.Maui.Graphics;

namespace Adhesive.Client.ViewModels;

public class AppShellViewModel : INotifyPropertyChanged
{
    private readonly ConnectivityService _connectivityService;
    private bool _isOnline;

    public bool IsOnline
    {
        get => _isOnline;
        set
        {
            if (_isOnline != value)
            {
                _isOnline = value;
                OnPropertyChanged();
            }
        }
    }

    public string OnlineStatus => IsOnline ? "?? Online" : "?? Offline";
    public Color OnlineColor => IsOnline ? Colors.Green : Colors.Red;

    public AppShellViewModel(ConnectivityService connectivityService)
    {
        _connectivityService = connectivityService;
        IsOnline = _connectivityService.IsOnline;
        _connectivityService.PropertyChanged += (s, e) =>
        {
            if (e.PropertyName == nameof(ConnectivityService.IsOnline))
            {
                IsOnline = _connectivityService.IsOnline;
                OnPropertyChanged(nameof(OnlineStatus));
                OnPropertyChanged(nameof(OnlineColor));
            }
        };
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    protected void OnPropertyChanged([CallerMemberName] string propertyName = "")
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}
