using IPAHub.Core.Models;

namespace IPAHub.Core.Abstractions;

public interface IIpaInstaller
{
    Task<InstallResult> InstallAsync(string filePath, InstallOptions options, CancellationToken cancellationToken = default);
}
