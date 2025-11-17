# AdhesiveERP - Accounting Foundation

Production-ready scaffolding for the core accounting system of AdhesiveERP, including:
- Chart of Accounts (GL)
- Journal Entry Management with Debit/Credit validation
- Inventory Management
- Sales Orders
- Work Orders / Manufacturing
- Price Lists
- Bill of Materials (BOM)

## Architecture

**Adhesive** is a full-stack solution:
- **Server**: ASP.NET Core 8.0 Web API with SQL Server (REST API + Swagger)
- **Client**: .NET MAUI 8.0 desktop application (Windows net8.0-windows, future Android support)

## Prerequisites

- **.NET 8 SDK** installed (or .NET 9.0+)
- **SQL Server** running locally with Windows Authentication enabled
- **Visual Studio 2022** (17.8+) with MAUI workload, or **VS Code**

## Quick Start

### Initial Environment Setup (One Time)

```powershell
# Navigate to repo root
cd D:\Adhesive

# Run environment setup (installs MAUI workload, verifies .NET 8+)
.\tools\setup-env.ps1

# Clean build artifacts
.\tools\clean-all.ps1

# Restore all packages
dotnet restore
```

### Building

**Full automated build:**
```powershell
.\tools\build-and-test.ps1
```

**Manual build:**
```powershell
# Build server
dotnet build -c Release

# Build MAUI client for Windows
cd Adhesive.Client
dotnet build -c Release -f net8.0-windows
cd ..
```

### Running the Application

**Terminal 1: Start the ASP.NET Server**

```bash
dotnet run --project .\Adhesive
```

Expected output:
```
info: Microsoft.Hosting.Lifetime[14]
      Now listening on: https://localhost:5001
      Now listening on: http://localhost:5000
```

Open **http://localhost:5000/swagger** in your browser to access the Swagger UI.

**Terminal 2: Start the MAUI Client**

```bash
cd Adhesive.Client
dotnet run -f net8.0-windows
```

The MAUI window will launch on Windows. The Customers page will display seeded customers from the server.

## Project Structure

```
Adhesive/
??? Models/                 # Shared data models (GL, Orders, etc.)
??? Data/                   # Server-side EF Core context + seed data
??? Services/               # Business logic (Journal validation, etc.)
??? Controllers/            # ASP.NET Core API endpoints
??? Tests/                  # xUnit tests
??? Migrations/             # EF Core database migrations
??? Adhesive.Client/        # MAUI client (Desktop/Mobile)
?   ??? Views/             # XAML pages (Dashboard, Customers, Accounts, Journal, Sync)
?   ??? ViewModels/        # MVVM binding (INotifyPropertyChanged)
?   ??? Services/          # Client HTTP API, Connectivity
?   ??? Models/            # Client-side models
?   ??? Data/              # SQLite local database
?   ??? Platforms/         # Platform-specific (Android, Windows)
?   ??? Resources/         # Icons, splashscreen
?   ??? MauiProgram.cs     # DI registration, HTTP client setup
?   ??? App.xaml.cs        # Application lifecycle
?   ??? AppShell.xaml      # Shell navigation
??? tools/                 # Build and setup PowerShell scripts
```

## API Endpoints (Server)

### Accounts

**Get all accounts for a company:**
```http
GET /api/accounts/company/{companyId}
```

**Get a single account:**
```http
GET /api/accounts/{id}
```

**Create an account:**
```http
POST /api/accounts
Content-Type: application/json

{
  "code": "1100",
  "name": "Bank",
  "type": "Asset",
  "subType": "Current",
  "description": "Operating bank account",
  "companyId": 1
}
```

### Journals

**Get all journals for a company:**
```http
GET /api/journals/company/{companyId}
```

**Create a journal entry (with debit/credit balance validation):**
```http
POST /api/journals
Content-Type: application/json

{
  "journalDate": "2025-01-15",
  "description": "Monthly sales revenue",
  "companyId": 1,
  "journalLines": [
    {
      "accountCode": "1000",
      "debit": 5000,
      "credit": 0,
      "narration": "Debit cash"
    },
    {
      "accountCode": "4000",
      "debit": 0,
      "credit": 5000,
      "narration": "Credit sales revenue"
    }
  ]
}
```

Response (201 Created):
```json
{
  "journalId": 1
}
```

## Client Features (MAUI)

- **Dashboard**: Overview of customer count, account count, and last sync time
- **Customers**: Browse and search customers from the server
- **Accounts**: View chart of accounts
- **Journal Entry**: Create journal entries with offline support
  - Validates debit == credit balance before saving
  - Posts to server when online, queues to SQLite when offline
