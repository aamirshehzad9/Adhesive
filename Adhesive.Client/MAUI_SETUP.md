## Adhesive.Client - MAUI Setup Instructions

### Prerequisites
Before building, ensure you have:
1. .NET 8 SDK installed
2. MAUI workload: `dotnet workload install maui`
3. Visual Studio 2022 with MAUI support, or VS Code with C# extension

### API Base URL Configuration
The MAUI client is configured to connect to `https://localhost:5013` by default.

To change the API base URL, edit `MauiProgram.cs` line ~37:
```csharp
client.BaseAddress = new Uri("https://localhost:5013");  // Change this URL
```

### Build Instructions

#### For Windows Target Only:
```bash
cd D:\Adhesive
dotnet build -f net8.0-windows
```

#### For Android Target:
```bash
dotnet build -f net8.0-android
```

#### Build Both:
```bash
dotnet build
```

### Run on Windows:
```bash
cd Adhesive.Client
dotnet run -f net8.0-windows
```

### Project Structure:
```
Adhesive.Client/
??? Views/                    # XAML pages
??? ViewModels/              # MVVM view models
??? Services/                # ApiService, ConnectivityService
??? Models/                  # DTOs and data models
??? Data/                    # LocalDatabase (SQLite)
??? Resources/               # Icons and splash screen
??? Platforms/               # Platform-specific code (Android, Windows)
??? AppShell.xaml            # Shell navigation
??? App.xaml                 # Application root
??? MauiProgram.cs           # Service registration & DI
```

### Acceptance Test Checklist:

**1. Build succeeds:**
```bash
dotnet build -f net8.0-windows
```
Expected: "Build succeeded" message

**2. Run the app:**
```bash
dotnet run -f net8.0-windows
```
Expected: Windows app launches with tab navigation (Dashboard, Customers, Accounts, Journal, Sync)

**3. Load Customers:**
- Click "Customers" tab
- Should display seeded customers from `https://localhost:5013/api/customers`

**4. Create Journal Entry:**
- Click "Journal" tab
- Create journal entry with 2 lines:
  - Line 1: Account Code `1000`, Debit `1000`, Credit `0`
  - Line 2: Account Code `4000`, Debit `0`, Credit `1000`
- Click "Save Journal"
- Expected: Success alert + form clears + Journal appears in server DB

**5. Test Offline Mode:**
- Disconnect network or enable Airplane mode
- Go to Journal tab
- Create balanced entry and click Save
- Expected: "Journal saved locally" message
- Check local DB: `%APPDATA%/Adhesive.Client/adhesive_local.db`

**6. Connectivity Indicator:**
- Check AppShell header (FlyoutHeader)
- Should show "?? Online" in green when connected
- Should show "?? Offline" in red when disconnected
- Toggle network and confirm indicator updates

### Features Implemented:

? MVVM Pattern (Views, ViewModels, Services, Models)
? HttpClient-based API integration
? XAML Shell with tab-based navigation
? Customer & Account listing from API
? Journal Entry with dynamic line management
? Debit/Credit validation (must balance)
? Online/Offline connectivity indicator
? Local SQLite database for offline persistence
? Sync pending journals service
? Clean UI with readable fonts and margins

### Troubleshooting:

**"MAUI packages not found"**
- Run: `dotnet workload install maui`
- Clean: `dotnet clean`
- Restore: `dotnet restore`
- Build: `dotnet build`

**"Cannot connect to API server"**
- Ensure Adhesive server is running: `dotnet run` (in main Adhesive project)
- Check URL in MauiProgram.cs matches your server port
- On Android emulator, use `10.0.2.2:5013` instead of `localhost`

**"SQLite errors"**
- Delete local DB: `rm %APPDATA%/Adhesive.Client/adhesive_local.db`
- Restart the app

**"Connectivity not working"**
- On Windows, check network adapter is active
- On Android, toggle Airplane mode to test events

### Next Steps:

1. Add JWT authentication
2. Implement GL posting workflow
3. Add financial reporting (Trial Balance, P&L)
4. Optimize list filtering
5. Add inventory barcode scanning
6. Implement dark mode
7. Complete offline-first data synchronization

### API Endpoints Used:

- `GET /api/customers` - List all customers
- `GET /api/accounts/company/1` - List accounts for company 1
- `POST /api/journals` - Create new journal entry

### Dependencies:

- Microsoft.Maui.Controls (8.0.3)
- Microsoft.Maui.Essentials (8.0.100)
- sqlite-net-pcl (1.8.116)
- Microsoft.Extensions.Logging.Debug (8.0.0)

### License:

Same as Adhesive ERP server project.
