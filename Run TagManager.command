#!/bin/bash
# Double-click this file in Finder to restore and launch TagManager.

# Work from the folder this script lives in, wherever it was launched from.
cd "$(dirname "$0")" || exit 1

# Finder-launched shells can have a trimmed PATH, so fall back to the usual
# macOS install locations before giving up.
if ! command -v dotnet >/dev/null 2>&1; then
    for candidate in /usr/local/share/dotnet /opt/homebrew/bin "$HOME/.dotnet"; do
        if [ -x "$candidate/dotnet" ]; then
            export PATH="$candidate:$PATH"
            break
        fi
    done
fi

if ! command -v dotnet >/dev/null 2>&1; then
    echo "Could not find the 'dotnet' command."
    echo "Install the .NET SDK from https://dotnet.microsoft.com/download and try again."
    echo
    read -r -p "Press Return to close this window."
    exit 1
fi

echo "Restoring packages..."
if ! dotnet restore; then
    echo
    echo "dotnet restore failed. See the messages above."
    read -r -p "Press Return to close this window."
    exit 1
fi

echo
echo "Starting TagManager..."
if ! dotnet run; then
    echo
    echo "The app exited with an error. See the messages above."
    read -r -p "Press Return to close this window."
    exit 1
fi
