using Adhesive.Client.Data;
using Adhesive.Client.Models;
using Adhesive.Client.Services;
using System.Collections.ObjectModel;
using System.Windows.Input;
using Microsoft.Maui.Controls;

namespace Adhesive.Client.ViewModels;

public class JournalLineEntry
{
    public int LineId { get; set; }
    public string AccountCode { get; set; } = string.Empty;
    public decimal Debit { get; set; }
    public decimal Credit { get; set; }
    public string Narration { get; set; } = string.Empty;
}

public class JournalEntryViewModel : BaseViewModel
{
    private readonly ApiService _apiService;
    private readonly ConnectivityService _connectivityService;
    private readonly LocalDatabase _localDb;
    private DateTime _journalDate = DateTime.Today;
    private string _description = "";
    private ObservableCollection<JournalLineEntry>? _journalLines;
    private int _nextLineId = 1;

    public DateTime JournalDate
    {
        get => _journalDate;
        set => SetProperty(ref _journalDate, value);
    }

    public string Description
    {
        get => _description;
        set => SetProperty(ref _description, value);
    }

    public ObservableCollection<JournalLineEntry> JournalLines
    {
        get => _journalLines ??= new();
        set => SetProperty(ref _journalLines, value);
    }

    public bool IsOnline => _connectivityService.IsOnline;

    public ICommand AddLineCommand { get; }
    public ICommand RemoveLineCommand { get; }
    public ICommand SaveCommand { get; }

    public JournalEntryViewModel(ApiService apiService, ConnectivityService connectivityService, LocalDatabase localDb)
    {
        _apiService = apiService;
        _connectivityService = connectivityService;
        _localDb = localDb;

        AddLineCommand = new Command(() => AddLine());
        RemoveLineCommand = new Command<JournalLineEntry>(line => RemoveLine(line));
        SaveCommand = new Command(async () => await Save());

        _connectivityService.PropertyChanged += (s, e) =>
        {
            if (e.PropertyName == nameof(ConnectivityService.IsOnline))
            {
                OnPropertyChanged(nameof(IsOnline));
            }
        };

        AddLine();
    }

    private void AddLine()
    {
        JournalLines.Add(new JournalLineEntry { LineId = _nextLineId++ });
    }

    private void RemoveLine(JournalLineEntry line)
    {
        JournalLines.Remove(line);
    }

    private async Task Save()
    {
        if (!ValidateLines())
        {
            if (Application.Current?.MainPage != null)
                await Application.Current.MainPage.DisplayAlert("Validation Error", "Debit total must equal Credit total", "OK");
            return;
        }

        IsLoading = true;
        try
        {
            var request = new CreateJournalRequest
            {
                JournalDate = JournalDate,
                Description = Description,
                CompanyId = 1,
                JournalLines = JournalLines.Select(jl => new CreateJournalLineRequest
                {
                    AccountCode = jl.AccountCode,
                    Debit = jl.Debit,
                    Credit = jl.Credit,
                    Narration = jl.Narration
                }).ToList()
            };

            if (IsOnline)
            {
                var response = await _apiService.PostJournalAsync(request);
                if (Application.Current?.MainPage != null)
                {
                    if (response.Success)
                    {
                        await Application.Current.MainPage.DisplayAlert("Success", $"Journal {response.JournalId} created", "OK");
                        ClearForm();
                    }
                    else
                    {
                        await Application.Current.MainPage.DisplayAlert("Error", response.Message ?? "Unknown error", "OK");
                    }
                }
            }
            else
            {
                // Save to local DB
                var payload = System.Text.Json.JsonSerializer.Serialize(request);
                var pending = new PendingJournal
                {
                    PayloadJson = payload,
                    CreatedAt = DateTime.Now,
                    SyncState = "Pending"
                };
                await _localDb.SavePendingJournalAsync(pending);
                if (Application.Current?.MainPage != null)
                    await Application.Current.MainPage.DisplayAlert("Offline", "Journal saved locally (will sync when online)", "OK");
                ClearForm();
            }
        }
        finally
        {
            IsLoading = false;
        }
    }

    private bool ValidateLines()
    {
        var debitSum = JournalLines.Sum(l => l.Debit);
        var creditSum = JournalLines.Sum(l => l.Credit);
        return debitSum == creditSum && debitSum > 0;
    }

    private void ClearForm()
    {
        JournalDate = DateTime.Today;
        Description = "";
        JournalLines.Clear();
        _nextLineId = 1;
        AddLine();
    }
}
