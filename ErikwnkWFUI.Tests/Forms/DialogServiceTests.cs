using System.Drawing;
using System.Windows.Forms;
using ErikwnkWFUI.Forms;
using ErikwnkWFUI.Localization;
using ErikwnkWFUI.Tests.Infrastructure;

namespace ErikwnkWFUI.Tests.Forms;

/// <summary>The real dialog service: each dialog is shown and answered from a timer, as a user would.</summary>
[Collection(AccentColorTestCollection.Name)]
public class DialogServiceTests
{
    // Runs the call; the dialog it opens is closed with this answer. Gives back the dialog's title.
    private static string Answer(DialogResult answer, Action call)
    {
        string title = "";
        var before = Application.OpenForms.Cast<Form>().ToList();
        using var timer = new System.Windows.Forms.Timer { Interval = 20 };
        timer.Tick += (sender, e) =>
        {
            Form? dialog = Application.OpenForms.Cast<Form>().FirstOrDefault(form => form.Modal && !before.Contains(form));

            if (dialog == null)
                return;

            timer.Stop();
            title = dialog.Text;
            // (A click on the button, as the user does: the dialogs do not take a result that was only assigned.)
            IButtonControl button = Buttons(dialog).FirstOrDefault(b => b.DialogResult == answer)
                ?? (answer == DialogResult.OK ? dialog.AcceptButton : dialog.CancelButton);
            button.PerformClick();
        };
        timer.Start();
        call();

        return title;
    }

    private static IEnumerable<Button> Buttons(Control parent)
    {
        foreach (Control child in parent.Controls)
        {
            if (child is Button button)
                yield return button;

            foreach (Button inner in Buttons(child))
                yield return inner;
        }
    }

    private readonly DialogService _service = new DialogService();

    [Fact]
    public void TheMessages_HaveATitleOfTheirOwn_WhereNoneIsGiven()
    {
        Assert.Equal(UIStrings.Get("Dialogs.Info"), Answer(DialogResult.OK, () => _service.Info("x", null, null)));
        Assert.Equal(UIStrings.Get("Dialogs.Warning"), Answer(DialogResult.OK, () => _service.Warning("x", null, null)));
        Assert.Equal(UIStrings.Get("Dialogs.Error"), Answer(DialogResult.OK, () => _service.Error("x", null, null, "details")));
        Assert.Equal("Mine", Answer(DialogResult.OK, () => _service.Info("x", "Mine", null)));
    }

    [Theory]
    [InlineData(DialogResult.Yes, true)]
    [InlineData(DialogResult.No, false)]
    public void Confirm_IsTrueOnlyForYes(DialogResult answer, bool expected)
    {
        bool confirmed = !expected;

        Assert.Equal(UIStrings.Get("Dialogs.Confirm"), Answer(answer, () => confirmed = _service.Confirm("x?", null, null)));
        Assert.Equal(expected, confirmed);
    }

    [Theory]
    [InlineData(DialogResult.Yes)]
    [InlineData(DialogResult.No)]
    [InlineData(DialogResult.Cancel)]
    public void AskYesNoCancel_GivesTheAnswer(DialogResult answer)
    {
        DialogResult result = DialogResult.None;

        Answer(answer, () => result = _service.AskYesNoCancel("x?", null, null));

        Assert.Equal(answer, result);
    }

    [Fact]
    public void Input_GivesTheText_AndNullWhenCancelled()
    {
        string? typed = null;
        Answer(DialogResult.OK, () => typed = _service.Input("p", "t", "abc", null));
        Assert.Equal("abc", typed);

        Answer(DialogResult.Cancel, () => typed = _service.Input("p", "t", null, null));
        Assert.Null(typed);
    }

    [Fact]
    public void Notify_WithoutAWindowThatCanCarryAToast_IsAMessage()
    {
        using var hidden = new Form();

        Assert.Equal(UIStrings.Get("Dialogs.Info"), Answer(DialogResult.OK, () => _service.Notify("x", hidden)));
    }

    [Fact]
    public void Notify_OverAShownWindow_OpensNoDialog()
    {
        using var window = new Form { StartPosition = FormStartPosition.Manual, Location = new Point(-4000, -4000) };
        window.Show();
        Application.DoEvents();

        _service.Notify("x", window);

        Assert.Same(window, DialogService.FindVisibleWindow(window));
    }
}
