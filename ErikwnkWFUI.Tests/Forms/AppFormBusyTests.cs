using System.Net.Http;
using System.Windows.Forms;
using ErikwnkCore.Updater;
using ErikwnkWFUI.Forms;
using ErikwnkWFUI.Tests.Controls.ToastForms;
using ErikwnkWFUI.Tests.Infrastructure;

namespace ErikwnkWFUI.Tests.Forms;

/// <summary><c>AppForm.BusyReason</c>: closing asks, an update is held back.</summary>
// The tests wait with .Result on purpose: the dialog is modal on the test thread.
#pragma warning disable xUnit1031
[Collection(AccentColorTestCollection.Name)]
public class AppFormBusyTests : ToastTestBase
{
    // Answers every message box with the button of this result, and remembers that there was one.
    private static System.Windows.Forms.Timer Answer(DialogResult result, List<string> seen)
    {
        System.Windows.Forms.Timer timer = new System.Windows.Forms.Timer { Interval = 30 };
        timer.Tick += (sender, e) =>
        {
            Application.OpenForms.OfType<UpdateAvailableForm>().FirstOrDefault()?.AcceptButton!.PerformClick();
            MessageBoxForm? box = Application.OpenForms.OfType<MessageBoxForm>().FirstOrDefault();

            if (box == null)
                return;

            seen.Add(box.Text);
            // (The buttons stand in the order Yes, No; a box with one button has only OK.)
            box.GetPrivateField<List<Button>>("_dialogButtons")![result == DialogResult.No ? 1 : 0].PerformClick();
        };
        timer.Start();

        return timer;
    }

    private static AppForm Window(Func<string> busy)
    {
        AppForm form = new AppForm(new FormOptions { Title = "Window" }) { BusyReason = busy, StartPosition = FormStartPosition.Manual };
        form.Location = new System.Drawing.Point(-4000, -4000);
        form.Show();

        return form;
    }

    [Theory]
    [InlineData(DialogResult.No, false)]
    [InlineData(DialogResult.Yes, true)]
    public void ClosingWhileBusy_Asks(DialogResult answer, bool closed)
    {
        List<string> seen = new List<string>();
        using AppForm form = Window(() => "Working.");

        using (System.Windows.Forms.Timer timer = Answer(answer, seen))
            form.Close();

        Assert.Single(seen);
        Assert.Equal(closed, form.IsDisposed);

        if (!closed)
            form.BusyReason = null;
    }

    [Fact]
    public void ClosingWhileNotBusy_AsksNothing()
    {
        List<string> seen = new List<string>();
        using AppForm form = Window(() => "  ");

        using (System.Windows.Forms.Timer timer = Answer(DialogResult.No, seen))
            form.Close();

        Assert.Empty(seen);
        Assert.True(form.IsDisposed);
    }

    [Fact]
    public void ABusyWindow_HoldsBackAnUpdate_AndTheProgramIsNotAsked()
    {
        List<string> seen = new List<string>();
        bool asked = false;
        using AppForm form = Window(() => "Working.");
        AppUpdater updater = new AppUpdater("o", "r", new HttpClient(), new HttpClient()) { BeforeUpdate = _ => asked = true };
        UpdateCheckResult result = new UpdateCheckResult(new Version(9, 0, 0), "https://example.invalid/r", "https://example.invalid/app.exe");

        using (System.Windows.Forms.Timer timer = Answer(DialogResult.OK, seen))
            Assert.Equal(UpdateOutcome.Cancelled, updater.ShowUpdatePromptAsync(result, new Version(1, 0, 0), null).Result);

        Assert.Single(seen);
        Assert.False(asked);
        form.BusyReason = null;
    }
}
