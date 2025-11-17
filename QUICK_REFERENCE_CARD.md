# ?? ADHESIVE.CLIENT - QUICK REFERENCE CARD

Print this page and keep it handy while testing!

---

## ?? 60-SECOND START

```bash
# Terminal 1: Start Server
cd D:\Adhesive
dotnet run --urls="https://localhost:5013"

# Terminal 2: Run MAUI Client  
cd Adhesive.Client
dotnet clean
dotnet build -f net8.0-windows
dotnet run -f net8.0-windows
```

? **Result**: App window opens with 5 tabs

---

## ?? VERIFICATION CHECKLIST

| Check | Command | Expected |
|-------|---------|----------|
| .NET 8? | `dotnet --version` | 8.0.x |
| MAUI? | `dotnet workload list \| findstr maui` | maui-windows |
| Server running? | Visit `https://localhost:5013/swagger` | Swagger page loads |
| Build OK? | `dotnet build -f net8.0-windows` | "Build succeeded" |
| Run OK? | `dotnet run -f net8.0-windows` | App window opens |

---

## ?? QUICK TESTS (Pick One)

### TEST 1: Dashboard Works
```
1. Click "Dashboard" tab
2. See "Customers" count (from API)
3. See "Accounts" count (from API)
4. ? PASS
```

### TEST 2: Customers Load
```
1. Click "Customers" tab
2. Should show list of customers
3. Try search box
4. ? PASS
```

### TEST 3: Journal - Online
```
1. Click "Journal" tab
2. See "Online" (green)
3. Create entry:
   Line 1: Code 1000, Debit 1000, Credit 0
   Line 2: Code 4000, Debit 0, Credit 1000
4. Click Save
5. See "Journal {ID} created"
6. Check DB: SELECT * FROM Journals
7. ? PASS
```

### TEST 4: Journal - Offline
```
1. Airplane mode ON
2. Click "Journal" tab
3. See "Offline" (red)
4. Create entry (same as TEST 3)
5. Click Save
6. See "Journal saved locally"
7. Check DB: %APPDATA%\Adhesive.Client\adhesive_local.db
8. ? PASS
```

### TEST 5: Sync Works
```
1. Airplane mode OFF
2. Click "Sync" tab
3. See "Online" (green)
4. Click "Sync Now"
5. See "Synced 1/1"
6. Check server DB: SELECT * FROM Journals
7. ? PASS
```

---

## ?? IF SOMETHING BREAKS

| Problem | Fix |
|---------|-----|
| "MAUI not found" | `dotnet workload install maui` |
| "Cannot connect to API" | Check server running at https://localhost:5013 |
| "App crashes" | Check Output window (View ? Other Windows ? Output) |
| "Build fails" | `dotnet clean` then `dotnet build -f net8.0-windows` |
| "Offline not detected" | Toggle Airplane mode or restart app |
| "Local DB missing" | Delete `%APPDATA%\Adhesive.Client\adhesive_local.db` and restart |

---

## ?? KEY FILES TO KNOW

| File | Purpose | Edit When |
|------|---------|-----------|
| `MauiProgram.cs` | Service setup | Changing API URL |
| `Services/ApiService.cs` | API calls | Adding new endpoints |
| `ViewModels/JournalEntryViewModel.cs` | Journal logic | Changing validation |
| `Data/LocalDatabase.cs` | Local DB | Adding offline features |
| `AppShell.xaml` | Navigation | Adding new pages |

---

## ?? API ENDPOINTS

```bash
# Get Customers
curl -k https://localhost:5013/api/customers

# Get Accounts
curl -k https://localhost:5013/api/accounts/company/1

# Create Journal
curl -k -X POST https://localhost:5013/api/journals \
  -H "Content-Type: application/json" \
  -d '{
    "journalDate": "2025-01-15",
    "description": "Test",
    "companyId": 1,
    "journalLines": [
      {"accountCode":"1000", "debit":100, "credit":0},
      {"accountCode":"4000", "debit":0, "credit":100}
    ]
  }'
```

---

## ?? DATABASE QUERIES

```sql
-- Check journals created
SELECT * FROM Journals ORDER BY Id DESC

-- Check journal lines
SELECT * FROM JournalLines ORDER BY JournalId DESC

-- Check customers
SELECT * FROM Customers

-- Check accounts
SELECT * FROM Accounts WHERE CompanyId = 1

-- Check local DB (from terminal)
sqlite3 "%APPDATA%\Adhesive.Client\adhesive_local.db"
> SELECT * FROM PendingJournal;
```

---

## ?? PROJECT STRUCTURE (Visual)

