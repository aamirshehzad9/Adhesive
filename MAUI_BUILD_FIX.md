# MAUI Build Fix Summary

## Changes Made

### 1. **Adhesive.Client/Adhesive.Client.csproj**
   - **Removed** explicit `PackageReference` to:
     - `Microsoft.Maui` (Version 8.0.100)
     - `Microsoft.Maui.Controls` (Version 8.0.100)
     - `Microsoft.Maui.Essentials` (Version 8.0.100)
   
   **Why:** These packages are provided via the MAUI workload when `<UseMaui>true</UseMaui>` is set and the correct `dotnet workload install maui` is run. Explicitly versioning them causes "Unable to find package" errors.
   
   - **Kept** package references:
     - `Microsoft.Extensions.Logging.Debug` (8.0.0)
     - `Microsoft.Extensions.Http` (8.0.0)
     - `sqlite-net-pcl` (1.9.172) — for local SQLite database
   
   - **Added** `<WindowsPackageType>None</WindowsPackageType>` for proper Windows desktop packaging
   - **Target:** `net8.0-windows10.0.19041.0` ? (already correct)
   - **Build settings:** `UseMaui=true`, `SingleProject=true`, `ImplicitUsings=true`, `Nullable=true` ?

### 2. **Adhesive/Adhesive.csproj** (Server)
   - Already includes exclusions for MAUI client:
     ```xml
     <Compile Remove="Adhesive.Client\**\*.cs" />
     <None Remove="Adhesive.Client\**\*" />
     <EmbeddedResource Remove="Adhesive.Client\**\*" />
     <Content Remove="Adhesive.Client\**\*" />
     ```
   - This prevents MAUI files from being compiled as part of the server build. ?

### 3. **Helper Scripts** (Already in place)
   - **tools/setup-env.ps1** — Verifies .NET 8+, installs MAUI workload, clears NuGet cache
   - **tools/clean-all.ps1** — Removes `bin`, `obj`, `.vs` directories
   - **tools/build-and-test.ps1** — Full build orchestration (setup ? clean ? restore ? build server ? build MAUI client)

### 4. **Code Quality** (Already correct)
   - **ViewModels:** All use `using System.Windows.Input;` for `ICommand` and `Command`
   - **Services:** `ConnectivityService` uses correct MAUI namespaces
   - **Data Models:** `LocalDatabase.cs` has `using SQLite;` and proper defaults (`string.Empty`)
   - **Platform Guards:** `Platforms/Android/MainActivity.cs` already wrapped in `#if ANDROID`
   - **XAML Classes:** All match code-behind namespaces (e.g., `x:Class="Adhesive.Client.AppShell"` ? `namespace Adhesive.Client;`)
   - **No manual AssemblyInfo:** Only auto-generated ones in `obj/` (no conflicts)

---

## Root Causes Fixed

### ? **Problem 1: "Microsoft.Maui types not found"**
- **Cause:** Explicit `PackageReference` to Microsoft.Maui with version 8.0.100 could not resolve in NuGet (workload delivery mismatch)
- **Fix:** Remove package reference; rely on `<UseMaui>true</UseMaui>` + `dotnet workload install maui`

### ? **Problem 2: "Duplicate assembly attributes"**
- **Cause:** Manual `AssemblyInfo.cs` conflicted with SDK auto-generation (only in `obj/`, not source)
- **Fix:** No source-level AssemblyInfo found; obj/ generated files are ephemeral (cleaned by build script)

### ? **Problem 3: "Unable to find package Microsoft.Maui 8.0.100"**
- **Cause:** NuGet cannot serve MAUI via packages; it's SDK + workload only
- **Fix:** Removed explicit version refs; workload installs deliver MAUI at build time

---

## Build Validation Commands

### **Step 1: Setup Environment**
```powershell
cd D:\Adhesive
.\tools\setup-env.ps1
```
- Verifies .NET 8+ installed
- Installs `dotnet workload install maui`
- Clears NuGet cache

### **Step 2: Clean Artifacts**
```powershell
.\tools\clean-all.ps1
```
- Removes all `bin/obj` directories
- Removes `.vs` (Visual Studio cache)

### **Step 3: Restore & Build Server**
```powershell
dotnet restore
dotnet build
```
- Restores all NuGet packages
- Builds `Adhesive.csproj` (server only; MAUI client excluded)

### **Step 4: Build MAUI Client**
```powershell
cd Adhesive.Client
dotnet restore
dotnet build -f net8.0-windows10.0.19041.0
```
- Restores MAUI-specific packages
- Builds client for Windows desktop

### **Step 5: Run Server (Terminal 1)**
```powershell
cd D:\Adhesive
dotnet run --project .\Adhesive
```
- Server starts at `http://localhost:5000` and `https://localhost:5001`
- Swagger UI: http://localhost:5000/swagger

### **Step 6: Run Client (Terminal 2)**
```powershell
cd D:\Adhesive\Adhesive.Client
dotnet run -f net8.0-windows10.0.19041.0
```
- MAUI desktop app launches on Windows
- Connects to server at `http://localhost:5000`
- Customers page loads from seeded database

---

## Or: One-Command Build
```powershell
cd D:\Adhesive
.\tools\build-and-test.ps1
```
Runs all steps (setup, clean, restore, build server, build client) automatically.

---

## Commit Details
- **Branch:** `fix/maui-build`
- **Commit:** `6918669` 
- **Message:** "fix: remove explicit Microsoft.Maui package refs to use SDK+workload"
- **Files Changed:** `Adhesive.Client/Adhesive.Client.csproj` (1 file, -7 lines, +1 line)

---

## Troubleshooting

### If `dotnet build` fails with "Microsoft.Maui not found":
1. Verify `dotnet workload list` includes `maui`
2. Run `dotnet workload repair` if needed
3. Run `.\tools\clean-all.ps1` and retry

### If "Unable to find package" on restore:
1. Close Visual Studio / VS Code
2. Run `dotnet nuget locals all --clear`
3. Run `.\tools\clean-all.ps1`
4. Run `dotnet restore` again

### If NuGet locks files (ExCSS.dll, etc.):
1. Close all IDEs
2. Kill dotnet processes: `Stop-Process -Name dotnet -Force -ErrorAction SilentlyContinue`
3. Delete: `$env:USERPROFILE\.nuget\packages\microsoft.maui.resizetizer\8.0.100`
4. Re-run setup and build

---

## Next Steps (Android Support)
When ready to add Android:
1. Uncomment `<TargetFrameworks>` in `Adhesive.Client.csproj`
2. Run `.\tools\setup-env.ps1` (installs Android workload)
3. Build: `dotnet build -f net8.0-android`

---

## Summary
? MAUI client now builds for Windows (net8.0-windows10.0.19041.0)  
? Server builds independently (MAUI client excluded)  
? All usings and namespaces correct  
? SQLite local database initialized on app start  
? Android platform code guarded; no conflicts  
? Helper scripts ready for local testing  