- **Sync**: Manual sync button to upload pending offline journals
- **Connectivity Status**: Real-time online/offline indicator in Shell header

### Client Architecture

- **MVVM Pattern**: All pages use `BaseViewModel` with `INotifyPropertyChanged`
- **Services**:
  - `ApiService`: HTTP client to server API
  - `ConnectivityService`: Real-time network status via `Microsoft.Maui.Networking.Connectivity`
- **Local Database**: SQLite (sqlite-net-pcl) stores pending journals at `AppDataDirectory\adhesive_local.db`
- **HTTP Client**: Configured in `MauiProgram.cs` with base address `https://localhost:5013`

## Build & Setup Scripts

### `tools\setup-env.ps1`
- Checks .NET 8 (or 9+) is installed
- Installs/restores MAUI workload
- Clears NuGet cache

### `tools\clean-all.ps1`
- Removes all `bin/obj` directories recursively
- Clears `.vs` folder (Visual Studio cache)
- Safe for re-running before each build

### `tools\build-and-test.ps1`
- Calls setup-env, clean-all, dotnet restore
- Builds server (Adhesive) for Release
- Builds MAUI client (Adhesive.Client) for net8.0-windows Release
- Returns exit code 0 on success, non-zero on failure

## Update Connection String (if needed)

Edit `appsettings.Development.json` and update the connection string if your SQL Server instance differs:

```json
{
  "ConnectionStrings": {
    "AdhesiveDb": "Server=.;Database=Adhesive;Trusted_Connection=True;TrustServerCertificate=True;"
  }
}
```

**Connection String Breakdown:**
- `Server=.` ? Local default instance (use `Server=COMPUTERNAME\SQLEXPRESS` for named instances)
- `Database=Adhesive` ? Database name
- `Trusted_Connection=True` ? Windows Authentication
- `TrustServerCertificate=True` ? Required for development (self-signed certs)

## Database Setup

### 1. Install EF Tools (if not already installed)

```bash
dotnet tool install --global dotnet-ef
```

Or update if already installed:

```bash
dotnet tool update --global dotnet-ef
```

### 2. Create Initial Migration (if needed)

```bash
dotnet ef migrations add InitialCreate --project .
```

### 3. Apply Migration to Database

```bash
dotnet ef database update --project .
```

This creates the `Adhesive` database in SQL Server with all tables and seeded test data.

## Seeding Test Data

The database is automatically seeded with the following test data on first run:

- **Company:** "Default Company" (Code: DEFAULT)
- **Accounts:** Cash, Accounts Receivable, Sales Revenue, COGS, Inventory, etc.
- **Location:** Main Warehouse (WH-01)
- **Items:** Product A (ITEM-001), Product B (ITEM-002)
- **Customers:** Acme Corp (CUST-001), Tech Solutions (CUST-002)
- **Suppliers:** Global Supplies Ltd (SUP-001)
- **PriceList:** Standard Price List

## Running Tests

```bash
# Run all tests
dotnet test

# Run specific test
dotnet test --filter "CreateJournalAsync_WithBalancedEntries_ShouldSucceed"

# Verbose output
dotnet test --verbosity detailed
```

## Troubleshooting

### MAUI Workload Not Found
```powershell
.\tools\setup-env.ps1
.\tools\clean-all.ps1
dotnet restore
```

### NuGet Cache Issues
```powershell
dotnet nuget locals all --clear
dotnet restore
```

### "Cannot connect to database" (Server)
Verify SQL Server is running and Windows Authentication is enabled.
```bash
# Test connection
sqlcmd -S . -E -q "SELECT @@VERSION"
```

### MAUI Client Build Fails on Windows
- Ensure Visual Studio 2022 (17.8+) is installed with Windows desktop + MAUI workload
- Run: `.\tools\setup-env.ps1`
- Run: `.\tools\clean-all.ps1`
- Run: `dotnet restore`

### "dotnet ef" command not found
Install EF Core tools globally:
```bash
dotnet tool install --global dotnet-ef
```

## Next Steps

1. **Add User Authentication:** Implement JWT or ASP.NET Identity
2. **Add Audit Logging:** Track who modified what and when
3. **Extend GL Reports:** Trial Balance, General Ledger, P&L, Balance Sheet
4. **Add Inventory Transactions:** Track in/out movements, physical counts
5. **Implement Posting Status:** Validate that only "Posted" journals affect GL
6. **Add Multi-Company Support:** Consolidation, inter-company transactions
7. **Android Build:** Enable in `Adhesive.Client.csproj` by changing TargetFrameworks to `net8.0-windows;net8.0-android`

## License

Internal use only. All rights reserved.

## Support

For issues or questions, contact the development team.
