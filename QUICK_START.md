# Quick Reference: Run These Commands Locally

## Branch Status
```
Branch: fix/maui-build
Commits: 2
- fix: remove explicit Microsoft.Maui package refs to use SDK+workload
- docs: add comprehensive MAUI build fix summary
```

## Three Essential Commands

### **1?? Setup (one-time)**
```powershell
cd D:\Adhesive
.\tools\setup-env.ps1
```
Installs MAUI workload, verifies .NET 8+, clears NuGet cache.

### **2?? Clean (before each build)**
```powershell
.\tools\clean-all.ps1
```
Removes bin/obj/.vs artifacts to prevent stale state errors.

### **3?? Build Everything**
```powershell
.\tools\build-and-test.ps1
```
Full orchestration: setup ? clean ? restore ? build server ? build client.

---

## Or: Manual Step-by-Step

```powershell
# From repo root: D:\Adhesive

# 1. Setup (first time only)
.\tools\setup-env.ps1

# 2. Clean
.\tools\clean-all.ps1

# 3. Restore packages
dotnet restore

# 4. Build server
dotnet build

# 5. Build MAUI client
cd Adhesive.Client
dotnet restore
dotnet build -f net8.0-windows10.0.19041.0
cd ..

# 6. Run server (Terminal 1)
dotnet run --project .\Adhesive
# ? http://localhost:5000/swagger

# 7. Run client (Terminal 2)
cd Adhesive.Client
dotnet run -f net8.0-windows10.0.19041.0
```

---

## What Was Fixed

| Issue | Cause | Fix |
|-------|-------|-----|
| "Microsoft.Maui not found" | Explicit pkg ref v8.0.100 unresolvable | Removed; use SDK+workload |
| "Duplicate assembly attributes" | Manual + auto-generated conflict | Cleaned obj/; use SDK only |
| "Unable to find package" | NuGet doesn't serve MAUI packages | MAUI via workload delivery |

---

## Key Files Changed

```
?? Adhesive.Client/Adhesive.Client.csproj
   - Removed: Microsoft.Maui (8.0.100)
   - Removed: Microsoft.Maui.Controls (8.0.100)
   - Removed: Microsoft.Maui.Essentials (8.0.100)
   - Added: WindowsPackageType=None
   - Kept: sqlite-net-pcl, Microsoft.Extensions.*

? All Other Files (no changes needed)
   - Server csproj already excludes MAUI
   - All ViewModels have correct usings
   - SQLite model has defaults
   - Android code guarded
   - XAML classes match code-behind
```

---

## Expected Build Output

### Server (dotnet build)
```
Build succeeded.
  0 Warning(s)
  0 Error(s)
  Time Elapsed: XX:XX.XX
```

### Client (dotnet build -f net8.0-windows10.0.19041.0)
```
Build succeeded.
  0 Warning(s)
  0 Error(s)
  Time Elapsed: XX:XX.XX
```

### Server Run (dotnet run --project .\Adhesive)
```
info: Microsoft.Hosting.Lifetime[14]
      Now listening on: https://localhost:5001
      Now listening on: http://localhost:5000
      Swagger UI: http://localhost:5000/swagger
```

### Client Run (dotnet run -f net8.0-windows10.0.19041.0)
```
? MAUI window launches on Windows
? Customers page shows data from server
? No runtime errors
```

---

## Common Issues & Fixes

### ?? "Unable to find package Microsoft.Maui"
```powershell
dotnet nuget locals all --clear
dotnet restore
```

### ?? "MAUI workload not found"
```powershell
.\tools\setup-env.ps1
```

### ?? "File locked (ExCSS.dll)" 
```powershell
# Close all IDEs first
Stop-Process -Name dotnet -Force -ErrorAction SilentlyContinue
Remove-Item -Recurse -Force $env:USERPROFILE\.nuget\packages\microsoft.maui.resizetizer\8.0.100 -ErrorAction SilentlyContinue
.\tools\clean-all.ps1
dotnet restore
```

---

## Verify Success

- ? `dotnet build` runs without errors (server)
- ? `dotnet build -f net8.0-windows10.0.19041.0` runs without errors (client)
- ? Server runs and serves Swagger UI
- ? Client launches MAUI window
- ? Client connects to server and loads Customers page

---

## Next: Push to Remote
```powershell
git push -u origin fix/maui-build
```
Then create a Pull Request on GitHub to merge into `main`.
