namespace IPAHub.Core.Models;

public sealed record IpaPackageInfo(
    string FilePath,
    string FileName,
    long FileSize,
    bool ArchiveValid,
    string? BundleIdentifier,
    string? DisplayName,
    string? Version,
    string? MinimumOsVersion,
    string InfoPlistFormat,
    string Message);
