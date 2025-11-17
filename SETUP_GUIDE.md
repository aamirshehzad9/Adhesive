# Adhesive Project - Complete Setup Guide

## Overview

This solution contains:
1. **Adhesive** - ASP.NET Core Web API (server)
2. **Adhesive.Client** - .NET MAUI App (Windows & Android desktop/mobile client)

## Prerequisites

### For Adhesive Server:
- .NET 8 SDK
- SQL Server 2019+ (or SQL Server Express)
- Entity Framework Core tools: `dotnet tool install --global dotnet-ef`

### For Adhesive.Client (MAUI):
- .NET 8 SDK
- MAUI workload: `dotnet workload install maui`
- Visual Studio 2022 OR VS Code with C# extension

## Quick Start (5 minutes)

### Step 1: Build Server
```bash
cd D:\Adhesive
dotnet build
dotnet ef migrations add InitialCreate --project .
dotnet ef database update --project .
```

### Step 2: Run Server
```bash
dotnet run --project . --urls="https://localhost:5013"
```
Server will be available at `https://localhost:5013`

### Step 3: Build MAUI Client
```bash
dotnet build -f net8.0-windows
```

### Step 4: Run MAUI Client (Windows)
```bash
cd Adhesive.Client
dotnet run -f net8.0-windows
```

## File Structure

```
D:\Adhesive\
??? Adhesive/                 # Main server API
?   ??? Models/              # Entity models (18 files)
?   ??? Controllers/         # API endpoints
?   ??? Services/            # Business logic
?   ??? Data/                # EF Core DbContext & migrations
?   ??? Tests/               # Unit tests (xUnit)
?   ??? Program.cs           # Startup configuration
??? Adhesive.Client/         # MAUI native app
?   ??? Views/               # XAML pages
?   ??? ViewModels/          # MVVM view models
?   ??? Services/            # ApiService, ConnectivityService
?   ??? Models/              # DTOs
?   ??? Data/                # Local SQLite database
?   ??? Platforms/           # Platform-specific code (Android, Windows)
?   ??? MauiProgram.cs       # DI & service registration
??? Adhesive.sln             # Solution file
```

## Testing

### Server Tests:
```bash
dotnet test
```
Runs 4 unit tests for JournalService using in-memory database

### Manual API Testing:
```bash
# Create balanced journal
curl -X POST https://localhost:5013/api/journals \
  -H "Content-Type: application/json" \
  -d '{
    "journalDate": "2025-01-15",
    "description": "Test",
    "companyId": 1,
    "journalLines": [
      {"accountCode": "1000", "debit": 100, "credit": 0},
      {"accountCode": "4000", "debit": 0, "credit": 100}
    ]
  }'
```

### MAUI App Testing:
1. Run MAUI client (see Quick Start Step 4)
2. Navigate to "Customers" tab ? should load from API
3. Navigate to "Journal" tab:
   - Create 2 balanced lines
   - Click "Save Journal"
   - Confirm success alert + journal created in server DB
4. Turn off network ? attempt save ? should save to local SQLite
5. Toggle network ? watch online/offline indicator update

## Configuration

### Change API Base URL (MAUI):
Edit `Adhesive.Client/MauiProgram.cs` line ~37:
```csharp
client.BaseAddress = new Uri("https://localhost:5013");  // Change this
```

### Change Server Port:
Edit `Adhesive/Program.cs` or use command line:
```bash
dotnet run --urls="https://localhost:YOUR_PORT"
```

## Architecture

### Server (ASP.NET Core):
```
HTTP Request ? Controller ? Service (validation) ? DbContext ? SQL Server
```

### Client (MAUI):
```
UI (XAML) ? ViewModel (business logic) ? ApiService/LocalDb ? HTTP/SQLite
```

### Offline-First Pattern:
When offline, journals save to local SQLite `PendingJournal` table, then sync when online.

## Troubleshooting

### "Cannot connect to database"
```bash
# Ensure SQL Server is running
sqlcmd -S . -Q "SELECT @@VERSION"

# Recreate database
dotnet ef database drop --project . -f
dotnet ef database update --project .
```

### "MAUI packages not found"
```bash
dotnet workload install maui
dotnet clean
dotnet restore
dotnet build
```

### "Port already in use"
```bash
# Find process using port 5013
netstat -ano | findstr :5013

# Kill the process
taskkill /PID <PID> /F
```

### "dotnet ef not found"
```bash
dotnet tool install --global dotnet-ef
dotnet tool update --global dotnet-ef
```

## Key Features

### Server:
- ? 18 domain entities (Company, Customer, Supplier, Item, Journal, etc.)
- ? GL posting with debit/credit validation
- ? Seed data for testing
- ? Fluent API configuration
- ? Transaction management
- ? RESTful API (Swagger docs at `/swagger`)

### Client:
- ? MVVM architecture
- ? Offline-first with SQLite sync
- ? Online/Offline connectivity indicator
- ? Journal entry with dynamic lines
- ? Customer/Account listing
- ? Dashboard with metrics
- ? Targets Windows & Android

## Next Steps

### Short Term (This Week):
- [ ] Run acceptance tests
- [ ] Add JWT authentication
- [ ] Implement GL posting workflow
- [ ] Add audit logging

### Medium Term (This Month):
- [ ] Financial reporting (Trial Balance, P&L, Balance Sheet)
- [ ] Inventory transaction tracking
- [ ] Sales order fulfillment
- [ ] Manufacturing costing

### Long Term:
- [ ] Mobile app enhancements (barcode scanning)
- [ ] Advanced reporting
- [ ] Machine learning for forecasting
- [ ] Cloud deployment (Azure)

## Support

Refer to:
- **Server Setup**: See `Adhesive/README.md`
- **MAUI Setup**: See `Adhesive.Client/MAUI_SETUP.md`
- **Quick Commands**: See `QUICK_REFERENCE.md`
- **Acceptance Tests**: See `ACCEPTANCE_TESTS.md`

## License

All code is licensed under the project license. Refer to LICENSE file if present.

---

**Created**: January 2025  
**.NET Version**: 8.0  
**Architecture**: ASP.NET Core API + MAUI Client  
**Database**: SQL Server (Windows Auth)  
**Status**: ? Ready for testing
