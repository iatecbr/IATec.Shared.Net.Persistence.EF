#!/bin/sh

if [ ! -f NuGet.config ]; then
  dotnet new nugetconfig > /dev/null 2>&1
fi
dotnet nuget remove source IATec.Community --configfile NuGet.config > /dev/null 2>&1 || true
dotnet nuget add source https://pkgs.dev.azure.com/sda-iatec/_packaging/IATec.Community/nuget/v3/index.json -n IATec.Community -u #{Username}# -p #{Password}# --store-password-in-clear-text --configfile NuGet.config > /dev/null 2>&1
