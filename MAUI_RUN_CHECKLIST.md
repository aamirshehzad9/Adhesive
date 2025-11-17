# Adhesive.Client MAUI - Run & Test Checklist

## Pre-Flight Checklist

Before running the MAUI app, ensure:

- [ ] .NET 8 SDK installed: `dotnet --version` (should be 8.0.x)
- [ ] MAUI workload installed: `dotnet workload list` (should show `maui-windows`)
- [ ] Adhesive server running: `dotnet run` from main Adhesive folder
- [ ] Server accessible: Open browser to `https://localhost:5013/swagger`
- [ ] Database created and seeded: Run `dotnet ef database update` from main Adhesive folder

## Build Checklist

### Build for Windows (Development):
```bash
cd D:\Adhesive\Adhesive.Client
dotnet build -f net8.0-windows --configuration Debug
```

Expected output:
```
Build succeeded
Generated app: bin\Debug\net8.0-windows\...\Adhesive.Client.exe
```

? Check: Build completes without errors

### Build for Android (Optional):
```bash
dotnet build -f net8.0-android --configuration Debug
```

? Check: Build completes (requires Android SDK)

## Run on Windows Checklist

### Launch the App:
```bash
cd D:\Adhesive\Adhesive.Client
dotnet run -f net8.0-windows
```

Expected output:
```
Starting application...
App launched successfully
```

? Check: App window opens with tab navigation

### Verify UI:
- [ ] **AppShell header visible** with "Adhesive Client" title
- [ ] **Online/Offline indicator** shows status (green "?? Online" or red "?? Offline")
- [ ] **Bottom tab bar** with 5 tabs:
  - Dashboard
  - Customers
  - Accounts
  - Journal
  - Sync

## Functional Testing Checklist

### Test 1: Dashboard Page
```
Action: Click "Dashboard" tab
Expected Results:
- [ ] Page loads
- [ ] Shows "Customers" count (from API)
- [ ] Shows "Accounts" count (from API)
- [ ] Shows "Last Sync" timestamp
- [ ] "Refresh" button available
```

### Test 2: Customers Page
```
Action: Click "Customers" tab
Expected Results:
- [ ] Page loads
- [ ] Customer list populated from https://localhost:5013/api/customers
- [ ] Shows all seeded customers (should have at least 2)
- [ ] Each customer shows: Name, City, ID
- [ ] Search box filters by name/city
- [ ] "Refresh Customers" button works
```

Example seeded customers:
- Acme Corp (City: New York)
- Global Industries (City: Los Angeles)

### Test 3: Accounts Page
```
Action: Click "Accounts" tab
Expected Results:
- [ ] Page loads
- [ ] Account list populated from https://localhost:5013/api/accounts/company/1
- [ ] Shows all accounts (Asset, Liability, Revenue, Expense)
- [ ] Each account shows: Code, Name, Type
- [ ] "Refresh Accounts" button works
```

Example accounts:
- 1000: Cash (Asset)
- 1100: Accounts Receivable (Asset)
- 4000: Sales Revenue (Revenue)

### Test 4: Journal Entry - Online Success
```
Action: Create balanced journal entry while online
Steps:
1. Click "Journal" tab
2. Verify status shows "Online" (green)
3. Journal Date: (today's date - auto-filled)
4. Description: "Test journal entry"
5. Line 1:
   - Account Code: 1000
   - Debit: 1000
   - Credit: 0
   - Narration: Cash in
6. Click "Add Line" button
7. Line 2:
   - Account Code: 4000
   - Debit: 0
   - Credit: 1000
   - Narration: Sales revenue
8. Click "Save Journal"

Expected Results:
- [ ] Validation passes (debit sum 1000 = credit sum 1000)
- [ ] Success alert appears: "Success - Journal {ID} created"
- [ ] Form clears (new blank entry ready)
- [ ] Journal appears in server database:
      SELECT * FROM Journals WHERE Description = 'Test journal entry'
- [ ] Journal lines visible in database:
      SELECT * FROM JournalLines WHERE JournalId = {ID}
```

### Test 5: Journal Entry - Validation Error
```
Action: Attempt to save unbalanced journal
Steps:
1. Click "Journal" tab
2. Line 1: Account 1000, Debit 1000, Credit 0
3. Line 2: Account 4000, Debit 0, Credit 500  (unbalanced!)
4. Click "Save Journal"

Expected Results:
- [ ] Validation error alert: "Validation Error - Debit total must equal Credit total"
- [ ] Form NOT cleared (data persists)
- [ ] NOT saved to database
```

### Test 6: Offline Mode - Local Persistence
```
Action: Save journal while network is offline
Steps:
1. **Disable network**: 
   - Windows: Settings ? Network ? Airplane mode ON
   - Or: Disconnect from WiFi / Ethernet
2. Click "Journal" tab
3. Verify status shows "Offline" (red circle)
4. Create balanced entry:
   - Line 1: Account 2000, Debit 500, Credit 0
   - Line 2: Account 5000, Debit 0, Credit 500
5. Click "Save Journal"

Expected Results:
- [ ] Alert appears: "Offline - Journal saved locally (will sync when online)"
- [ ] Form clears
- [ ] **No error** - entry saved to local SQLite
- [ ] Database file exists: %APPDATA%/Adhesive.Client/adhesive_local.db
- [ ] Can verify with SQLite browser:
      SELECT * FROM PendingJournal WHERE SyncState = 'Pending'
      (Should show the JSON payload of the entry)
```

