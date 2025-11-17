# Adhesive MAUI Environment Setup Script
# This script prepares the development environment for building Adhesive (ASP.NET + MAUI)

Write-Host "=== Adhesive MAUI Environment Setup ===" -ForegroundColor Cyan

# Check .NET 8 installation
Write-Host "`n[1/3] Checking .NET 8 installation..." -ForegroundColor Yellow
$dotnetVersion = dotnet --version
$version = [version]::Parse($dotnetVersion)

if ($version.Major -lt 8) {
    Write-Host "ERROR: .NET 8 is required, but you have .NET $($version.Major).$($version.Minor)" -ForegroundColor Red
    Write-Host "Please install .NET 8 from: https://dotnet.microsoft.com/download/dotnet/8.0" -ForegroundColor Yellow
    exit 1
}

Write-Host "? .NET $dotnetVersion found" -ForegroundColor Green

# Install MAUI workload
Write-Host "`n[2/3] Installing MAUI workload..." -ForegroundColor Yellow
$output = dotnet workload install maui 2>&1
if ($LASTEXITCODE -eq 0) {
    Write-Host "? MAUI workload installed successfully" -ForegroundColor Green
} else {
    Write-Host "? MAUI workload install completed with status code $LASTEXITCODE" -ForegroundColor Yellow
    Write-Host $output
}

# Restore workloads
Write-Host "`n[3/3] Restoring workloads..." -ForegroundColor Yellow
dotnet workload restore
if ($LASTEXITCODE -eq 0) {
    Write-Host "? Workloads restored" -ForegroundColor Green
}

# Clear NuGet cache
Write-Host "`nClearing NuGet cache..." -ForegroundColor Yellow
dotnet nuget locals all --clear
Write-Host "? NuGet cache cleared" -ForegroundColor Green

Write-Host "`n=== Setup Complete ===" -ForegroundColor Cyan
Write-Host "Next steps:" -ForegroundColor Green
Write-Host "  1. Run: .\tools\clean-all.ps1" -ForegroundColor White
Write-Host "  2. Run: dotnet restore" -ForegroundColor White
Write-Host "  3. Run: dotnet build" -ForegroundColor White
Write-Host "  4. Run: .\tools\build-and-test.ps1" -ForegroundColor White
