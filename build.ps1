# Build script for ABP Red Hat Data Grid Caching Module (PowerShell)

$ErrorActionPreference = "Stop"

Write-Host "==================================" -ForegroundColor Cyan
Write-Host "Building Volo.Abp.Caching.RedHatDataGrid" -ForegroundColor Cyan
Write-Host "==================================" -ForegroundColor Cyan

# Clean previous builds
Write-Host "Cleaning previous builds..." -ForegroundColor Yellow
Remove-Item -Path "RedHatDataGrid/bin" -Recurse -Force -ErrorAction SilentlyContinue
Remove-Item -Path "RedHatDataGrid/obj" -Recurse -Force -ErrorAction SilentlyContinue
Remove-Item -Path "*.nupkg" -Force -ErrorAction SilentlyContinue
Remove-Item -Path "*.snupkg" -Force -ErrorAction SilentlyContinue

# Restore dependencies
Write-Host "Restoring dependencies..." -ForegroundColor Yellow
dotnet restore RedHatDataGrid/Volo.Abp.Caching.RedHatDataGrid.csproj

# Build
Write-Host "Building project..." -ForegroundColor Yellow
dotnet build RedHatDataGrid/Volo.Abp.Caching.RedHatDataGrid.csproj `
    --configuration Release `
    --no-restore

# Run tests (if test project exists)
if (Test-Path "tests") {
    Write-Host "Running tests..." -ForegroundColor Yellow
    dotnet test tests/Volo.Abp.Caching.RedHatDataGrid.Tests.csproj `
        --configuration Release `
        --no-build
}

# Pack
Write-Host "Creating NuGet package..." -ForegroundColor Yellow
dotnet pack RedHatDataGrid/Volo.Abp.Caching.RedHatDataGrid.csproj `
    --configuration Release `
    --no-build `
    --output .

Write-Host ""
Write-Host "==================================" -ForegroundColor Green
Write-Host "Build completed successfully!" -ForegroundColor Green
Write-Host "==================================" -ForegroundColor Green
Write-Host ""
Write-Host "NuGet package created:" -ForegroundColor Cyan
Get-ChildItem -Filter "*.nupkg" | Format-Table Name, Length

Write-Host ""
Write-Host "Next steps:" -ForegroundColor Yellow
Write-Host "1. Test the package locally: dotnet add package Volo.Abp.Caching.RedHatDataGrid --source ." -ForegroundColor White
Write-Host "2. Publish to NuGet: .\publish.ps1 <YOUR_API_KEY>" -ForegroundColor White