### Test 7: Offline ? Online Sync
```
Action: Sync pending journals after coming online
Steps:
1. From Test 6, confirm offline journal saved locally
2. **Enable network**: Airplane mode OFF / Reconnect WiFi
3. Click "Sync" tab
4. Verify status shows "Online" (green)
5. Click "Sync Now" button

Expected Results:
- [ ] Status updates: "Syncing..." ? "Synced 1/1 journals"
- [ ] Pending journal uploaded to server
- [ ] Journal now appears in database (not in PendingJournal)
- [ ] LocalDatabase marks entry as "Synced"
- [ ] Can verify on server:
      SELECT * FROM Journals WHERE Description LIKE '%offline%'
```

### Test 8: Connectivity Indicator
```
Action: Toggle network and watch indicator update
Steps:
1. Start app (online)
2. View AppShell header (top-left of window)
3. Should see: "Adhesive Client" + "?? Online" (green frame)
4. **Disable network** (Airplane mode)
5. Wait 2-3 seconds
6. Indicator should change to "?? Offline" (red frame)
7. **Enable network**
8. Wait 2-3 seconds
9. Indicator should change back to "?? Online"

Expected Results:
- [ ] Indicator shows correct online/offline status
- [ ] Color changes (green ? red)
- [ ] Updates within 3 seconds of network change
- [ ] All pages reflect connectivity status
```

## Command Reference

### Build Commands:
```bash
# Full clean build
dotnet clean
dotnet build -f net8.0-windows

# Fast build (with warnings)
dotnet build -f net8.0-windows --no-restore

# Release build (optimized)
dotnet build -f net8.0-windows --configuration Release
```

### Run Commands:
```bash
# Debug mode (with breakpoints)
dotnet run -f net8.0-windows --configuration Debug

# Release mode (faster)
dotnet run -f net8.0-windows --configuration Release

# With logging
dotnet run -f net8.0-windows --verbosity=detailed
```

### Database Queries (on server side):
```sql
-- View all journals
SELECT * FROM Journals ORDER BY JournalDate DESC

-- View journal lines
SELECT j.*, jl.* FROM Journals j
JOIN JournalLines jl ON j.Id = jl.JournalId
ORDER BY j.Id DESC

-- View customers
SELECT * FROM Customers

-- View accounts
SELECT * FROM Accounts WHERE CompanyId = 1
```

### Local Database (MAUI side):
```bash
# Install SQLite browser (Windows)
choco install sqlitebrowser

# Open local DB
sqlite3 "%APPDATA%\Adhesive.Client\adhesive_local.db"

# View pending journals
SELECT * FROM PendingJournal;

# Check sync status
SELECT Id, SyncState, CreatedAt FROM PendingJournal;
```

## Troubleshooting During Testing

### App Won't Build
```bash
# Solution:
dotnet workload install maui
dotnet clean
dotnet restore
dotnet build -f net8.0-windows
```

### App Won't Connect to API
```bash
# Check:
1. Is server running? (dotnet run in main Adhesive folder)
2. Check URL in MauiProgram.cs: https://localhost:5013
3. Check firewall allows localhost:5013
4. Test server directly: 
   curl https://localhost:5013/api/customers
```

### Customers/Accounts Not Loading
```bash
# Check server is seeded:
SELECT COUNT(*) FROM Customers;  -- Should be > 0
SELECT COUNT(*) FROM Accounts;   -- Should be > 0

# If empty, reseed:
dotnet ef database drop -f
dotnet ef database update
```

### Online/Offline Indicator Not Working
```bash
# Check ConnectivityService is registered in MauiProgram.cs
# Verify: .AddSingleton<ConnectivityService>()

# Test on Android: Toggle Airplane mode
# Test on Windows: Disable/Enable network adapter
```

### Local Database Not Found
```bash
# Database auto-creates on first run
# Location: %APPDATA%\Adhesive.Client\adhesive_local.db
# If corrupted, delete and restart app to recreate:
del "%APPDATA%\Adhesive.Client\adhesive_local.db"
```

## Pass/Fail Criteria

### ? PASS If:
- [x] App builds without errors
- [x] App launches on Windows without crashing
- [x] Dashboard loads and shows counts from API
- [x] Customers page lists customers from API
- [x] Accounts page lists accounts from API
- [x] Can create and save balanced journal entries
- [x] Journal POST returns success with ID
- [x] Journal saved to server database
- [x] Validation prevents unbalanced entries
- [x] App detects offline mode
- [x] Offline journals save locally
- [x] Sync uploads pending journals
- [x] Online/Offline indicator toggles correctly

### ? FAIL If:
- [ ] Build has errors
- [ ] App crashes on launch
- [ ] API calls timeout
- [ ] Invalid journals accepted
- [ ] Offline mode saves fail
- [ ] Connectivity not detected

## Sign-Off

**Tested By**: ___________________

**Date**: ___________________

**Build Version**: `dotnet --version`

**Server URL**: https://localhost:5013

**All Tests Passed**: ? Yes ? No

**Notes/Issues**:
```
[Add any findings here]
```

---

**Next Steps if All Pass**:
1. Deploy Adhesive server to staging
2. Configure production database
3. Set up Azure deployment pipeline
4. Publish Adhesive.Client to Windows Package Manager / Google Play (Android)

**Next Steps if Any Fail**:
1. Document issue in detail (which test, what happened)
2. Check troubleshooting section
3. Review error logs in Visual Studio Output window
4. Contact development team with test results
