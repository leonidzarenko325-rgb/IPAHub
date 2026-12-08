using Xunit;

namespace IPAHub.Tests;

public sealed class BasicTests
{
    [Fact]
    public void InstallOptions_HaveSafeDefaults()
    {
        var options = new IPAHub.Core.Models.InstallOptions();
        Assert.Equal("ideviceinstaller", options.InstallerExecutable);
        Assert.True(options.VerifyArchiveBeforeInstall);
        Assert.True(options.SaveLog);
    }
}
