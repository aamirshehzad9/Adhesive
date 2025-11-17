using Adhesive.Client.Data;
using Adhesive.Client.Models;
using Adhesive.Client.Services;
using System.Windows.Input;
using Microsoft.Maui.Controls;

namespace Adhesive.Client.ViewModels;

public class SyncViewModel : BaseViewModel
{
    private readonly ApiService _apiService;
    private readonly LocalDatabase _localDb;
    private readonly ConnectivityService _connectivityService;
    private string _syncStatus = "Ready";

    public string SyncStatus
    {
        get => _syncStatus;
        set => SetProperty(ref _syncStatus, value);
    }

    public bool IsOnline => _connectivityService.IsOnline;

    public ICommand SyncCommand { get; }

    public SyncViewModel(ApiService apiService, LocalDatabase localDb, ConnectivityService connectivityService)
    {
        _apiService = apiService;
        _localDb = localDb;
        _connectivityService = connectivityService;
        SyncCommand = new Command(async () => await PerformSync());

        _connectivityService.PropertyChanged += (s, e) =>
        {
            if (e.PropertyName == nameof(ConnectivityService.IsOnline))
            {
                OnPropertyChanged(nameof(IsOnline));
            }
        };
    }

    private async Task PerformSync()
    {
        if (!IsOnline)
        {
            SyncStatus = "Offline - Cannot sync";
            return;
        }

        IsLoading = true;
        SyncStatus = "Syncing...";
        try
        {
            var pending = await _localDb.GetPendingJournalsAsync();
            int synced = 0;

            foreach (var journal in pending)
            {
                var request = System.Text.Json.JsonSerializer.Deserialize<CreateJournalRequest>(journal.PayloadJson);
                if (request == null) continue;

                var response = await _apiService.PostJournalAsync(request);

                if (response.Success)
                {
                    journal.SyncState = "Synced";
                    await _localDb.UpdatePendingJournalAsync(journal);
                    synced++;
                }
                else
                {
                    journal.SyncState = "Failed";
                    await _localDb.UpdatePendingJournalAsync(journal);
                }
            }

            SyncStatus = $"Synced {synced}/{pending.Count} journals";
        }
        catch (Exception ex)
        {
            SyncStatus = $"Error: {ex.Message}";
        }
        finally
        {
            IsLoading = false;
        }
    }
}
