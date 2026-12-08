
using System.Diagnostics;
using IPAHub.Core.Abstractions;
using IPAHub.Core.Models;

namespace IPAHub.Infrastructure.Services;

public sealed class IpaInstaller : IIpaInstaller
{
    public async Task<InstallResult> InstallAsync(
        string filePath,
        InstallOptions options,
        CancellationToken cancellationToken = default)
    {
        if (!File.Exists(filePath))
            return Fail("IPA file does not exist.");

        var installerPath = ResolveInstaller(options.InstallerExecutable);

        if (installerPath is null)
        {
            return Fail(
                "ideviceinstaller.exe was not found. " +
                "Place it in the Tools folder, add it to PATH, " +
                "or specify its full path in Advanced Settings.");
        }

        var fullIpaPath = Path.GetFullPath(filePath);

        var startInfo = new ProcessStartInfo
        {
            FileName = installerPath,
            UseShellExecute = false,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            CreateNoWindow = true,
            WorkingDirectory = AppContext.BaseDirectory
        };

        startInfo.ArgumentList.Add("-i");
        startInfo.ArgumentList.Add(fullIpaPath);

        try
        {
            using var process = new Process { StartInfo = startInfo };

            if (!process.Start())
                return Fail("Failed to start ideviceinstaller.");

            var stdoutTask = process.StandardOutput.ReadToEndAsync();
            var stderrTask = process.StandardError.ReadToEndAsync();

            try
            {
                await process.WaitForExitAsync(cancellationToken);
            }
            catch (OperationCanceledException)
            {
                try
                {
                    if (!process.HasExited)
                        process.Kill(entireProcessTree: true);
                }
                catch (InvalidOperationException)
                {
                    // Process already exited.
                }

                return Fail("Installation was cancelled.");
            }

            var output = await stdoutTask;
            var error = await stderrTask;

            return new InstallResult(
                process.ExitCode == 0,
                process.ExitCode,
                output,
                error);
        }
        catch (System.ComponentModel.Win32Exception ex)
        {
            return Fail($"Could not start installer: {ex.Message}");
        }
        catch (InvalidOperationException ex)
        {
            return Fail($"Installer process error: {ex.Message}");
        }
    }

    private static string? ResolveInstaller(string? configuredPath)
    {
        if (!string.IsNullOrWhiteSpace(configuredPath))
        {
            var configured = configuredPath.Trim().Trim('"');

            if (File.Exists(configured))
                return Path.GetFullPath(configured);

            // A configured but invalid path should not silently
            // launch a different executable.
            if (Path.IsPathRooted(configured) ||
                configured.Contains(Path.DirectorySeparatorChar) ||
                configured.Contains(Path.AltDirectorySeparatorChar))
                return null;
        }

        var appDirectory = AppContext.BaseDirectory;

        var candidates = new[]
        {
            Path.Combine(appDirectory, "ideviceinstaller.exe"),
            Path.Combine(appDirectory, "Tools", "ideviceinstaller.exe"),
            Path.Combine(appDirectory, "tools", "ideviceinstaller.exe")
        };

        foreach (var candidate in candidates)
        {
            if (File.Exists(candidate))
                return candidate;
        }

        var pathVariable = Environment.GetEnvironmentVariable("PATH");

        if (!string.IsNullOrWhiteSpace(pathVariable))
        {
            foreach (var directory in pathVariable.Split(
                Path.PathSeparator,
                StringSplitOptions.RemoveEmptyEntries |
                StringSplitOptions.TrimEntries))
            {
                var candidate = Path.Combine(
                    directory.Trim('"'),
                    "ideviceinstaller.exe");

                if (File.Exists(candidate))
                    return candidate;
            }
        }

        return null;
    }

    private static InstallResult Fail(string message)
    {
        return new InstallResult(false, -1, "", message);
    }
}
