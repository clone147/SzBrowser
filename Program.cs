using System;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Web.WebView2.Core;
using Microsoft.Web.WebView2.WinForms;

namespace SzBrowser;

static class Program
{
    [STAThread]
    static void Main(string[] args)
    {
        Application.SetHighDpiMode(HighDpiMode.PerMonitorV2);
        Application.EnableVisualStyles();
        Application.SetCompatibleTextRenderingDefault(false);

        // Parse command line arguments
        string url = "http://localhost:5173/kadry/kartoteka?view=compact";
        int? width = null;
        int? height = null;

        for (int i = 0; i < args.Length; i++)
        {
            string arg = args[i].ToLower();

            if ((arg == "-u" || arg == "--url") && i + 1 < args.Length)
            {
                url = args[++i];
            }
            else if ((arg == "-w" || arg == "--width") && i + 1 < args.Length)
            {
                if (int.TryParse(args[++i], out int w))
                    width = w;
            }
            else if ((arg == "-h" || arg == "--height") && i + 1 < args.Length)
            {
                if (int.TryParse(args[++i], out int h))
                    height = h;
            }
            else if ((arg == "-s" || arg == "--size") && i + 1 < args.Length)
            {
                // Format: 1920x1080 or 1920,1080
                string size = args[++i];
                string[] parts = size.Split('x', ',', ';');
                if (parts.Length == 2)
                {
                    if (int.TryParse(parts[0], out int w))
                        width = w;
                    if (int.TryParse(parts[1], out int h))
                        height = h;
                }
            }
            else if (arg == "-?" || arg == "--help")
            {
                ShowHelp();
                return;
            }
            else if (!arg.StartsWith("-") && Uri.IsWellFormedUriString(args[i], UriKind.Absolute))
            {
                // Direct URL without flag
                url = args[i];
            }
            else if (!arg.StartsWith("-") && (args[i].Contains(".") || args[i].StartsWith("localhost")))
            {
                // Domain without protocol
                url = "https://" + args[i];
            }
        }

        Application.Run(new BrowserForm(url, width, height));
    }

    static void ShowHelp()
    {
        MessageBox.Show(
            "SzBrowser - Minimalna przegladarka\n\n" +
            "Uzycie:\n" +
            "  SzBrowser.exe [URL] [opcje]\n\n" +
            "Opcje:\n" +
            "  -u, --url <adres>      Adres URL do otwarcia\n" +
            "  -w, --width <piksele>  Szerokosc okna\n" +
            "  -h, --height <piksele> Wysokosc okna\n" +
            "  -s, --size <WxH>       Rozmiar okna (np. 1920x1080)\n" +
            "  -?, --help             Pokaz te pomoc\n\n" +
            "Przyklady:\n" +
            "  SzBrowser.exe https://google.com\n" +
            "  SzBrowser.exe -u https://google.com -s 1280x720\n" +
            "  SzBrowser.exe google.com -w 800 -h 600\n\n" +
            "Skroty klawiszowe:\n" +
            "  F5        - Odswiez strone\n" +
            "  F11       - Pelny ekran\n" +
            "  Escape    - Wyjdz z pelnego ekranu\n" +
            "  Alt+F4    - Zamknij",
            "SzBrowser - Pomoc",
            MessageBoxButtons.OK,
            MessageBoxIcon.Information
        );
    }
}

public class BrowserForm : Form
{
    private WebView2 webView;
    private readonly string initialUrl;
    private ContextMenuStrip appMenu;
    private Button menuButton;

    public BrowserForm(string url, int? width, int? height)
    {
        this.initialUrl = url;
        InitializeComponents(width, height);
        InitializeWebView();
        InitializeAppMenu();
    }

    private void InitializeAppMenu()
    {
        appMenu = new ContextMenuStrip();
        appMenu.Items.Add("Kartoteka", null, (s, e) => Navigate("http://localhost:5173/kadry/kartoteka?view=compact"));
        appMenu.Items.Add("Nieobecnosci", null, (s, e) => Navigate("http://localhost:5173/kadry/nieobecnosci?view=compact"));
        appMenu.Items.Add(new ToolStripSeparator());
        appMenu.Items.Add("DevTools (F12)", null, (s, e) => webView?.CoreWebView2?.OpenDevToolsWindow());
    }

