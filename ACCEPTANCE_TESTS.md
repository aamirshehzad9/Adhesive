# AdhesiveERP - Manual Acceptance Test Checklist

## Pre-Flight Verification

? **Build:** `dotnet build` 
- [x] Builds successfully with no errors

? **Dependencies:** All NuGet packages installed
- [x] Microsoft.EntityFrameworkCore 8.0.0
- [x] Microsoft.EntityFrameworkCore.SqlServer 8.0.0
- [x] Microsoft.EntityFrameworkCore.Tools 8.0.0
- [x] Microsoft.EntityFrameworkCore.InMemory 8.0.0
- [x] xUnit 2.6.6
- [x] Moq 4.20.70

---

## Setup & Database Commands (Run in order)

### 1. Install EF Core Tools (if not already installed)
```bash
dotnet tool install --global dotnet-ef
```

### 2. Create Initial Migration
```bash
dotnet ef migrations add InitialCreate --project .
```
Expected: Migration file created in `Migrations/` folder (e.g., `20250115120000_InitialCreate.cs`)

### 3. Apply Migration to Database
```bash
dotnet ef database update --project .
```
Expected: 
- SQL Server creates `Adhesive` database
- All tables created with proper schema
- No errors

### 4. Verify Database Created
**Option A: Using SQL Server Management Studio**
- Connect to local SQL Server
- Verify `Adhesive` database exists
- Check that tables exist: Companies, Accounts, Journals, JournalLines, etc.

**Option B: Using sqlcmd**
```bash
sqlcmd -S . -E -Q "USE Adhesive; SELECT TABLE_NAME FROM INFORMATION_SCHEMA.TABLES;"
```

---

## Run Application

```bash
dotnet run --project .
```

Expected output:
```
info: Microsoft.Hosting.Lifetime[14]
      Now listening on: https://localhost:5001
      Now listening on: http://localhost:5000
```

Open browser: **http://localhost:5000/swagger**

---

## Test API - Create Balanced Journal

### Option 1: Using curl

```bash
curl -X POST http://localhost:5000/api/journals \
  -H "Content-Type: application/json" \
  -d "{
    \"journalDate\": \"2025-01-15\",
    \"description\": \"Test sale\",
    \"companyId\": 1,
    \"journalLines\": [
      {
        \"accountCode\": \"1000\",
        \"debit\": 1000,
        \"credit\": 0,
        \"narration\": \"Debit cash\"
      },
      {
        \"accountCode\": \"4000\",
        \"debit\": 0,
        \"credit\": 1000,
        \"narration\": \"Credit sales\"
      }
    ]
  }"
```

### Option 2: Using HTTPie

```bash
http POST http://localhost:5000/api/journals \
  journalDate="2025-01-15" \
  description="Test sale" \
  companyId:=1 \
  journalLines:='[
    {
      "accountCode": "1000",
      "debit": 1000,
      "credit": 0,
      "narration": "Debit cash"
    },
    {
      "accountCode": "4000",
      "debit": 0,
      "credit": 1000,
      "narration": "Credit sales"
    }
  ]'
```

### Option 3: Using Swagger UI

1. Open http://localhost:5000/swagger
2. Expand `POST /api/journals`
3. Click "Try it out"
4. Paste the JSON request body from above
5. Click "Execute"

**Expected Response (201 Created):**
```json
{
  "journalId": 1
}
```

---

## Test API - Verify Unbalanced Journal Rejection

```bash
curl -X POST http://localhost:5000/api/journals \
  -H "Content-Type: application/json" \
  -d "{
    \"journalDate\": \"2025-01-15\",
    \"description\": \"Unbalanced test\",
    \"companyId\": 1,
    \"journalLines\": [
      {
        \"accountCode\": \"1000\",
        \"debit\": 1000,
        \"credit\": 0
      },
      {
        \"accountCode\": \"4000\",
        \"debit\": 0,
        \"credit\": 500
      }
    ]
  }"
```

**Expected Response (400 Bad Request):**
```
Journal unbalanced. Total Debit: 1000, Total Credit: 500
```

---

## Run Unit Tests

```bash
dotnet test
```

Expected output:
```
Test Run Successful.
Total tests: 4
Passed: 4
Duration: ~2-5 seconds
```

### Test Details:
- ? `CreateJournalAsync_WithBalancedEntries_ShouldSucceed`
- ? `CreateJournalAsync_WithUnbalancedEntries_ShouldThrowException`
- ? `CreateJournalAsync_ShouldPersistBothJournalAndLines`
- ? `CreateJournalAsync_ShouldGenerateJournalNo`

---

## Verify Seed Data

### Test Accounts Created
```bash
curl http://localhost:5000/api/accounts/company/1
```

Expected: Array of accounts (Cash, Sales Revenue, COGS, etc.)

### Test Create Account
```bash
curl -X POST http://localhost:5000/api/accounts \
  -H "Content-Type: application/json" \
  -d "{
    \"code\": \"1500\",
    \"name\": \"Prepaid Expenses\",
    \"type\": \"Asset\",
    \"subType\": \"Current\",
    \"companyId\": 1
  }"
```

Expected Response (201 Created):
```json
{
  "id": 11,
  "code": "1500",
  "name": "Prepaid Expenses",
  "type": "Asset",
  "subType": "Current",
  ...
}
```

---

## Git Commit

```bash
git add .
git commit -m "scaffold: core accounting entities, DbContext, JournalService, controllers, tests"
git push origin main
```

---

## Checklist Summary

- [ ] `dotnet build` succeeds
- [ ] `dotnet ef migrations add InitialCreate` creates migration file
- [ ] `dotnet ef database update` creates Adhesive database
- [ ] `dotnet run` starts API on localhost:5000
- [ ] Swagger UI loads at http://localhost:5000/swagger
- [ ] POST /api/journals with balanced entry returns 201
- [ ] POST /api/journals with unbalanced entry returns 400
- [ ] GET /api/accounts/company/1 returns seeded accounts
- [ ] `dotnet test` all 4 tests pass
- [ ] Journal entry persisted in database

---

## Troubleshooting

**Q: Connection to SQL Server fails**
```
A: Verify SQL Server is running:
   - Start SQL Server (Windows Services or SQL Server Configuration Manager)
   - Verify connection string in appsettings.Development.json
   - Test: sqlcmd -S . -E -Q "SELECT @@VERSION"
```

**Q: dotnet ef command not found**
```
A: Install EF Core tools globally:
   dotnet tool install --global dotnet-ef
   (May need to close/reopen terminal after installation)
```

**Q: Database migration fails with "already exists"**
```
A: Either:
   1. Use existing database (remove old migration if fresh start)
   2. Drop database in SQL Server and re-run migration
   3. Change database name in connection string
```

**Q: Tests fail with "Database locked"**
```
A: This should not happen with InMemory provider. If using real DB:
   - Ensure no other connections to test database
   - Each test creates independent InMemory context
```

---

## Next Steps for Human Developer

1. ? Complete above acceptance tests
2. ? Verify database in SQL Server Management Studio
3. ? Test API endpoints with curl/HTTPie/Postman
4. ? Run unit tests
5. ? Make git commit
6. ?? **(NEXT)** Add authentication (JWT or ASP.NET Identity)
7. ?? Implement GL posting status workflow
8. ?? Add trial balance and financial reports
9. ?? Implement inventory transaction tracking

---

**Generated:** 2025-01-15  
**Status:** ? Ready for Acceptance Testing