```
? Adhesive.Client/
   ? Views/          (5 XAML pages)
   ? ViewModels/     (7 C# classes)
   ? Services/       (ApiService, ConnectivityService)
   ? Models/         (DTOs)
   ? Data/           (LocalDatabase + SQLite)
   ? Platforms/      (Android/Windows setup)
   ? Resources/      (Icons, Splash)
   ? MauiProgram.cs  (DI setup)
   ? App.xaml/cs     (App root)
   ? AppShell.xaml   (Navigation)

?? Documentation/
   ? START_HERE.md           (read first)
   ? SETUP_GUIDE.md          (complete setup)
   ? MAUI_QUICK_RUN.md       (run commands)
   ? MAUI_RUN_CHECKLIST.md   (detailed tests)
   ? FILES_INVENTORY.md      (file reference)
   ? DELIVERY_CHECKLIST.md   (delivery verification)
```

---

## ?? CONFIGURATION

### Change API URL
**File**: `Adhesive.Client/MauiProgram.cs` (line ~37)
```csharp
// Change this line:
client.BaseAddress = new Uri("https://localhost:5013");
// To:
client.BaseAddress = new Uri("https://your-server.com");
```

### Change Server Port
```bash
# Run server on different port:
dotnet run --urls="https://localhost:YOUR_PORT"

# Then update MauiProgram.cs accordingly
```

---

## ?? SUCCESS CRITERIA

You've succeeded when ALL are ?:

- ? App builds without errors
- ? App launches on Windows
- ? Can see customers from API
- ? Can see accounts from API
- ? Can create balanced journal online
- ? Journal appears in server database
- ? Can create journal while offline
- ? Offline journal syncs when reconnected
- ? Online/offline indicator updates

---

## ?? DOCUMENTATION QUICK LINKS

| Need Help With | Read This | Time |
|---|---|---|
| Overall setup | [SETUP_GUIDE.md](SETUP_GUIDE.md) | 10 min |
| Just run it | [MAUI_QUICK_RUN.md](MAUI_QUICK_RUN.md) | 5 min |
| Full testing | [MAUI_RUN_CHECKLIST.md](MAUI_RUN_CHECKLIST.md) | 30 min |
| File reference | [FILES_INVENTORY.md](FILES_INVENTORY.md) | 5 min |
| MAUI config | [Adhesive.Client/MAUI_SETUP.md](Adhesive.Client/MAUI_SETUP.md) | 10 min |
| Quick ref | [This file](QUICK_REFERENCE_CARD.md) | 2 min |

---

## ?? WORKFLOW

### As a Developer
```
1. Clone/open project
2. Read SETUP_GUIDE.md (10 min)
3. Run MAUI_QUICK_RUN.md commands (5 min)
4. Make changes
5. `dotnet clean && dotnet build -f net8.0-windows`
6. Test changes
```

### As a Tester
```
1. Follow MAUI_RUN_CHECKLIST.md (30 min)
2. Test all 8 scenarios
3. Document results
4. Sign off
```

### As DevOps
```
1. `dotnet build Adhesive.Client`
2. `dotnet publish -c Release`
3. Deploy to app store / distribution
4. Monitor production
```

---

## ?? APP FEATURES AT A GLANCE

| Feature | Status | Notes |
|---------|--------|-------|
| Dashboard | ? | Shows metrics from API |
| Customers | ? | Lists + search |
| Accounts | ? | Lists all accounts |
| Journal | ? | Create with validation |
| Offline Save | ? | Journals save locally when offline |
| Sync | ? | Upload pending journals |
| Online Indicator | ? | Shows connection status |
| Navigation | ? | 5 tabs, smooth transitions |

---

## ?? TIPS & TRICKS

1. **Testing offline**: Use Airplane mode (Settings ? Network)
2. **Viewing logs**: View ? Other Windows ? Output (Ctrl+Alt+O)
3. **Database browser**: Download SQLite Browser from web
4. **API testing**: Use Postman or curl
5. **Debugging**: Press F5 in Visual Studio, set breakpoints

---

## ?? TIME ESTIMATES

| Task | Time |
|------|------|
| Prerequisites check | 2 min |
| Build MAUI project | 2 min |
| Run app | 1 min |
| Quick test (TEST 1-3) | 5 min |
| Full testing (all tests) | 30 min |
| Total (complete verification) | **40 min** |

---

## ?? YOU'RE READY!

? All code is written  
? All docs are complete  
? All tests are ready  

?? **Next**: Start with [START_HERE.md](START_HERE.md) ?

---

## ?? KEEP THIS HANDY

Print this page or save it as a bookmark!

**Quick Access**:
- Build: `dotnet build -f net8.0-windows`
- Run: `dotnet run -f net8.0-windows`
- Test: See MAUI_QUICK_RUN.md
- Help: See SETUP_GUIDE.md

**Server URL**: https://localhost:5013  
**Local DB**: %APPDATA%\Adhesive.Client\adhesive_local.db

---

**Status**: ? Ready to Test  
**Version**: 1.0  
**Date**: January 15, 2025
