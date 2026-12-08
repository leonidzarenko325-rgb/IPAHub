using IPAHub.Core.Models;

namespace IPAHub.Core.Abstractions;

public interface IIpaInspector
{
    Task<IpaPackageInfo> InspectAsync(string filePath, CancellationToken cancellationToken = default);
}
