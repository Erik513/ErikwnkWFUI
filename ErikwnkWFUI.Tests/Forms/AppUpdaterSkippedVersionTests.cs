using System.Net.Http;
using ErikwnkCore.Updater;
using ErikwnkWFUI.Forms;
using ErikwnkWFUI.Tests.Infrastructure;

namespace ErikwnkWFUI.Tests.Forms;

/// <summary>The skipped version is kept by the library (opt-in): a version that was skipped is not asked for again, a newer one is, and the file can be forgotten.</summary>
[Collection("SkippedVersionFolder")]
public class AppUpdaterSkippedVersionTests : IDisposable
{
    private readonly string _folder = Path.Combine(Path.GetTempPath(), "wfui-skip-" + Guid.NewGuid().ToString("N"));

    public AppUpdaterSkippedVersionTests()
    {
        AppUpdater.SkippedVersionDirectory = _folder;
    }

    public void Dispose()
    {
        AppUpdater.SkippedVersionDirectory = null;

        if (Directory.Exists(_folder))
            Directory.Delete(_folder, true);
    }

    private static AppUpdater Updater(bool remember)
    {
        return new AppUpdater("o", "r", new HttpClient(), new HttpClient()) { RememberSkippedVersion = remember };
    }

    private static UpdateCheckResult Release(string version)
    {
        return new UpdateCheckResult(Version.Parse(version), "https://example.com/r", null);
    }

    [Fact]
    public void ASkippedVersion_IsRemembered_ANewerOneIsNot_AndNothingIsKeptWithoutTheSwitch()
    {
        AppUpdater updater = Updater(true);
        Assert.False(updater.IsSkipped(Release("2.0.0")));

        updater.InvokePrivate("RememberSkipped", Release("2.0.0"));

        Assert.True(updater.IsSkipped(Release("2.0.0")));
        Assert.True(updater.IsSkipped(Release("1.9.0")));
        Assert.False(updater.IsSkipped(Release("2.0.1")));
        Assert.False(Updater(false).IsSkipped(Release("2.0.0")));
    }

    [Fact]
    public void ForgettingIt_AsksAgain_AndAnUnreadableFileIsNotASkip()
    {
        AppUpdater updater = Updater(true);
        updater.InvokePrivate("RememberSkipped", Release("2.0.0"));
        updater.ForgetSkippedVersion();

        Assert.False(updater.IsSkipped(Release("2.0.0")));

        Directory.CreateDirectory(_folder);
        File.WriteAllText(Path.Combine(_folder, "skipped-update.txt"), "not a version");
        Assert.False(updater.IsSkipped(Release("2.0.0")));
        Assert.False(updater.IsSkipped(null!));
    }
}
