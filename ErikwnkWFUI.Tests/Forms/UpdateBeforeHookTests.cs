using System.Net.Http;
using System.Windows.Forms;
using ErikwnkCore.Updater;
using ErikwnkWFUI.Forms;
using ErikwnkWFUI.Tests.Controls.ToastFormTests;
using ErikwnkWFUI.Tests.Infrastructure;

namespace ErikwnkWFUI.Tests.Forms;

/// <summary><c>AppUpdater.BeforeUpdate</c>: asked after "Update now" and before the download; false stops the update, and nothing is remembered or opened.</summary>
// The tests wait with .Result on purpose: the dialog is modal on the test thread.
#pragma warning disable xUnit1031
[Collection(AccentColorTestCollection.Name)]
public class UpdateBeforeHookTests : ToastTestBase
{
    private sealed class CountingHandler : HttpMessageHandler
    {
        public int Requests;

        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            Requests++;

            return Task.FromResult(new HttpResponseMessage(System.Net.HttpStatusCode.NotFound));
        }
    }

    private static System.Windows.Forms.Timer ClickUpdate()
    {
        System.Windows.Forms.Timer timer = new System.Windows.Forms.Timer { Interval = 30 };
        timer.Tick += (sender, e) =>
        {
            Application.OpenForms.OfType<UpdateAvailableForm>().FirstOrDefault()?.AcceptButton!.PerformClick();
        };
        timer.Start();

        return timer;
    }

    [Fact]
    public void False_StopsTheUpdate_NothingIsDownloaded_AndItIsAskedAgainTheNextTime()
    {
        CountingHandler download = new CountingHandler();
        Form owner = Host();
        List<Form?> asked = new List<Form?>();
        AppUpdater updater = new AppUpdater("o", "r", new HttpClient(), new HttpClient(download))
        {
            BeforeUpdate = window =>
            {
                asked.Add(window);

                return false;
            }
        };
        UpdateCheckResult result = new UpdateCheckResult(new Version(9, 0, 0), "https://example.com/r", "https://example.com/app.exe");

        using (System.Windows.Forms.Timer timer = ClickUpdate())
        {
            Assert.Equal(UpdateOutcome.Cancelled, updater.ShowUpdatePromptAsync(result, new Version(1, 0, 0), owner).Result);
            Assert.Equal(UpdateOutcome.Cancelled, updater.ShowUpdatePromptAsync(result, new Version(1, 0, 0), owner).Result);
        }

        Assert.Equal(new Form?[] { owner, owner }, asked);
        Assert.Equal(0, download.Requests);
        Assert.False(updater.IsSkipped(result));
    }

    [Fact]
    public void True_GoesOnWithTheUpdate_AfterTheQuestion()
    {
        List<string> order = new List<string>();
        Form owner = Host();

        using System.Windows.Forms.Timer timer = ClickUpdate();
        UpdateOutcome outcome = UpdatePrompt.ShowAsync(
            window => { order.Add("asked"); return true; },
            "1", "2",
            (progress, token) => { order.Add("applied"); return Task.FromResult(true); },
            owner, null, null, null, null, false, true, null, "").Result;

        Assert.Equal(UpdateOutcome.Applied, outcome);
        Assert.Equal(new[] { "asked", "applied" }, order);
    }
}
