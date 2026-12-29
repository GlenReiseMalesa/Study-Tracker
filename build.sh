#!/usr/bin/env bash
# Builds the app into dist/. Wrangler runs this before every deploy.
# Installs the .NET 8 SDK first where it is missing, as on Cloudflare's build machines.
set -euo pipefail
cd "$(dirname "$0")"

export DOTNET_CLI_TELEMETRY_OPTOUT=1 DOTNET_NOLOGO=1
export DOTNET_SYSTEM_GLOBALIZATION_INVARIANT=1 # build machines may not have libicu

if ! dotnet --list-sdks 2>/dev/null | grep -q '^8\.'; then
    export DOTNET_ROOT="$HOME/.dotnet"
    export PATH="$DOTNET_ROOT:$PATH"
    installer="$(mktemp)"
    curl -fsSL --retry 3 https://dot.net/v1/dotnet-install.sh -o "$installer"
    bash "$installer" --channel 8.0 --install-dir "$DOTNET_ROOT"
    dotnet workload install wasm-tools
fi

dotnet publish "Study Tracker BlazorApp/Study Tracker BlazorApp.csproj" -c Release -o dist
