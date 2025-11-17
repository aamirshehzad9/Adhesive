using Microsoft.Maui;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Storage;
using Microsoft.Extensions.Http;
using Microsoft.Maui.Hosting;
using Adhesive.Client.Services;
using Adhesive.Client.Data;
using Adhesive.Client.ViewModels;
using Adhesive.Client.Views;

namespace Adhesive.Client;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder
            .UseMauiApp<App>()
            .ConfigureFonts(fonts =>
            {
                // Font registration - uncomment when OpenSans-Regular.ttf is added
                // fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
            })
            .Services
            .AddSingleton<AppShell>()
            .AddSingleton<AppShellViewModel>()
            .AddSingleton<DashboardPage>()
            .AddSingleton<DashboardViewModel>()
            .AddSingleton<CustomersPage>()
            .AddSingleton<CustomersViewModel>()
            .AddSingleton<AccountsPage>()
            .AddSingleton<AccountsViewModel>()
            .AddSingleton<JournalEntryPage>()
            .AddSingleton<JournalEntryViewModel>()
            .AddSingleton<SyncPage>()
            .AddSingleton<SyncViewModel>()
            .AddSingleton<ConnectivityService>()
            .AddSingleton<ApiService>()
            .AddHttpClient<ApiService>(client =>
            {
                // Use HTTP for local development to avoid certificate issues
                client.BaseAddress = new Uri("http://localhost:5000");
                client.Timeout = TimeSpan.FromSeconds(30);
            });

        var dbPath = Path.Combine(FileSystem.AppDataDirectory, "adhesive_local.db");
        builder.Services.AddSingleton(sp => new LocalDatabase(dbPath));

        return builder.Build();
    }
}

