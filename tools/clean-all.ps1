# Adhesive Clean Build Artifacts Script
# Removes all build outputs and cache to ensure a clean build

Write-Host "=== Cleaning All Build Artifacts ===" -ForegroundColor Cyan

function Remove-DirIfExists {
    param([string]$Path)
    if (Test-Path $Path) {
        Write-Host "Removing: $Path" -ForegroundColor Yellow
        Remove-Item -Path $Path -Recurse -Force -ErrorAction SilentlyContinue
        if ($?) {
            Write-Host "  ? Removed" -ForegroundColor Green
        } else {
            Write-Host "  ? Could not fully remove (may be locked)" -ForegroundColor Yellow
        }
    }
}

# Remove bin/obj directories recursively
Write-Host "`nRemoving bin and obj directories..." -ForegroundColor Yellow
Get-ChildItem -Path . -Directory -Name "bin" -Recurse | ForEach-Object {
    Remove-DirIfExists $_
}
Get-ChildItem -Path . -Directory -Name "obj" -Recurse | ForEach-Object {
    Remove-DirIfExists $_
}

# Remove .vs directory (Visual Studio cache)
Write-Host "`nRemoving Visual Studio cache..." -ForegroundColor Yellow
Remove-DirIfExists ".vs"

Write-Host "`n=== Clean Complete ===" -ForegroundColor Cyan
Write-Host "The workspace is now clean and ready for a fresh build." -ForegroundColor Green
