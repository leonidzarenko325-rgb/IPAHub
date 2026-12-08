namespace IPAHub.Core.Models;

public sealed record InstallResult(bool Success, int ExitCode, string Output, string Error);
