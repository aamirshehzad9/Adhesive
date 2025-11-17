# Adhesive Build and Test Script
# Performs full restore, clean, and build of server and MAUI client

Write-Host "=== Adhesive Build and Test ===" -ForegroundColor Cyan
$ErrorActionPreference = "Stop"

function PrintSection {
    param([string]$Title)
    Write-Host "`n==== $Title ====" -ForegroundColor Cyan
}

function Run-Command {
    param([string]$Name, [string]$Command)
    Write-Host "`n[*] $Name..." -ForegroundColor Yellow
    Invoke-Expression $Command
    if ($LASTEXITCODE -ne 0) {
        Write-Host "? Failed: $Name (exit code: $LASTEXITCODE)" -ForegroundColor Red
        exit $LASTEXITCODE
    }
    Write-Host "? $Name succeeded" -ForegroundColor Green
}

# Setup
PrintSection "ENVIRONMENT SETUP"
Run-Command "Running environment setup" ".\tools\setup-env.ps1"

# Clean
PrintSection "CLEANING BUILD ARTIFACTS"
Run-Command "Cleaning workspace" ".\tools\clean-all.ps1"

# Restore
PrintSection "RESTORING PACKAGES"
Run-Command "Restoring solution packages" "dotnet restore"

# Build server
PrintSection "BUILDING SERVER (Adhesive ASP.NET)"
Run-Command "Building Adhesive server" "dotnet build -c Release"

# Build MAUI client
PrintSection "BUILDING MAUI CLIENT (net8.0-windows)"
Push-Location Adhesive.Client
Run-Command "Restoring MAUI client packages" "dotnet restore"
Run-Command "Building MAUI client for Windows" "dotnet build -c Release -f net8.0-windows"
Pop-Location

PrintSection "BUILD COMPLETE"
Write-Host "`n? All builds succeeded!" -ForegroundColor Green
Write-Host "`nNext steps:" -ForegroundColor Cyan
Write-Host "  1. Start server: dotnet run --project .\Adhesive" -ForegroundColor White
Write-Host "  2. Start client: dotnet run -f net8.0-windows --project .\Adhesive.Client" -ForegroundColor White
Write-Host "  3. Navigate to: http://localhost:5000/swagger" -ForegroundColor White