    private void ShowAppMenu()
    {
        // Show menu below the menu button
        var pos = menuButton.PointToScreen(new Point(0, menuButton.Height));
        appMenu.Show(pos);
    }

    protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
    {
        // Ctrl+M - show menu
        if (keyData == (Keys.Control | Keys.M))
        {
            ShowAppMenu();
            return true;
        }
        // F12 - DevTools
        if (keyData == Keys.F12)
        {
            webView?.CoreWebView2?.OpenDevToolsWindow();
            return true;
        }
        // F5 - Refresh
        if (keyData == Keys.F5)
        {
            webView?.CoreWebView2?.Reload();
            return true;
        }
        // F11 - Fullscreen
        if (keyData == Keys.F11)
        {
            ToggleFullscreen();
            return true;
        }
        return base.ProcessCmdKey(ref msg, keyData);
    }

    private void InitializeComponents(int? width, int? height)
    {
        // Get screen dimensions
        var screen = Screen.PrimaryScreen.WorkingArea;

        // Default size: 3/4 of screen
        int defaultWidth = (int)(screen.Width * 0.75);
        int defaultHeight = (int)(screen.Height * 0.75);

        int windowWidth = width ?? defaultWidth;
        int windowHeight = height ?? defaultHeight;

        // Ensure minimum size
        windowWidth = Math.Max(windowWidth, 400);
        windowHeight = Math.Max(windowHeight, 300);

        // Ensure doesn't exceed screen
        windowWidth = Math.Min(windowWidth, screen.Width);
        windowHeight = Math.Min(windowHeight, screen.Height);

        // Calculate center position
        int left = screen.Left + (screen.Width - windowWidth) / 2;
        int top = screen.Top + (screen.Height - windowHeight) / 2;

        // Form settings
        this.Text = "SzBrowser";
        this.Size = new Size(windowWidth, windowHeight);
        this.Location = new Point(left, top);
        this.StartPosition = FormStartPosition.Manual;
        this.BackColor = Color.FromArgb(32, 33, 36);
        this.MinimumSize = new Size(400, 300);

        // WebView2 - fills entire window
        webView = new WebView2
        {
            Dock = DockStyle.Fill,
            DefaultBackgroundColor = Color.FromArgb(32, 33, 36)
        };

        // Menu button in top-right corner
        menuButton = new Button
        {
            Text = "☰",
            Font = new Font("Segoe UI", 12, FontStyle.Bold),
            Size = new Size(36, 28),
            FlatStyle = FlatStyle.Flat,
            BackColor = Color.FromArgb(60, 60, 60),
            ForeColor = Color.White,
            Cursor = Cursors.Hand,
            Anchor = AnchorStyles.Top | AnchorStyles.Right
        };
        menuButton.FlatAppearance.BorderSize = 0;
        menuButton.Click += (s, e) => ShowAppMenu();

        this.Controls.Add(webView);
        this.Controls.Add(menuButton);
        menuButton.BringToFront();
        menuButton.Location = new Point(this.ClientSize.Width - menuButton.Width - 5, 5);

        // Keyboard shortcuts
        this.KeyPreview = true;
        this.KeyDown += BrowserForm_KeyDown;
    }

