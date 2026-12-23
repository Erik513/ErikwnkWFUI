using System.Drawing;
using System.Windows.Forms;
using ErikwnkWFUI.Controls;
using ErikwnkWFUI.Helpers;
using ErikwnkWFUI.Styles;
using ErikwnkWFUI.Tests.Infrastructure;

namespace ErikwnkWFUI.Tests.Controls.Labels;

[Collection(AccentColorTestCollection.Name)]
public class StatusLabelTests : IDisposable
{
    private enum Link { Off, Online }

    private readonly Form _form;

    public StatusLabelTests()
    {
        _form = new Form
        {
            FormBorderStyle = FormBorderStyle.None,
            StartPosition = FormStartPosition.Manual,
            Location = new Point(-3000, 0),
            ShowInTaskbar = false,
            ClientSize = new Size(300, 100)
        };
        _form.Show();
    }

    public void Dispose()
    {
        _form.Dispose();
    }

    private StatusLabel Create(string text = "Ready")
    {
        StatusLabel status = UIStyles.Labels.CreateStatus(text);
        status.Size = new Size(200, 24);
        _form.Controls.Add(status);
        status.Add(Link.Off, "Not connected");
        status.Add(Link.Online, "Connected", Color.Lime);
        status.Refresh();

        return status;
    }

    [Fact]
    public void AState_ShowsItsTextAndColor_AndNoStateTheTextItWasMadeWith()
    {
        StatusLabel status = Create();
        Color gray = status.GetDotColor();
        int changes = 0;
        status.StateChanged += (sender, e) => changes++;

        status.State = Link.Online;
        Assert.Equal("Connected", status.Text);
        Assert.NotEqual(gray, status.GetDotColor());

        status.State = Link.Off;
        Assert.Equal("Not connected", status.Text);
        Assert.Equal(gray, status.GetDotColor());

        status.State = null;
        Assert.Equal("Ready", status.Text);
        Assert.Equal(3, changes);
    }

    [Fact]
    public void Set_ShowsATextOfItsOwn_UntilTheStateIsSetAgain()
    {
        StatusLabel status = Create();

        status.Set(Link.Online, "Connected to COM3");
        Assert.Equal(Link.Online, status.State);
        Assert.Equal("Connected to COM3", status.Text);

        status.State = Link.Online;
        Assert.Equal("Connected", status.Text);

        status.Add(Link.Online, "Verbunden", Color.Lime);
        Assert.Equal("Verbunden", status.Text);
    }

    [Fact]
    public void AnUnknownState_IsAnError_AndTextStatesWork()
    {
        StatusLabel status = Create();

        Assert.Throws<ArgumentException>(() => status.State = "online");
        Assert.Null(status.State);

        status.Add("online", "Online", UIStyles.Colors.Sets.Green);
        status.State = "online";
        Assert.Equal("Online", status.Text);
    }

    [Fact]
    public void TheState_CanBeSetFromAnotherThread()
    {
        StatusLabel status = Create();
        Thread thread = new Thread(() => status.State = Link.Online);
        thread.Start();
        thread.Join();

        Application.DoEvents();

        Assert.Equal("Connected", status.Text);
    }

    [Fact]
    public void ALongText_HasATooltip_AndAutoSizeFitsTheText()
    {
        StatusLabel status = Create();
        FullTextToolTip tip = status.GetPrivateField<FullTextToolTip>("_fullTextToolTip")!;
        Assert.Equal("", tip.Text);

        status.Set(Link.Off, "A state with a text that is far too long for the room the label has");
        Assert.Equal(status.Text, tip.Text);

        status.AutoSize = true;
        Assert.Equal("", tip.Text);
        Assert.Equal(status.GetPreferredSize(Size.Empty).Width, status.Width);

        status.State = Link.Off;
        Assert.Equal(status.GetPreferredSize(Size.Empty).Width, status.Width);
        Assert.Equal("Not connected", status.AccessibilityObject.Name);
    }
}
