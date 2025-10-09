#!/bin/bash

# Publish script for ABP Red Hat Data Grid Caching Module

set -e

# Check if API key is provided
if [ -z "$1" ]; then
    echo "Error: NuGet API key not provided"
    echo "Usage: ./publish.sh <NUGET_API_KEY>"
    echo ""
    echo "Get your API key from: https://www.nuget.org/account/apikeys"
    exit 1
fi

API_KEY=$1
PACKAGE_FILE=$(ls Habib.Abp.Caching.RedHatDataGrid.*.nupkg | head -1)

if [ -z "$PACKAGE_FILE" ]; then
    echo "Error: NuGet package not found. Run ./build.sh first."
    exit 1
fi

echo "=================================="
echo "Publishing to NuGet.org"
echo "=================================="
echo "Package: $PACKAGE_FILE"
echo ""

read -p "Are you sure you want to publish? (y/N) " -n 1 -r
echo
if [[ ! $REPLY =~ ^[Yy]$ ]]; then
    echo "Publishing cancelled."
    exit 0
fi

echo "Publishing package..."
dotnet nuget push "$PACKAGE_FILE" \
    --api-key "$API_KEY" \
    --source https://api.nuget.org/v3/index.json \
    --skip-duplicate

echo ""
echo "=================================="
echo "Published successfully!"
echo "=================================="
echo ""
echo "Package will be available at:"
echo "https://www.nuget.org/packages/Habib.Abp.Caching.RedHatDataGrid"
echo ""
echo "Note: It may take a few minutes for the package to appear in NuGet search."

