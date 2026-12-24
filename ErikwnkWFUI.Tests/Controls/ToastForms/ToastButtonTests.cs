using System.Windows.Forms;
using ErikwnkWFUI.Forms;
using ErikwnkWFUI.Styles;
using ErikwnkWFUI.Tests.Infrastructure;
using Panel = System.Windows.Forms.Panel;

namespace ErikwnkWFUI.Tests.Controls.ToastForms;

[Collection(AccentColorTestCollection.Name)]
public class ToastButtonTests : ToastTestBase
{
    private static int Interval() => Current()!.GetPrivateField<System.Windows.Forms.Timer>("_closeTimer")!.Interval;

    private static void Click(Control control) => control.InvokePrivate("OnClick", EventArgs.Empty);

    [Fact]
    public void TheButton_ShowsItsText_AndTheTextKeepsClearOfIt()
    {
        ToastForm.ShowToast("The entry was deleted.", Host(), button: new ToastButton("Undo", () => { }));

        Label button = Part("_buttonLabel");
        Label message = Part("_messageLabel");
        int textEnd = Current()!.GetPrivateField<Panel>("_contentPanel")!.Width - Current()!.GetPrivateField<Panel>("_contentPanel")!.Padding.Right - message.Padding.Right;

        Assert.Equal("Undo", button.Text);
        Assert.True(textEnd <= button.Left, $"text ends at {textEnd}, the button starts at {button.Left}");
        Assert.False(message.Bounds.IntersectsWith(button.Bounds), "the message label lies on the button and paints over it");
        Assert.True(button.Right <= Current()!.Width);
    }

    [Fact]
    public void AClickOnTheButton_ClosesTheToast_ThenRunsTheAction()
    {
        ToastForm? toast = null;
        bool? closedAtTheAction = null;
        Form host = Host();
        ToastForm.ShowToast("The entry was deleted.", host, button: new ToastButton("Undo", () => closedAtTheAction = toast!.IsDisposed));
        toast = Current();

        Click(Part("_buttonLabel"));

        Assert.True(closedAtTheAction);
    }

    [Fact]
    public void TheAction_MayShowAnotherToast()
    {
        Form host = Host();
        ToastForm.ShowToast("Deleted.", host, button: new ToastButton("Undo", () => ToastForm.ShowToast("Restored.", host)));

        Click(Part("_buttonLabel"));

        Assert.Equal("Restored.", Part("_messageLabel").Text);
    }

    [Fact]
    public void AClickBesideTheButton_OnlyCloses()
    {
        int runs = 0;
        ToastForm.ShowToast("Deleted.", Host(), button: new ToastButton("Undo", () => runs++));
        ToastForm toast = Current()!;

        Click(Part("_messageLabel"));

        Assert.True(toast.IsDisposed);
        Assert.Equal(0, runs);
    }

    [Theory]
    [InlineData(PopupDuration.Short, 6000)]
    [InlineData(PopupDuration.Medium, 6000)]
    [InlineData(PopupDuration.Long, 6000)]
    public void AToastWithAButton_StaysAtLeastSixSeconds(PopupDuration duration, int milliseconds)
    {
        ToastForm.ShowToast("Deleted.", Host(), duration: duration, button: new ToastButton("Undo", () => { }));

        Assert.Equal(milliseconds, Interval());
    }

    [Fact]
    public void TheToaster_PassesTheButtonOn_AndPrimaryToo()
    {
        var button = new ToastButton("Open", () => { });
        UIStyles.Toasts.CreateStandard().Show("Saved.", Host(), button);
        Assert.Equal("Open", Part("_buttonLabel").Text);

        UIStyles.Toasts.ShowPrimary("Saved.", Host(), button: new ToastButton("Show", () => { }));
        Assert.Equal("Show", Part("_buttonLabel").Text);
    }

    [Fact]
    public void AButtonWithoutTextOrAction_IsRefused()
    {
        Assert.Throws<ArgumentException>(() => new ToastButton(" ", () => { }));
        Assert.Throws<ArgumentNullException>(() => new ToastButton("Undo", null!));
    }
}
