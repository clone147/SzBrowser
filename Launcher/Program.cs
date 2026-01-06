using System;
using System.Diagnostics;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Reflection;
using System.Windows.Forms;

class Program
{
    static readonly string AppName = "SzBrowser";
    static readonly string InstallPath = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        AppName
    );
    static readonly string ExePath = Path.Combine(InstallPath, "SzBrowser.exe");
    static readonly string VersionFile = Path.Combine(InstallPath, ".version");
    static readonly string CurrentVersion = "1.0.1";

    [STAThread]
    static void Main(string[] args)
    {
        Application.EnableVisualStyles();
        Application.SetCompatibleTextRenderingDefault(false);

        try
        {
            if (!File.Exists(ExePath) || NeedsUpdate())
            {
                ExtractBrowser();
            }

            LaunchBrowser(args);
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                $"Blad uruchamiania SzBrowser:\n\n{ex.Message}",
                "SzBrowser - Blad",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error
            );
        }
    }

    static bool NeedsUpdate()
    {
        if (!File.Exists(VersionFile))
            return true;

        string installedVersion = File.ReadAllText(VersionFile).Trim();
        return installedVersion != CurrentVersion;
    }

    static void ExtractBrowser()
    {
        var progressForm = new Form
        {
            Text = "SzBrowser",
            Size = new System.Drawing.Size(450, 130),
            StartPosition = FormStartPosition.CenterScreen,
            FormBorderStyle = FormBorderStyle.FixedDialog,
            MaximizeBox = false,
            MinimizeBox = false
        };

        var label = new Label
        {
            Text = "Rozpakowywanie SzBrowser...\nProsze czekac, to zajmie chwile przy pierwszym uruchomieniu.",
            AutoSize = false,
            TextAlign = System.Drawing.ContentAlignment.MiddleCenter,
            Dock = DockStyle.Fill,
            Font = new System.Drawing.Font("Segoe UI", 10)
        };

        var progressBar = new ProgressBar
        {
            Style = ProgressBarStyle.Marquee,
            MarqueeAnimationSpeed = 30,
            Dock = DockStyle.Bottom,
            Height = 25
        };

        progressForm.Controls.Add(label);
        progressForm.Controls.Add(progressBar);
        progressForm.Show();
        Application.DoEvents();

        try
        {
            if (Directory.Exists(InstallPath))
            {
                try { Directory.Delete(InstallPath, true); } catch { }
            }

            Directory.CreateDirectory(InstallPath);

            var assembly = Assembly.GetExecutingAssembly();
            var resourceName = assembly.GetManifestResourceNames()
                .FirstOrDefault(n => n.EndsWith(".zip", StringComparison.OrdinalIgnoreCase));

            if (resourceName == null)
            {
                throw new Exception("Nie znaleziono osadzonego archiwum!");
            }

            using (var stream = assembly.GetManifestResourceStream(resourceName))
            {
                using (var archive = new ZipArchive(stream, ZipArchiveMode.Read))
                {
                    archive.ExtractToDirectory(InstallPath);
                }
            }

            File.WriteAllText(VersionFile, CurrentVersion);
        }
        finally
        {
            progressForm.Close();
        }
    }

    static void LaunchBrowser(string[] args)
    {
        var psi = new ProcessStartInfo
        {
            FileName = ExePath,
            UseShellExecute = false,
            WorkingDirectory = InstallPath
        };

        foreach (var arg in args)
        {
            psi.ArgumentList.Add(arg);
        }

        Process.Start(psi);
    }
}
