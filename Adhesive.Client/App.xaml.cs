using Microsoft.Maui;
using Microsoft.Maui.Controls;
using Adhesive.Client.Data;

namespace Adhesive.Client;

public partial class App : Application
{
    private readonly LocalDatabase _localDb;

    public App(LocalDatabase localDb)
    {
        InitializeComponent();
        _localDb = localDb;
    }

    protected override Window CreateWindow(IActivationState? activationState)
    {
        return new Window(new AppShell());
    }

    protected override void OnStart()
    {
        base.OnStart();
        _ = InitializeLocalDatabase();
    }

    private async Task InitializeLocalDatabase()
    {
        try
        {
            await _localDb.InitAsync();
        }
        catch
        {
            // Initialization not critical
        }
    }
}
