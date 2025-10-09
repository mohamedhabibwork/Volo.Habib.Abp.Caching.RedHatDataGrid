# Publish script for ABP Red Hat Data Grid Caching Module (PowerShell)

param(
    [Parameter(Mandatory=$true)]
    [string]$ApiKey
)

$ErrorActionPreference = "Stop"

$PackageFile = Get-ChildItem -Filter "Habib.Abp.Caching.RedHatDataGrid.*.nupkg" | Select-Object -First 1

if (-not $PackageFile) {
    Write-Host "Error: NuGet package not found. Run .\build.ps1 first." -ForegroundColor Red
    exit 1
}

Write-Host "==================================" -ForegroundColor Cyan
Write-Host "Publishing to NuGet.org" -ForegroundColor Cyan
Write-Host "==================================" -ForegroundColor Cyan
Write-Host "Package: $($PackageFile.Name)" -ForegroundColor White
Write-Host ""

$confirmation = Read-Host "Are you sure you want to publish? (y/N)"
if ($confirmation -ne 'y' -and $confirmation -ne 'Y') {
    Write-Host "Publishing cancelled." -ForegroundColor Yellow
    exit 0
}

Write-Host "Publishing package..." -ForegroundColor Yellow
dotnet nuget push $PackageFile.FullName `
    --api-key $ApiKey `
    --source https://api.nuget.org/v3/index.json `
    --skip-duplicate

Write-Host ""
Write-Host "==================================" -ForegroundColor Green
Write-Host "Published successfully!" -ForegroundColor Green
Write-Host "==================================" -ForegroundColor Green
Write-Host ""
Write-Host "Package will be available at:" -ForegroundColor Cyan
Write-Host "https://www.nuget.org/packages/Habib.Abp.Caching.RedHatDataGrid" -ForegroundColor White
Write-Host ""
Write-Host "Note: It may take a few minutes for the package to appear in NuGet search." -ForegroundColor Yellow

