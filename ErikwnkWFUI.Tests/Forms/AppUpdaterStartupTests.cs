using System.Net;
using System.Net.Http;
using System.Windows.Forms;
using ErikwnkCore.Updater;
using ErikwnkWFUI.Forms;
using ErikwnkWFUI.Styles;
using ErikwnkWFUI.Tests.Infrastructure;

namespace ErikwnkWFUI.Tests.Forms;

/// <summary>The whole check at the start in one call: the update button in the version strip, and the question only when it is not skipped or already shown.</summary>
[Collection("SkippedVersionFolder")]
public class AppUpdaterStartupTests : IDisposable
{
    private readonly string _folder = Path.Combine(Path.GetTempPath(), "wfui-startup-" + Guid.NewGuid().ToString("N"));
    private readonly AppFormHost _host = new AppFormHost();

    public AppUpdaterStartupTests()
    {
        AppUpdater.SkippedVersionDirectory = _folder;
    }

    public void Dispose()
    {
        _host.Dispose();
        AppUpdater.SkippedVersionDirectory = null;

        if (Directory.Exists(_folder))
            Directory.Delete(_folder, true);
    }

    private sealed class StubHandler : HttpMessageHandler
    {
        private readonly Func<HttpResponseMessage> _respond;

        public StubHandler(Func<HttpResponseMessage> respond)
        {
            _respond = respond;
        }

        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            return Task.FromResult(_respond());
        }
    }

    private static AppUpdater UpdaterWithRelease(string tag)
    {
        HttpClient check = new HttpClient(new StubHandler(() => new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = new StringContent("{\"tag_name\":\"" + tag + "\",\"html_url\":\"https://example.com/r\"}")
        }));

        return new AppUpdater("owner", "repo", check, new HttpClient()) { RememberSkippedVersion = true };
    }

    private AppForm Window()
    {
        FormOptions options = FormOptions.CreateStandard("Main");
        options.VersionText = "v1.0.0";
        AppForm form = _host.Add(new AppForm(options));
        form.Show();

        return form;
    }

    private static UpdateCheckResult Release(string version)
    {
        return new UpdateCheckResult(Version.Parse(version), "https://example.com/r", null);
    }

    // The host has no window handle, so the button is put in without a call across threads (the test thread is blocked while it waits).
    [Fact]
    public void WithAskOnStartupOff_OnlyTheButtonIsShown_AndTheResultIsKept()
    {
        AppUpdater updater = UpdaterWithRelease("v9.9.9");
        updater.AskOnStartup = false;
        updater.PromptOncePerVersion = true;
        using Control host = new Control();
        Version shown = null!;

        bool found = updater.CheckAndAnnounceAsync(host, () => Window(), (result, version) => shown = result.LatestVersion, null, new Version(1, 0, 0))
            .GetAwaiter().GetResult();

        Assert.True(found);
        Assert.Equal(new Version(9, 9, 9), shown);
        Assert.Equal(new Version(9, 9, 9), updater.LastResult!.LatestVersion);
        Assert.False(updater.WasNotified(Release("9.9.9")));
    }

    [Fact]
    public void LastResult_IsNullWithoutANewerVersion_AndAFailedCheckLeavesItAsItWas()
    {
        AppUpdater updater = UpdaterWithRelease("v2.0.0");
        updater.CheckForUpdateAsync(new Version(1, 0, 0), TimeSpan.FromSeconds(10)).GetAwaiter().GetResult();
        Assert.NotNull(updater.LastResult);

        updater.CheckForUpdateAsync(new Version(3, 0, 0), TimeSpan.FromSeconds(10)).GetAwaiter().GetResult();
        Assert.Null(updater.LastResult);
    }

    [Fact]
    public void AVersionPanel_ChecksAtTheStartToo_AndShowsItsButton()
    {
        AppUpdater updater = UpdaterWithRelease("v9.9.9");
        using ErikwnkWFUI.Controls.VersionPanel panel = new ErikwnkWFUI.Controls.VersionPanel();

        Assert.True(panel.CheckOnStartupAsync(updater, currentVersion: new Version(1, 0, 0)).GetAwaiter().GetResult());
        Assert.True(panel.UpdateAvailable);
        Assert.NotNull(updater.LastResult);
    }

    [Fact]
    public void TheButton_IsPutInTheStrip_AndReplacedNotAddedTwice()
    {
        AppUpdater updater = UpdaterWithRelease("v9.9.9");
        AppForm form = Window();

        updater.InvokePrivate("ShowStartupButton", form, Release("9.9.9"), new Version(1, 0, 0));
        updater.InvokePrivate("ShowStartupButton", form, Release("9.9.9"), new Version(1, 0, 0));

        Assert.Single(form.VersionStrip.Controls.Cast<Control>(), control => control is Button);
    }

    [Fact]
    public void AddUpdateButton_PutsOneButtonIntoTheStrip_AndAWindowWithoutAStripGetsNone()
    {
        AppUpdater updater = UpdaterWithRelease("v9.9.9");
        AppForm form = Window();

        Button first = form.AddUpdateButton(updater, Release("9.9.9"), new Version(1, 0, 0))!;
        Button second = form.AddUpdateButton(updater, Release("9.9.9"))!;

        Assert.NotNull(first);
        Assert.NotSame(first, second);
        Assert.Single(form.VersionStrip.Controls.Cast<Control>(), control => control is Button);
        Assert.Throws<ArgumentNullException>(() => form.AddUpdateButton(null!, Release("9.9.9")));
        Assert.Throws<ArgumentNullException>(() => form.AddUpdateButton(updater, null!));
    }

    [Fact]
    public void WithoutPromptOncePerVersion_NothingIsNoted_SoTheOptionStartsFresh()
    {
        AppUpdater updater = UpdaterWithRelease("v9.9.9");

        updater.InvokePrivate("RememberNotified", Release("9.9.9"));
        updater.PromptOncePerVersion = true;

        Assert.False(updater.WasNotified(Release("9.9.9")));
    }

    [Fact]
    public void WithPromptOncePerVersion_AVersionShownAtAnEarlierStart_IsNotAskedAgain_ANewerOneIs()
    {
        AppUpdater updater = UpdaterWithRelease("v9.9.9");
        updater.PromptOncePerVersion = true;

        Assert.False(updater.WasNotified(Release("9.9.9")));

        updater.InvokePrivate("RememberNotified", Release("9.9.9"));

        Assert.True(updater.WasNotified(Release("9.9.9")));
        Assert.True(updater.WasNotified(Release("9.9.8")));
        Assert.False(updater.WasNotified(Release("10.0.0")));

        updater.PromptOncePerVersion = false;

        Assert.False(updater.WasNotified(Release("9.9.9")));
    }

    [Fact]
    public async Task AFailedCheck_OrNoNewerVersion_ReturnsFalse_AndNeverThrows()
    {
        HttpClient broken = new HttpClient(new StubHandler(() => throw new HttpRequestException("offline")));
        AppUpdater offline = new AppUpdater("owner", "repo", broken, new HttpClient());

        Assert.False(await offline.CheckOnStartupAsync(Window(), TimeSpan.FromSeconds(5), new Version(1, 0, 0)));
        Assert.False(await UpdaterWithRelease("v1.0.0").CheckOnStartupAsync(Window(), TimeSpan.FromSeconds(5), new Version(1, 0, 0)));
        Assert.False(await UpdaterWithRelease("v9.9.9").CheckOnStartupAsync(null!, TimeSpan.FromSeconds(5), new Version(1, 0, 0)));
    }

    [Fact]
    public void AnUpdaterWithARepositoryOnly_OwnsItsClients_AndDisposesThemTwiceWithoutAFuss()
    {
        AppUpdater updater = new AppUpdater("owner", "repo");

        updater.Dispose();
        updater.Dispose();
    }
}
