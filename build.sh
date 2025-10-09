#!/bin/bash

# Build script for ABP Red Hat Data Grid Caching Module

set -e

echo "=================================="
echo "Building Volo.Abp.Caching.RedHatDataGrid"
echo "=================================="

# Clean previous builds
echo "Cleaning previous builds..."
rm -rf RedHatDataGrid/bin RedHatDataGrid/obj
rm -rf *.nupkg *.snupkg

# Restore dependencies
echo "Restoring dependencies..."
dotnet restore RedHatDataGrid/Volo.Abp.Caching.RedHatDataGrid.csproj

# Build
echo "Building project..."
dotnet build RedHatDataGrid/Volo.Abp.Caching.RedHatDataGrid.csproj \
    --configuration Release \
    --no-restore

# Run tests (if test project exists)
if [ -d "tests" ]; then
    echo "Running tests..."
    dotnet test tests/Volo.Abp.Caching.RedHatDataGrid.Tests.csproj \
        --configuration Release \
        --no-build
fi

# Pack
echo "Creating NuGet package..."
dotnet pack RedHatDataGrid/Volo.Abp.Caching.RedHatDataGrid.csproj \
    --configuration Release \
    --no-build \
    --output .

echo ""
echo "=================================="
echo "Build completed successfully!"
echo "=================================="
echo ""
echo "NuGet package created:"
ls -lh *.nupkg

echo ""
echo "Next steps:"
echo "1. Test the package locally: dotnet add package Volo.Abp.Caching.RedHatDataGrid --source ."
echo "2. Publish to NuGet: ./publish.sh <YOUR_API_KEY>"

