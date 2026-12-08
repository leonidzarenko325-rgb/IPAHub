using System.IO.Compression;
using System.Xml.Linq;
using IPAHub.Core.Abstractions;
using IPAHub.Core.Models;

namespace IPAHub.Infrastructure.Services;

public sealed class IpaInspector : IIpaInspector
{
    public async Task<IpaPackageInfo> InspectAsync(string filePath, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(filePath) || !File.Exists(filePath))
            throw new FileNotFoundException("IPA file was not found.", filePath);

        var file = new FileInfo(filePath);
        try
        {
            using var archive = ZipFile.OpenRead(filePath);
            var plistEntry = archive.Entries.FirstOrDefault(e =>
                e.FullName.EndsWith("/Info.plist", StringComparison.OrdinalIgnoreCase) &&
                e.FullName.Contains("Payload/", StringComparison.OrdinalIgnoreCase));

            if (plistEntry is null)
                return new IpaPackageInfo(filePath, file.Name, file.Length, true, null, null, null, null,
                    "Not found", "ZIP is readable, but Payload/.../Info.plist was not found.");

            await using var stream = plistEntry.Open();
            using var memory = new MemoryStream();
            await stream.CopyToAsync(memory, cancellationToken);
            var bytes = memory.ToArray();

            // XML plist is parsed without external dependencies. Binary plist is identified and reported.
            if (bytes.Length >= 8 && System.Text.Encoding.ASCII.GetString(bytes, 0, 8) == "bplist00")
                return new IpaPackageInfo(filePath, file.Name, file.Length, true, null, null, null, null,
                    "Binary plist", "Archive is readable. Info.plist is binary; metadata decoding is not included in this starter build.");

            var doc = XDocument.Parse(System.Text.Encoding.UTF8.GetString(bytes));
            var dict = doc.Descendants("dict").FirstOrDefault();
            var values = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            if (dict is not null)
            {
                var nodes = dict.Elements().ToList();
                for (var i = 0; i + 1 < nodes.Count; i += 2)
                {
                    if (nodes[i].Name.LocalName == "key")
                        values[nodes[i].Value] = nodes[i + 1].Value;
                }
            }

            string? Get(string key) => values.TryGetValue(key, out var value) ? value : null;
            return new IpaPackageInfo(filePath, file.Name, file.Length, true,
                Get("CFBundleIdentifier"), Get("CFBundleDisplayName") ?? Get("CFBundleName"),
                Get("CFBundleShortVersionString") ?? Get("CFBundleVersion"),
                Get("MinimumOSVersion"), "XML plist", "IPA archive and XML Info.plist were read successfully.");
        }
        catch (InvalidDataException ex)
        {
            return new IpaPackageInfo(filePath, file.Name, file.Length, false, null, null, null, null,
                "Invalid", $"The file is not a valid readable ZIP archive: {ex.Message}");
        }
    }
}
