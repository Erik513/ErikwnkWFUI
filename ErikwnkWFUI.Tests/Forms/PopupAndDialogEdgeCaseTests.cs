using System.Drawing;
using System.Windows.Forms;
using ErikwnkWFUI.Forms;
using ErikwnkWFUI.Styles;
using ErikwnkWFUI.Tests.Controls.ToastForms;
using ErikwnkWFUI.Tests.Infrastructure;

namespace ErikwnkWFUI.Tests.Forms;

/// <summary>Texts of nothing and of far too much, and windows that are gone, for toasts, info popups and the dialogs.</summary>
[Collection(AccentColorTestCollection.Name)]
public class PopupAndDialogEdgeCaseTests : ToastTestBase
{
    private static readonly string?[] Texts =
    {
        null, "", " ", "\r\n\r\n", "&", new string('W', 20000), string.Join("\n", Enumerable.Repeat("line", 500)),
    };

    [Fact]
    public void Toasts_TakeAnyText()
    {
        Form host = Host();

        foreach (string? text in Texts)
        {
            UIStyles.Toasts.ShowStandard(text!, host);
            Application.DoEvents();
            Current()?.Dispose();
        }
    }

    [Fact]
    public void Toasts_ForAWindowThatIsGone_DoNothing()
    {
        Form host = Host();
        host.Dispose();

        UIStyles.Toasts.ShowStandard("late", host);

        using LoadingToast loading = UIStyles.Toasts.ShowLoading(host, "late", delay: PopupDelay.Instant);
        loading.Text = "later";
        loading.Done("done");
        Assert.False(loading.IsShown);
    }

    [Fact]
    public void LoadingToasts_TakeAnyText_AndAreClosedTwice()
    {
        Form host = Host();

        foreach (string? text in Texts)
        {
            LoadingToast loading = UIStyles.Toasts.ShowLoading(host, text, text, delay: PopupDelay.Instant);
            loading.Text = text!;
            loading.Title = "";
            loading.Failed(text!);
            loading.Close();
            loading.Dispose();
        }
    }

    [Fact]
    public void AVeryLongText_DoesNotTakeSecondsToShow()
    {
        string text = new string('W', 10000);
        var watch = System.Diagnostics.Stopwatch.StartNew();

        using (Form message = UIStyles.Forms.CreateMessageStandard("m", details: text))
            _ = message.Handle;

        using (Form update = UIStyles.Forms.CreateUpdateAvailableStandard(text, text))
            _ = update.Handle;

        // (Half a minute before; the room is for a slow computer.)
        Assert.True(watch.ElapsedMilliseconds < 8000, watch.ElapsedMilliseconds + " ms");
    }

    [Fact]
    public void Dialogs_TakeAnyText_AndStayOnTheScreen()
    {
        foreach (string? text in Texts)
        {
            Form[] dialogs =
            {
                UIStyles.Forms.CreateMessageStandard(text!, text, details: text),
                UIStyles.Forms.CreateInputStandard(text!, text, text!, placeholder: text!),
                UIStyles.Forms.CreateTextStandard(text!, text),
                UIStyles.Forms.CreateProgressStandard(text!, text, cancelable: true),
                UIStyles.Forms.CreateUpdateAvailableStandard(text!, text!, releaseNotes: text),
                UIStyles.Forms.CreateStandard(text!),
            };

            foreach (Form dialog in dialogs)
            {
                using (dialog)
                {
                    Rectangle screen = Screen.FromControl(dialog).WorkingArea;
                    _ = dialog.Handle;
                    dialog.PerformLayout();

                    Assert.True(dialog.Width <= screen.Width && dialog.Height <= screen.Height,
                        $"{dialog.GetType().Name} {dialog.Size} for a text of {text?.Length ?? -1} characters");
                }
            }
        }
    }
}
