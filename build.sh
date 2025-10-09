#!/bin/bash

# Build script for ABP Red Hat Data Grid Caching Module

set -e

echo "=================================="
echo "Building Abp.Caching.RedHatDataGrid"
echo "=================================="

# Clean previous builds
echo "Cleaning previous builds..."
rm -rf RedHatDataGrid/bin RedHatDataGrid/obj
rm -rf *.nupkg *.snupkg

# Restore dependencies
echo "Restoring dependencies..."
dotnet restore RedHatDataGrid/Abp.Caching.RedHatDataGrid.csproj

# Build
echo "Building project..."
dotnet build RedHatDataGrid/Abp.Caching.RedHatDataGrid.csproj \
    --configuration Release \
    --no-restore

# Run tests (if test project exists)
if [ -d "tests" ]; then
    echo "Running tests..."
    dotnet test tests/Abp.Caching.RedHatDataGrid.Tests.csproj \
        --configuration Release \
        --no-build
fi

# Pack
echo "Creating NuGet package..."
dotnet pack RedHatDataGrid/Abp.Caching.RedHatDataGrid.csproj \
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
echo "1. Test the package locally: dotnet add package Abp.Caching.RedHatDataGrid --source ."
echo "2. Publish to NuGet: ./publish.sh <YOUR_API_KEY>"

