@echo off
REM Double-click this file in Explorer to restore and launch TagManager.

setlocal

REM Work from the folder this script lives in, wherever it was launched from.
cd /d "%~dp0" || exit /b 1

REM Explorer-launched shells can have a trimmed PATH, so fall back to the usual
REM Windows install locations before giving up.
set "DOTNET="
where dotnet >nul 2>&1 && set "DOTNET=dotnet"
if not defined DOTNET if exist "%ProgramFiles%\dotnet\dotnet.exe" set "DOTNET=%ProgramFiles%\dotnet\dotnet.exe"
if not defined DOTNET if exist "%ProgramW6432%\dotnet\dotnet.exe" set "DOTNET=%ProgramW6432%\dotnet\dotnet.exe"
if not defined DOTNET if exist "%LocalAppData%\Microsoft\dotnet\dotnet.exe" set "DOTNET=%LocalAppData%\Microsoft\dotnet\dotnet.exe"
if not defined DOTNET if exist "%UserProfile%\.dotnet\dotnet.exe" set "DOTNET=%UserProfile%\.dotnet\dotnet.exe"

if not defined DOTNET (
    echo Could not find the 'dotnet' command.
    echo Install the .NET SDK from https://dotnet.microsoft.com/download and try again.
    echo.
    pause
    exit /b 1
)

echo Restoring packages...
"%DOTNET%" restore
if %errorlevel% neq 0 (
    echo.
    echo dotnet restore failed. See the messages above.
    pause
    exit /b 1
)

echo.
echo Starting TagManager...
"%DOTNET%" run
if %errorlevel% neq 0 (
    echo.
    echo The app exited with an error. See the messages above.
    pause
    exit /b 1
)
