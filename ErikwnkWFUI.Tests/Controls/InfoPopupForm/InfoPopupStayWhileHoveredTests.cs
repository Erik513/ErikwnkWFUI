using System.Drawing;
using System.Windows.Forms;
using ErikwnkWFUI.Forms;
using ErikwnkWFUI.Helpers;
using ErikwnkWFUI.Tests.Infrastructure;

namespace ErikwnkWFUI.Tests.Controls.InfoPopupFormTests;

/// <summary>
/// <c>StayWhileHovered</c>: an attached popup stays past its duration while the mouse is on the control, and goes as before on leaving, a click, a key,
/// a hidden or removed control and a deactivated window. The end of the duration is the tick of the hide timer, raised directly.
/// </summary>
[Collection(AccentColorTestCollection.Name)]
public class InfoPopupStayWhileHoveredTests : IDisposable
{
    private readonly List<Form> _forms = new List<Form>();
    private readonly Func<Form, bool> _originalActiveCheck = PopupSupport.OwnerIsActive;

    public InfoPopupStayWhileHoveredTests()
    {
        PopupSupport.OwnerIsActive = _ => true;
    }

    public void Dispose()
    {
        PopupSupport.OwnerIsActive = _originalActiveCheck;

        foreach (Form form in _forms)
            form.Dispose();
    }

    private (Form Host, Button Button, InfoPopupForm Popup) Shown(bool stay)
    {
        Form host = new Form { StartPosition = FormStartPosition.Manual, Location = new Point(-4000, -4000), ShowInTaskbar = false, ClientSize = new Size(400, 300) };
        Button button = new Button { Location = new Point(20, 60), Size = new Size(80, 30) };
        host.Controls.Add(button);
        host.Show();
        _forms.Add(host);

        InfoPopupForm popup = ErikwnkWFUI.UIStyles.InfoPopups.CreateStandard(delay: PopupDelay.Instant, stayWhileHovered: stay);
        _forms.Add(popup);
        popup.AttachTo(button, "A long explanation");
        button.InvokePrivate("OnMouseMove", new MouseEventArgs(MouseButtons.None, 0, 5, 5, 0));
        Assert.True(popup.Visible);

        return (host, button, popup);
    }

    // The duration is over: the tick of the timer that hides the popup.
    private static void DurationEnds(InfoPopupForm popup)
    {
        System.Windows.Forms.Timer timer = popup.GetPrivateField<System.Windows.Forms.Timer>("_hideTimer")!;
        typeof(System.Windows.Forms.Timer).GetMethod("OnTick", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)!
            .Invoke(timer, new object[] { EventArgs.Empty });
    }

    [Fact]
    public void TheDefault_IsOff_AndThePopupGoesWhenTheDurationEnds()
    {
        (Form _, Button _, InfoPopupForm popup) = Shown(false);

        Assert.False(popup.StayWhileHovered);
        DurationEnds(popup);

        Assert.False(popup.Visible);
    }

    [Fact]
    public void WithTheSwitch_ThePopupStaysPastTheDuration_AndGoesWhenTheMouseLeaves()
    {
        (Form _, Button button, InfoPopupForm popup) = Shown(true);

        DurationEnds(popup);
        DurationEnds(popup);
        Assert.True(popup.Visible);

        button.InvokePrivate("OnMouseLeave", EventArgs.Empty);

        Assert.False(popup.Visible);
    }

    [Fact]
    public void AClickOrAKey_TakesItAway()
    {
        (Form _, Button button, InfoPopupForm popup) = Shown(true);
        button.InvokePrivate("OnMouseDown", new MouseEventArgs(MouseButtons.Left, 1, 5, 5, 0));
        Assert.False(popup.Visible);

        (Form _, Button other, InfoPopupForm second) = Shown(true);
        other.InvokePrivate("OnKeyDown", new KeyEventArgs(Keys.Escape));
        Assert.False(second.Visible);
    }

    [Fact]
    public void AHiddenOrRemovedControl_TakesItAway()
    {
        (Form _, Button button, InfoPopupForm popup) = Shown(true);
        button.Visible = false;
        Assert.False(popup.Visible);

        (Form host, Button other, InfoPopupForm second) = Shown(true);
        host.Controls.Remove(other);
        Assert.False(second.Visible);
        other.Dispose();
    }

    [Fact]
    public void ADeactivatedWindow_TakesItAway()
    {
        (Form host, Button _, InfoPopupForm popup) = Shown(true);

        host.InvokePrivate("OnDeactivate", EventArgs.Empty);

        Assert.False(popup.Visible);
    }

    [Fact]
    public void APopupShownWithoutAttachTo_GoesWhenItsDurationEnds()
    {
        (Form _, Button button, InfoPopupForm popup) = Shown(true);
        popup.Detach(button);

        popup.SetContent("By hand");
        popup.ShowNextTo(button);
        DurationEnds(popup);

        Assert.False(popup.Visible);
    }
}
