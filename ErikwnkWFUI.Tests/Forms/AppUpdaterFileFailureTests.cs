using System.Net.Http;
using ErikwnkCore.Updater;
using ErikwnkWFUI.Forms;
using ErikwnkWFUI.Tests.Infrastructure;

namespace ErikwnkWFUI.Tests.Forms;

/// <summary>The notes of the updater that cannot be read or written (locked, or a folder in the place): never an error, at worst the question comes again.</summary>
[Collection("SkippedVersionFolder")]
public class AppUpdaterFileFailureTests : IDisposable
{
    private readonly string _folder = Path.Combine(Path.GetTempPath(), "wfui-note-" + Guid.NewGuid().ToString("N"));

    public AppUpdaterFileFailureTests()
    {
        Directory.CreateDirectory(_folder);
        AppUpdater.SkippedVersionDirectory = _folder;
    }

    public void Dispose()
    {
        AppUpdater.SkippedVersionDirectory = null;
        Directory.Delete(_folder, true);
    }

    private static AppUpdater Updater()
    {
        return new AppUpdater("o", "r", new HttpClient(), new HttpClient()) { RememberSkippedVersion = true, PromptOncePerVersion = true };
    }

    private static UpdateCheckResult Release()
    {
        return new UpdateCheckResult(new Version(2, 0, 0), "https://example.com/r", null);
    }

    [Theory]
    [InlineData("skipped-update.txt")]
    [InlineData("notified-update.txt")]
    public void ALockedNote_CountsAsNone(string name)
    {
        string path = Path.Combine(_folder, name);
        File.WriteAllText(path, "2.0.0");
        AppUpdater updater = Updater();

        using (new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.None))
        {
            Assert.False(updater.IsSkipped(Release()));
            Assert.False(updater.WasNotified(Release()));
            updater.ForgetSkippedVersion();
        }

        Assert.True(File.Exists(path));
    }

    [Theory]
    [InlineData("RememberSkipped", "skipped-update.txt")]
    [InlineData("RememberNotified", "notified-update.txt")]
    public void ANoteThatCannotBeWritten_IsNoError(string method, string name)
    {
        Directory.CreateDirectory(Path.Combine(_folder, name));
        AppUpdater updater = Updater();

        updater.InvokePrivate(method, Release());

        Assert.False(updater.IsSkipped(Release()));
        Assert.False(updater.WasNotified(Release()));
    }
}
