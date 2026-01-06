@echo off
setlocal enabledelayedexpansion

echo ==========================================
echo    SzBrowser - Build
echo ==========================================
echo.

:: Check .NET SDK
dotnet --version >nul 2>&1
if errorlevel 1 (
    echo BLAD: .NET 8 SDK nie jest zainstalowany!
    echo Pobierz z: https://dotnet.microsoft.com/download/dotnet/8.0
    pause
    exit /b 1
)

echo .NET SDK:
dotnet --version
echo.

:: Check/download WebView2 Runtime
if not exist "%~dp0WebView2Runtime\Microsoft.WebView2.FixedVersionRuntime*" (
    echo Pobieranie WebView2 Runtime...
    if not exist "%~dp0WebView2Runtime" mkdir "%~dp0WebView2Runtime"

    powershell -Command "Invoke-WebRequest -Uri 'https://msedge.sf.dl.delivery.mp.microsoft.com/filestreamingservice/files/3dccc2f9-c107-4bd4-80f9-f9388ae4e1f8/Microsoft.WebView2.FixedVersionRuntime.142.0.3595.94.x64.cab' -OutFile '%~dp0WebView2Runtime\webview2.cab'"
    if errorlevel 1 (
        echo BLAD: Nie udalo sie pobrac WebView2 Runtime
        pause
        exit /b 1
    )

    echo Rozpakowywanie WebView2 Runtime...
    expand "%~dp0WebView2Runtime\webview2.cab" -F:* "%~dp0WebView2Runtime\" >nul
    del /q "%~dp0WebView2Runtime\webview2.cab" 2>nul
)
echo WebView2 Runtime: OK
echo.

:: Clean previous build
echo Czyszczenie poprzednich buildow...
if exist "%~dp0publish-full-portable" rmdir /s /q "%~dp0publish-full-portable"
if exist "%~dp0output" rmdir /s /q "%~dp0output"
if exist "%~dp0Launcher\SzBrowser.zip" del /q "%~dp0Launcher\SzBrowser.zip"
if exist "%~dp0bin" rmdir /s /q "%~dp0bin"
if exist "%~dp0obj" rmdir /s /q "%~dp0obj"
if exist "%~dp0Launcher\bin" rmdir /s /q "%~dp0Launcher\bin"
if exist "%~dp0Launcher\obj" rmdir /s /q "%~dp0Launcher\obj"
echo OK
echo.

:: Build main app
echo [1/4] Budowanie przegladarki...
dotnet publish "%~dp0SzBrowser.csproj" -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true -o "%~dp0publish-full-portable" >nul 2>&1
if errorlevel 1 (
    echo BLAD: Build przegladarki nie powiodl sie
    dotnet publish "%~dp0SzBrowser.csproj" -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true -o "%~dp0publish-full-portable"
    pause
    exit /b 1
)
del /q "%~dp0publish-full-portable\*.xml" 2>nul
echo OK
echo.

:: Copy WebView2 Runtime
echo [2/4] Kopiowanie WebView2 Runtime...
if exist "%~dp0publish-full-portable\WebView2Runtime" rmdir /s /q "%~dp0publish-full-portable\WebView2Runtime"
xcopy /s /e /i /y "%~dp0WebView2Runtime" "%~dp0publish-full-portable\WebView2Runtime" >nul
echo OK
echo.

:: Create ZIP
echo [3/4] Tworzenie archiwum...
powershell -Command "Compress-Archive -Path '%~dp0publish-full-portable\*' -DestinationPath '%~dp0Launcher\SzBrowser.zip' -Force"
if errorlevel 1 (
    echo BLAD: Nie udalo sie utworzyc archiwum ZIP
    pause
    exit /b 1
)
echo OK
echo.

:: Build Launcher
echo [4/4] Budowanie finalnego EXE (to moze potrwac)...
dotnet publish "%~dp0Launcher\Launcher.csproj" -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -p:IncludeAllContentForSelfExtract=true -o "%~dp0output" >nul 2>&1
if errorlevel 1 (
    echo BLAD: Build Launchera nie powiodl sie
    dotnet publish "%~dp0Launcher\Launcher.csproj" -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -p:IncludeAllContentForSelfExtract=true -o "%~dp0output"
    pause
    exit /b 1
)
echo OK
echo.

:: Result
echo ==========================================
echo    GOTOWE!
echo ==========================================
echo.
echo Wynik: output\SzBrowser.exe
powershell -Command "$s=(Get-Item '%~dp0output\SzBrowser.exe').Length/1MB; Write-Host ('Rozmiar: {0:N0} MB' -f $s)"
echo.
echo Skopiuj ten plik na dowolny Windows 10/11 - dziala bez zaleznosci.
echo.
pause
