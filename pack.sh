#!/usr/bin/env bash
set -e

PROJECT="Nxa.Avalonia.Provider/Nxa.Avalonia.Provider/Nxa.Avalonia.Provider.csproj"

dotnet clean "$PROJECT" -c Release
dotnet pack "$PROJECT" -c Release --no-restore

echo "NuGet packages:"
find "$(dirname "$PROJECT")/bin/Release" -name "*.nupkg" -type f
