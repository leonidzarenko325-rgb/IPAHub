namespace IPAHub.Core.Models;

public sealed class InstallOptions
{
    public string InstallerExecutable { get; set; } = "ideviceinstaller";
    public bool VerifyArchiveBeforeInstall { get; set; } = true;
    public bool SaveLog { get; set; } = true;
}
