# AdhesiveERP - Setup and Run Commands (Windows PowerShell)

Write-Host "=== AdhesiveERP Setup Script ===" -ForegroundColor Cyan
Write-Host ""

# Step 1: Restore packages
Write-Host "Step 1: Restoring NuGet packages..." -ForegroundColor Yellow
dotnet restore
if ($LASTEXITCODE -ne 0) { exit 1 }

# Step 2: Build
Write-Host ""
Write-Host "Step 2: Building project..." -ForegroundColor Yellow
dotnet build
if ($LASTEXITCODE -ne 0) { exit 1 }

# Step 3: Check if EF Tools are installed
Write-Host ""
Write-Host "Step 3: Checking EF Core tools..." -ForegroundColor Yellow
dotnet ef --version
if ($LASTEXITCODE -ne 0) {
    Write-Host "Installing dotnet-ef tool..." -ForegroundColor Yellow
    dotnet tool install --global dotnet-ef
}

# Step 4: Create migration
Write-Host ""
Write-Host "Step 4: Creating initial migration..." -ForegroundColor Yellow
dotnet ef migrations add InitialCreate --project .
if ($LASTEXITCODE -ne 0) { exit 1 }

# Step 5: Apply migration
Write-Host ""
Write-Host "Step 5: Applying migration to database..." -ForegroundColor Yellow
dotnet ef database update --project .
if ($LASTEXITCODE -ne 0) { exit 1 }

# Step 6: Run tests
Write-Host ""
Write-Host "Step 6: Running tests..." -ForegroundColor Yellow
dotnet test
if ($LASTEXITCODE -ne 0) { exit 1 }

Write-Host ""
Write-Host "=== Setup Complete ===" -ForegroundColor Green
Write-Host "To run the API: dotnet run --project ." -ForegroundColor Cyan
Write-Host "Then open: http://localhost:5000/swagger" -ForegroundColor Cyan
