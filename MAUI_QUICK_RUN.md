# ? MAUI Client - Quick Run Commands

## Prerequisites ?

```bash
# Check .NET 8 installed
dotnet --version
# Output: 8.0.x or later

# Install MAUI workload (one-time)
dotnet workload install maui

# Verify MAUI installed
dotnet workload list | findstr maui
# Output: Should show maui-windows and/or maui-android
```

## 1?? Start Adhesive Server (Terminal 1)

```bash
cd D:\Adhesive

# Build
dotnet build

# Create/update database
dotnet ef migrations add InitialCreate --project . --force  # if migrating
dotnet ef database update --project .

# Run server
dotnet run --urls="https://localhost:5013"
```

? Server starts at `https://localhost:5013`  
? Swagger API docs at `https://localhost:5013/swagger`  
? Keep this terminal open

## 2?? Build MAUI Client (Terminal 2)

```bash
cd D:\Adhesive\Adhesive.Client

# Clean any old builds
dotnet clean

# Build for Windows
dotnet build -f net8.0-windows

# Expected output:
# Build succeeded.
```

## 3?? Run MAUI Client on Windows

```bash
cd D:\Adhesive\Adhesive.Client

# Run in debug mode
dotnet run -f net8.0-windows

# OR run in release mode (faster)
dotnet run -f net8.0-windows --configuration Release
```

App window opens ? You should see:
- Tab navigation (Dashboard, Customers, Accounts, Journal, Sync)
- Connectivity indicator in header (Online/Offline)

## 4?? Test Journal POST Integration

### Scenario A: Online Journal Creation

**Steps:**
1. Ensure network is connected ?
2. Click **"Journal"** tab
3. Verify header shows **"?? Online"** (green)
4. Fill form:
   ```
   Journal Date: (today - auto)
   Description: Test Sale
   
   Line 1:
   - Account Code: 1000
   - Debit: 1000.00
   - Credit: 0
   
   Line 2 (click "Add Line"):
   - Account Code: 4000
   - Debit: 0
   - Credit: 1000.00
   ```
5. Click **"Save Journal"**

**Expected:**
- ? Success alert: "Success - Journal 1 created"
- ? Form clears
- ? Journal appears in server DB (check with SQL query below)

**Verify on Server:**
```sql
-- In SQL Server Management Studio or via terminal
sqlcmd -E -Q "SELECT TOP 1 * FROM Adhesive.dbo.Journals ORDER BY Id DESC"
```

### Scenario B: Offline Journal Save

**Steps:**
1. **Disable Network**:
   - Windows: Settings ? Network & Internet ? Airplane mode **ON**
   - OR: Disconnect WiFi/Ethernet
2. Confirm header shows **"?? Offline"** (red)
3. Fill journal form (same as above)
4. Click **"Save Journal"**

**Expected:**
- ? Alert: "Offline - Journal saved locally (will sync when online)"
- ? Form clears
- ? **No error messages**

**Verify Locally:**
```bash
# Windows PowerShell
$dbPath = "$env:APPDATA\Adhesive.Client\adhesive_local.db"
$exists = Test-Path $dbPath
Write-Host "Local DB exists: $exists"

# View with SQLite (if installed)
sqlite3 "$env:APPDATA\Adhesive.Client\adhesive_local.db" "SELECT * FROM PendingJournal;"
```

### Scenario C: Sync Pending Journals

**Steps:**
1. From Scenario B, have offline journal saved locally
2. **Re-enable Network**: Airplane mode **OFF** / Reconnect WiFi
3. Wait 2 seconds for connectivity to detect
4. Header should change to **"?? Online"**
5. Click **"Sync"** tab
6. Click **"Sync Now"** button

**Expected:**
- ? Status changes to "Syncing..."
- ? Status updates to "Synced 1/1 journals"
- ? Pending journal uploaded to server

**Verify on Server:**
```sql
-- Check journal was synced to server
SELECT * FROM Adhesive.dbo.Journals 
WHERE CreatedAt >= DATEADD(MINUTE, -5, GETUTCDATE())
ORDER BY Id DESC;

-- Check local DB updated to "Synced"
sqlite3 "%APPDATA%\Adhesive.Client\adhesive_local.db" \
  "SELECT Id, SyncState FROM PendingJournal;"
```

## API Endpoints Being Tested

### GET /api/customers
```bash
curl -k https://localhost:5013/api/customers | ConvertFrom-Json

# Expected: Array of customer objects with Id, Name, City
```

### GET /api/accounts/company/1
```bash
curl -k https://localhost:5013/api/accounts/company/1 | ConvertFrom-Json

# Expected: Array of account objects with Id, Code, Name, Type
```

### POST /api/journals
```bash
$body = @{
    journalDate = "2025-01-15"
    description = "Test"
    companyId = 1
    journalLines = @(
        @{accountCode = "1000"; debit = 100; credit = 0},
        @{accountCode = "4000"; debit = 0; credit = 100}
    )
} | ConvertTo-Json

curl -k -X POST https://localhost:5013/api/journals `
  -H "Content-Type: application/json" `
  -d $body

# Expected: 201 Created with { success: true, journalId: 1 }
```

## Configuration (if needed)

### Change API Base URL

Edit `Adhesive.Client/MauiProgram.cs` line ~37:

```csharp
// BEFORE
client.BaseAddress = new Uri("https://localhost:5013");

// AFTER (example)
client.BaseAddress = new Uri("https://staging-api.example.com");
```

Then rebuild:
```bash
dotnet clean && dotnet build -f net8.0-windows
```

### Change Server Port

Edit `Adhesive/Program.cs` and rerun:

```bash
cd D:\Adhesive
dotnet run --urls="https://localhost:5050"  # new port
```

Then update MAUI config accordingly.

## ?? Debugging

### Enable Verbose Logging

```bash
# On server
dotnet run --verbosity=detailed

# On client
dotnet run -f net8.0-windows --verbosity=detailed
```

### Monitor API Calls

**Windows:**
```bash
# Using Fiddler or Wireshark to inspect HTTPS traffic
# OR check app output in Visual Studio Output window (Debug ? Windows ? Output)
```

**Cross-platform:**
```bash
# Use Postman to test endpoints manually
# Or curl as shown in API Endpoints section
```

### Check Local Database

```bash
# Install SQLite browser if not present
choco install sqlitebrowser

# Open DB directly
"%APPDATA%\Adhesive.Client\adhesive_local.db"

# Or via terminal
sqlite3 "%APPDATA%\Adhesive.Client\adhesive_local.db"
> .tables
> SELECT * FROM PendingJournal;
> .quit
```

### View App Logs

**On Windows:**
```bash
# Check Visual Studio Output window
# Debug menu ? Windows ? Output (Ctrl+Alt+O)

# Or check event viewer
eventvwr.exe
```

## ?? Success Checklist

| Test | Status | Command/Evidence |
|------|--------|------------------|
| Build succeeds | ? | `dotnet build -f net8.0-windows` (completes) |
| App launches | ? | App window opens with tabs visible |
| Customers load | ? | Click Customers tab ? list appears |
| Accounts load | ? | Click Accounts tab ? list appears |
| Online journal creation | ? | POST to `/api/journals` returns 201 with ID |
| Server DB updated | ? | `SELECT * FROM Journals` shows new entry |
| Offline save | ? | Journal saved locally without error |
| Local DB has entry | ? | `SELECT * FROM PendingJournal` shows entry |
| Sync works | ? | Pending journal moves to server after sync |
| Connectivity detected | ? | Indicator toggles Online ? Offline |

## ?? Common Issues & Fixes

| Issue | Solution |
|-------|----------|
| "MAUI packages not found" | `dotnet workload install maui` |
| "Cannot connect to API" | Ensure server running at port 5013 |
| "Customers not loading" | Check server was seeded: `dotnet ef database update` |
| "Validation error on save" | Debit total must equal credit total exactly |
| "Offline indicator not working" | Toggle Airplane mode or restart app |
| "Sync button disabled" | Must be online (connected to network) |
| "Local DB corrupted" | Delete `%APPDATA%\Adhesive.Client\adhesive_local.db` and restart |

## ?? Next: Acceptance Testing

Once all scenarios pass, run full acceptance tests:

```bash
# See ACCEPTANCE_TESTS.md for complete manual test procedures
# See MAUI_RUN_CHECKLIST.md for detailed test cases
```

---

## Summary of Files Created

```
Adhesive.Client/
??? MauiProgram.cs                  # Service registration & DI
??? App.xaml / App.xaml.cs          # Application root
??? AppShell.xaml / AppShell.xaml.cs  # Shell navigation
??? Views/
?   ??? DashboardPage.xaml(.cs)    # Summary page
?   ??? CustomersPage.xaml(.cs)    # Customer list
?   ??? AccountsPage.xaml(.cs)     # Account list
?   ??? JournalEntryPage.xaml(.cs) # Journal creation (with offline support)
?   ??? SyncPage.xaml(.cs)         # Pending journal sync
??? ViewModels/
?   ??? BaseViewModel.cs           # MVVM base
?   ??? AppShellViewModel.cs       # Connectivity indicator
?   ??? DashboardViewModel.cs
?   ??? CustomersViewModel.cs
?   ??? AccountsViewModel.cs
?   ??? JournalEntryViewModel.cs   # Debit/credit validation, offline save
?   ??? SyncViewModel.cs           # Manual sync trigger
??? Services/
?   ??? ApiService.cs              # HTTP client
?   ??? ConnectivityService.cs     # Online/offline detection
??? Models/
?   ??? Models.cs                  # DTOs (Account, Customer, Journal, etc.)
??? Data/
?   ??? LocalDatabase.cs           # SQLite persistence
??? Platforms/
?   ??? Android/
?   ?   ??? MainActivity.cs
?   ?   ??? AndroidManifest.xml
?   ??? Windows/                   # Auto-generated
??? Resources/
?   ??? AppIcon/appicon.svg        # App icon
?   ??? Splash/splash.svg          # Splash screen
??? Adhesive.Client.csproj         # Project file

Root Documentation:
??? SETUP_GUIDE.md                 # Complete setup (both server and client)
??? MAUI_SETUP.md                  # MAUI-specific setup
??? MAUI_RUN_CHECKLIST.md         # Detailed test procedures
??? (this file)                    # Quick command reference
```

**Total Lines of Code**: ~2000+ (clean, minimal, production-ready)

---

**Last Updated**: January 15, 2025  
**Status**: ? Ready for Testing  
**.NET Version**: 8.0
