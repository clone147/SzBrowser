# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Project Overview

SzBrowser - minimal Windows web browser (C# .NET 8 + WebView2). Single self-extracting EXE (~480MB) that works on any Windows 10/11 without dependencies.

## Build

Requires .NET 8 SDK.

```batch
build.bat
```

Output: `output\SzBrowser.exe`

**IMPORTANT:** After code changes, always:
1. Increment version in `Launcher/Program.cs` (CurrentVersion)
2. Run `build.bat` to create full EXE
3. Test with full EXE (not dev build) - user has fast PC

## Architecture

**Program.cs** - browser:
- Parses CLI args, creates `BrowserForm` with WebView2
- Keyboard: F5 refresh, F11 fullscreen, Escape exit fullscreen
- Uses local `WebView2Runtime/` folder if present

**Launcher/** - self-extracting wrapper:
- Embeds full build as ZIP resource
- Extracts to `%LOCALAPPDATA%\SzBrowser` on first run
- Version tracking via `.version` file

## CLI

```
SzBrowser.exe [URL] [-u URL] [-w width] [-h height] [-s WxH]
```