    private async void InitializeWebView()
    {
        try
        {
            // Use temp folder for WebView2 user data
            var userDataFolder = System.IO.Path.Combine(
                System.IO.Path.GetTempPath(),
                "SzBrowser_Data"
            );

            // Try to find local WebView2 runtime (for portable version)
            string browserExecutableFolder = null;
            var exeDir = System.IO.Path.GetDirectoryName(Application.ExecutablePath);
            var runtimeDir = System.IO.Path.Combine(exeDir, "WebView2Runtime");

            if (System.IO.Directory.Exists(runtimeDir))
            {
                // Find the actual runtime folder (e.g., Microsoft.WebView2.FixedVersionRuntime.xxx.x64)
                var dirs = System.IO.Directory.GetDirectories(runtimeDir, "Microsoft.WebView2.FixedVersionRuntime*");
                if (dirs.Length > 0)
                {
                    browserExecutableFolder = dirs[0];
                }
            }

            var env = await CoreWebView2Environment.CreateAsync(browserExecutableFolder, userDataFolder);
            await webView.EnsureCoreWebView2Async(env);

            // WebView2 settings
            webView.CoreWebView2.Settings.IsStatusBarEnabled = false;
            webView.CoreWebView2.Settings.AreDefaultContextMenusEnabled = true;
            webView.CoreWebView2.Settings.IsZoomControlEnabled = true;
            webView.CoreWebView2.Settings.AreDevToolsEnabled = true;

            // Update title on navigation
            webView.CoreWebView2.DocumentTitleChanged += (s, e) =>
            {
                this.Text = string.IsNullOrEmpty(webView.CoreWebView2.DocumentTitle)
                    ? "SzBrowser"
                    : webView.CoreWebView2.DocumentTitle;
            };


            // Navigate to URL
            Navigate(initialUrl);
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                $"Blad inicjalizacji WebView2.\n\n" +
                $"Upewnij sie, ze Microsoft Edge WebView2 Runtime jest zainstalowany.\n\n" +
                $"Pobierz z: https://developer.microsoft.com/en-us/microsoft-edge/webview2/\n\n" +
                $"Blad: {ex.Message}",
                "SzBrowser - Blad",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error
            );
            this.Close();
        }
    }

    private void Navigate(string url)
    {
        if (string.IsNullOrWhiteSpace(url)) return;

        url = url.Trim();

        // Add protocol if missing
        if (!url.StartsWith("http://") && !url.StartsWith("https://") && !url.StartsWith("file://"))
        {
            url = "https://" + url;
        }

        try
        {
            webView.CoreWebView2?.Navigate(url);
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                $"Nie mozna otworzyc adresu: {url}\n\nBlad: {ex.Message}",
                "SzBrowser - Blad",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning
            );
        }
    }

    private void BrowserForm_KeyDown(object sender, KeyEventArgs e)
    {
        switch (e.KeyCode)
        {
            case Keys.F5:
                webView?.Reload();
                e.Handled = true;
                break;

            case Keys.F11:
                ToggleFullscreen();
                e.Handled = true;
                break;

            case Keys.Escape:
                if (this.FormBorderStyle == FormBorderStyle.None)
                {
                    ExitFullscreen();
                    e.Handled = true;
                }
                break;

            case Keys.F12:
                webView?.CoreWebView2?.OpenDevToolsWindow();
                e.Handled = true;
                break;
        }

        // Ctrl+M - show app menu
        if (e.Control && e.KeyCode == Keys.M)
        {
            ShowAppMenu();
            e.Handled = true;
        }
    }

    private Size savedSize;
    private Point savedLocation;
    private FormBorderStyle savedBorderStyle;

    private void ToggleFullscreen()
    {
        if (this.FormBorderStyle == FormBorderStyle.None)
        {
            ExitFullscreen();
        }
        else
        {
            EnterFullscreen();
        }
    }

    private void EnterFullscreen()
    {
        savedSize = this.Size;
        savedLocation = this.Location;
        savedBorderStyle = this.FormBorderStyle;

        this.FormBorderStyle = FormBorderStyle.None;
        this.WindowState = FormWindowState.Maximized;
    }

    private void ExitFullscreen()
    {
        this.FormBorderStyle = savedBorderStyle;
        this.WindowState = FormWindowState.Normal;
        this.Size = savedSize;
        this.Location = savedLocation;
    }

    protected override void OnFormClosing(FormClosingEventArgs e)
    {
        webView?.Dispose();
        base.OnFormClosing(e);
    }
}
