# Adhesive Client - MAUI Native App

A minimal but functional .NET MAUI client for Adhesive ERP. Targets **Windows** and **Android** platforms.

## Prerequisites

- .NET 8 SDK (or later)
- Visual Studio 2022 with MAUI workload, or
- Visual Studio Code with MAUI extension
- Running Adhesive API server (default: `https://localhost:44307`)

## Project Structure

```
Adhesive.Client/
??? Views/                    # XAML pages
?   ??? DashboardPage.xaml
?   ??? CustomersPage.xaml
?   ??? AccountsPage.xaml
?   ??? JournalEntryPage.xaml
?   ??? SyncPage.xaml
??? ViewModels/              # MVVM view models
?   ??? BaseViewModel.cs
?   ??? DashboardViewModel.cs
?   ??? CustomersViewModel.cs
?   ??? AccountsViewModel.cs
?   ??? JournalEntryViewModel.cs
?   ??? SyncViewModel.cs
?   ??? AppShellViewModel.cs
??? Services/                # Business logic
?   ??? ApiService.cs        # HTTP client to server
?   ??? ConnectivityService.cs
??? Models/                  # DTOs and models
?   ??? Models.cs
??? Data/                    # Local SQLite DB
?   ??? LocalDatabase.cs
??? AppShell.xaml            # Shell navigation
??? App.xaml                 # App root
??? MauiProgram.cs           # DI & startup
??? Adhesive.Client.csproj
```

## Quick Start

### 1. Build the MAUI Project

```bash
cd Adhesive.Client
dotnet build -f net8.0-windows
```

Or for Android:
```bash
dotnet build -f net8.0-android
```

### 2. Run on Windows

```bash
dotnet build -f net8.0-windows
dotnet run -f net8.0-windows
```

The app will launch with a bottom tab navigation bar:
- **Dashboard** - Shows customer/account counts and last sync time
- **Customers** - Lists customers fetched from `/api/customers`
- **Accounts** - Lists accounts fetched from `/api/accounts/company/1`
- **Journal** - Create journal entries with balanced lines
- **Sync** - Sync pending offline journals

### 3. Run on Android

Requires Android SDK and emulator/device:
```bash
dotnet build -f net8.0-android
dotnet run -f net8.0-android
```

## API Configuration

Edit base address in `MauiProgram.cs`:

```csharp
.AddHttpClient<ApiService>(client =>
{
    client.BaseAddress = new Uri("https://localhost:44307");  // Change here
    client.Timeout = TimeSpan.FromSeconds(30);
});
```

Or use environment variable (TODO): Set `ADHESIVE_API_BASE` before running.

## Testing Journal Integration

### Create a Journal (Online)

1. Open **Journal Entry** tab
2. Confirm status shows "Online" (green)
3. Create 2 lines:
   - Line 1: Account Code `1000`, Debit `1000`, Credit `0`
   - Line 2: Account Code `4000`, Debit `0`, Credit `1000`
4. Click **Save Journal**
5. Success alert appears ? Journal ID returned from server
6. Form clears, ready for next entry

### Test Offline Persistence

1. Turn off network (Airplane mode or unplug)
2. Confirm status shows "Offline" (red)
3. Create lines with balanced debit/credit
4. Click **Save Journal**
5. Alert: "Journal saved locally (will sync when online)"
6. Check local DB file: `%APPDATA%/Adhesive.Client/adhesive_local.db`
7. Turn network back on
8. Go to **Sync** tab ? Click **Sync Now**
9. Pending journals uploaded to server

## Features Implemented

- ? MVVM Pattern (Views, ViewModels, Services, Models)
- ? Typed HttpClient (ApiService) with DI
- ? XAML-based Shell with tab navigation
- ? Customer/Account listing from API
- ? Journal Entry with dynamic line adding/removing
- ? Debit/Credit validation (must balance)
- ? Online/Offline connectivity indicator
- ? Local SQLite DB for offline journal persistence
- ? Sync service for uploading pending journals
- ? Minimal, clean UI with frames and buttons

## Troubleshooting

**"Cannot connect to API"**
- Ensure Adhesive server is running: `dotnet run --project ..\Adhesive`
- Verify base URL in `MauiProgram.cs` matches your server port
- On Windows, check Windows Defender firewall (allow localhost)
- On Android emulator, use `10.0.2.2:44307` instead of `localhost`

**"Build fails with 'Microsoft.Maui not found'"**
- Install MAUI workload: `dotnet workload install maui`
- Clean & rebuild: `dotnet clean && dotnet build -f net8.0-windows`

**"SQLite database errors"**
- Delete local DB file: `%APPDATA%/Adhesive.Client/adhesive_local.db`
- Restart app to recreate schema

**"No connectivity indicator"**
- On Windows, ensure network adapter is active
- On Android, toggle Airplane mode to test

## Next Steps

1. Add authentication (JWT token in headers)
2. Implement GL posting workflow
3. Add financial reporting pages (Trial Balance, P&L)
4. Optimize list filtering and pagination
5. Add barcode scanning for inventory (Android)
6. Dark mode support
7. Offline-first architecture with complete data sync

## Dependencies

- `Microsoft.Maui.Controls` - MAUI framework
- `Microsoft.Maui.Essentials` - Connectivity API
- `sqlite-net-pcl` - Local database
- `Refit` - HTTP client (optional, currently using HttpClient directly)

## License

Same as Adhesive ERP server project.
