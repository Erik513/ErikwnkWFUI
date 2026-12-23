using System.Drawing;
using System.Windows.Forms;
using ErikwnkWFUI.Forms;
using ErikwnkWFUI.Helpers;
using ErikwnkWFUI.Styles;
using ErikwnkWFUI.Tests.Infrastructure;

namespace ErikwnkWFUI.Tests.Controls.ToastForms;

[Collection(AccentColorTestCollection.Name)]
public class LoadingToastTests : ToastTestBase
{
    private static Form Window(LoadingToast toast) => toast.GetPrivateField<Form>("_form")!;

    private static LoadingToast Show(Form host, string? text = null, string? title = null)
    {
        return UIStyles.Toasts.ShowLoading(host, text, title, delay: PopupDelay.Instant);
    }

    [Fact]
    public void ThreeLooks_TheRingAlone_ALine_AndAsLargeAsAToast()
    {
        Form host = Host();

        using LoadingToast ring = Show(host);
        Size alone = Window(ring).Size;
        ring.Text = "Loading the files";
        Size line = Window(ring).Size;
        ring.Title = "Please wait";
        Size full = Window(ring).Size;

        Assert.Equal(alone.Width, alone.Height);
        Assert.True(line.Width > alone.Width && line.Height < alone.Height, $"{alone} {line}");
        Assert.True(full.Height > line.Height && full.Width > line.Width, $"{line} {full}");
    }

    [Fact]
    public void TheRingAlone_CanBeOfAnotherSize_ALineNot()
    {
        Form host = Host();

        using LoadingToast small = UIStyles.Toasts.ShowLoading(host, delay: PopupDelay.Instant, size: 32);
        int edge = Window(small).Width;
        using LoadingToast large = UIStyles.Toasts.ShowLoading(host, delay: PopupDelay.Instant, size: 96);

        Assert.Equal(96.0 / 32.0, Window(large).Width / (double)edge, 1);
        Assert.Equal(Window(large).Width, Window(large).Height);

        using LoadingToast line = UIStyles.Toasts.ShowLoading(host, "Loading", delay: PopupDelay.Instant, size: 96);
        Assert.True(Window(line).Height < Window(large).Height);
        Assert.Throws<ArgumentOutOfRangeException>(() => UIStyles.Toasts.ShowLoading(host, size: 10));
    }

    [Fact]
    public void ItStaysUntilItIsClosed_AtTheBottomRight()
    {
        Form host = Host();
        LoadingToast toast = Show(host, "Loading");

        Assert.True(toast.IsShown);
        Rectangle client = host.RectangleToScreen(host.ClientRectangle);
        Assert.InRange(client.Right - Window(toast).Right, 0, 40);
        Assert.InRange(client.Bottom - Window(toast).Bottom, 0, 40);

        toast.Dispose();

        Assert.True(toast.IsClosed);
        Assert.False(toast.IsShown);
        toast.Done("too late");
        Assert.Null(Current());
    }

    [Fact]
    public void Done_ShowsTheMessageAsAToast_WithACheckMark()
    {
        LoadingToast toast = Show(Host(), "Loading");

        toast.Done("Loaded");

        Assert.False(toast.IsShown);
        Assert.Equal("Loaded", Part("_messageLabel").Text);
        Assert.Equal(UIStyles.Symbols.Check, Part("_iconLabel").Text);
    }

    [Fact]
    public void Failed_ShowsTheErrorSymbol()
    {
        Show(Host(), "Loading").Failed("No connection");

        Assert.Equal(UIStyles.Symbols.Error, Part("_iconLabel").Text);
    }

    [Fact]
    public void AnotherToast_LeavesItThere()
    {
        Form host = Host();
        using LoadingToast toast = Show(host, "Loading");

        ToastForm.ShowToast("Saved", host);

        Assert.True(toast.IsShown);
    }

    [Fact]
    public void OfSeveral_TheNewestIsSeen()
    {
        Form host = Host();
        using LoadingToast first = Show(host, "First");
        LoadingToast second = Show(host, "Second");

        Assert.False(first.IsShown);
        Assert.True(second.IsShown);

        second.Close();

        Assert.True(first.IsShown);
    }

    [Fact]
    public void WorkThatIsOverBeforeTheDelay_ShowsNothing()
    {
        LoadingToast toast = UIStyles.Toasts.ShowLoading(Host(), "Loading");

        Assert.False(toast.IsShown);
        toast.Close();
        toast.InvokePrivate("BecomeDue");

        Assert.False(toast.IsShown);
    }

    [Fact]
    public void AWindowThatIsNotInFront_GetsItWhenItIsActivated()
    {
        Form host = Host();
        PopupSupport.OwnerIsActive = _ => false;
        using LoadingToast toast = Show(host, "Loading");
        Assert.False(toast.IsShown);

        PopupSupport.OwnerIsActive = _ => true;
        typeof(Form).GetMethod("OnActivated", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic)!
            .Invoke(host, new object[] { EventArgs.Empty });

        Assert.True(toast.IsShown);
    }

    [Fact]
    public void TheWindowClosing_ClosesIt()
    {
        Form host = Host();
        LoadingToast toast = Show(host, "Loading");

        host.Close();

        Assert.True(toast.IsClosed);
    }

    [Fact]
    public void ItCanBeClosedFromAnotherThread()
    {
        LoadingToast toast = Show(Host(), "Loading");

        var other = new Thread(toast.Close);
        other.Start();
        other.Join();

        for (int i = 0; i < 50 && !toast.IsClosed; i++)
        {
            Application.DoEvents();
            Thread.Sleep(10);
        }

        Assert.True(toast.IsClosed);
    }
}
