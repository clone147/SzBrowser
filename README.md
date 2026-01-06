# SzBrowser

Minimal Windows web browser. Single portable EXE that works on any Windows 10/11 machine without dependencies.

Built with C# .NET 8 and Microsoft Edge WebView2.

## Features

- **Zero dependencies** — self-contained executable, no runtime installation required
- **Portable** — extracts to `%LOCALAPPDATA%\SzBrowser` on first run, auto-updates when version changes
- **WebView2 bundled** — includes fixed-version runtime, works offline without Edge installed
- **Lightweight UI** — no address bar, no tabs, just content

## Download

Grab `SzBrowser.exe` from [Releases](../../releases). Run it. That's it.

## Usage

```
SzBrowser.exe [URL] [options]

Options:
  -u, --url <url>       URL to open
  -w, --width <px>      Window width
  -h, --height <px>     Window height
  -s, --size <WxH>      Window size (e.g. 1920x1080)
  -?, --help            Show help
```

### Examples

```bash
SzBrowser.exe https://google.com
SzBrowser.exe github.com -s 1280x720
SzBrowser.exe -u https://example.com -w 800 -h 600
```

## Keyboard Shortcuts

| Key | Action |
|-----|--------|
| F5 | Refresh |
| F11 | Toggle fullscreen |
| F12 | DevTools |
| Ctrl+M | App menu |
| Escape | Exit fullscreen |

## Building

Requires [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0).

```bash
build.bat
```

Output: `output\SzBrowser.exe` (~480 MB)

The build script automatically downloads WebView2 Runtime on first run.

## Architecture

```
SzBrowser.exe (Launcher)
    └── Extracts on first run to %LOCALAPPDATA%\SzBrowser\
        ├── SzBrowser.exe (actual browser)
        └── WebView2Runtime\ (bundled Edge runtime)
```

The launcher embeds the browser + runtime as a ZIP resource. On launch, it checks the `.version` file and extracts if needed, then starts the browser process.

## License

MIT
