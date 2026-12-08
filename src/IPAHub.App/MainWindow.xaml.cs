using System.IO;
using System.IO.Compression;
using System.Windows;
using Microsoft.Win32;
using IPAHub.Core.Models;
using IPAHub.Infrastructure.Services;

namespace IPAHub.App;

public partial class MainWindow : Window
{
    private readonly IpaInspector _inspector = new();
    private readonly IpaInstaller _installer = new();
    private string? _selectedIpa;

    public MainWindow()
    {
        InitializeComponent();
        Log("IPA Hub started. Select an IPA package to begin.");
    }

    private void BrowseButton_Click(object sender, RoutedEventArgs e)
    {
        var dialog = new OpenFileDialog
        {
            Title = "Select an IPA package",
            Filter = "iOS application packages (*.ipa)|*.ipa|All files (*.*)|*.*",
            CheckFileExists = true
        };

        if (dialog.ShowDialog(this) != true) return;
        _selectedIpa = dialog.FileName;
        FileNameText.Text = Path.GetFileName(_selectedIpa);
        FileDetailsText.Text = $"{new FileInfo(_selectedIpa).Length / 1024d / 1024d:F2} MB  ·  { _selectedIpa }";
        InstallButton.IsEnabled = true;
        ClearMetadata();
        Log($"Selected: {_selectedIpa}");
    }

    private async void InspectButton_Click(object sender, RoutedEventArgs e)
    {
        if (_selectedIpa is null) { Log("Select an IPA file first."); return; }

        try
        {
            InspectButtonBusy(true);
            var info = await _inspector.InspectAsync(_selectedIpa);
            BundleIdText.Text = info.BundleIdentifier ?? "Unavailable";
            DisplayNameText.Text = info.DisplayName ?? "Unavailable";
            VersionText.Text = info.Version ?? "Unavailable";
            MinimumOsText.Text = info.MinimumOsVersion ?? "Unavailable";
            ArchiveStatusText.Text = info.ArchiveValid ? "Readable ZIP" : "Invalid archive";
            PlistFormatText.Text = info.InfoPlistFormat;
            InspectionMessageText.Text = info.Message;
            Log($"Inspection: {info.Message}");
        }
        catch (Exception ex)
        {
            Log($"Inspection failed: {ex.Message}");
            MessageBox.Show(this, ex.Message, "IPA inspection error", MessageBoxButton.OK, MessageBoxImage.Error);
        }
        finally { InspectButtonBusy(false); }
    }

    private async void InstallButton_Click(object sender, RoutedEventArgs e)
    {
        if (_selectedIpa is null) return;

        var confirm = MessageBox.Show(this,
            "Install this IPA on the connected iOS device?\n\nThe device must be paired and the application must have a valid signing setup.",
            "Confirm installation", MessageBoxButton.YesNo, MessageBoxImage.Warning);
        if (confirm != MessageBoxResult.Yes) return;

        try
        {
            InstallButton.IsEnabled = false;
            Log("Starting installation...");

            if (VerifyArchiveCheck.IsChecked == true)
            {
                using var archive = ZipFile.OpenRead(_selectedIpa);
                var buffer = new byte[81920];
                foreach (var entry in archive.Entries)
                {
                    if (entry.FullName.EndsWith("/", StringComparison.Ordinal)) continue;
                    using var entryStream = entry.Open();
                    while (entryStream.Read(buffer, 0, buffer.Length) > 0) { }
                }
                Log($"ZIP integrity check passed ({archive.Entries.Count} entries read).");
            }

            var options = new InstallOptions
            {
                InstallerExecutable = InstallerPathText.Text.Trim(),
                VerifyArchiveBeforeInstall = VerifyArchiveCheck.IsChecked == true,
                SaveLog = SaveLogCheck.IsChecked == true
            };

            var result = await _installer.InstallAsync(_selectedIpa, options);
            if (!string.IsNullOrWhiteSpace(result.Output)) Log(result.Output.Trim());
            if (!string.IsNullOrWhiteSpace(result.Error)) Log("ERROR: " + result.Error.Trim());

            Log(result.Success ? "Installation process completed successfully." : $"Installation failed (exit code {result.ExitCode}).");

            if (options.SaveLog) SaveLog(result);
            MessageBox.Show(this,
                result.Success ? "The installer reported success." : $"Installation failed.\n\n{result.Error}\n{result.Output}",
                result.Success ? "Installation complete" : "Installation failed",
                MessageBoxButton.OK, result.Success ? MessageBoxImage.Information : MessageBoxImage.Error);
        }
        catch (InvalidDataException ex)
        {
            Log("Archive verification failed: " + ex.Message);
            MessageBox.Show(this, ex.Message, "Invalid IPA archive", MessageBoxButton.OK, MessageBoxImage.Error);
        }
        catch (Exception ex)
        {
            Log("Installation error: " + ex.Message);
            MessageBox.Show(this, ex.Message, "Installation error", MessageBoxButton.OK, MessageBoxImage.Error);
        }
        finally { InstallButton.IsEnabled = _selectedIpa is not null; }
    }

    private void SaveLog(InstallResult result)
    {
        var directory = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "IPAHub", "Logs");
        Directory.CreateDirectory(directory);
        var path = Path.Combine(directory, $"install-{DateTime.Now:yyyyMMdd-HHmmss}.log");
        File.WriteAllText(path, $"IPA: {_selectedIpa}{Environment.NewLine}Exit code: {result.ExitCode}{Environment.NewLine}{result.Output}{Environment.NewLine}{result.Error}");
        Log($"Log saved: {path}");
    }

    private void ClearMetadata()
    {
        BundleIdText.Text = DisplayNameText.Text = VersionText.Text = MinimumOsText.Text = "—";
        ArchiveStatusText.Text = "Not inspected";
        PlistFormatText.Text = "—";
        InspectionMessageText.Text = "Run Inspect to read package metadata.";
    }

    private void InspectButtonBusy(bool busy) { }
    private void Log(string message)
    {
        LogTextBox.AppendText($"[{DateTime.Now:HH:mm:ss}] {message}{Environment.NewLine}");
        LogTextBox.ScrollToEnd();
    }
}
