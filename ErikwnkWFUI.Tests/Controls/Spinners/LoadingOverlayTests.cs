using System.Drawing;
using System.Windows.Forms;
using ErikwnkWFUI.Controls;
using ErikwnkWFUI.Tests.Infrastructure;
using Overlay = ErikwnkWFUI.Controls.LoadingOverlay;
using Panel = System.Windows.Forms.Panel;

namespace ErikwnkWFUI.Tests.Controls.Spinners;

/// <summary>The spinner over a control that is busy.</summary>
[Collection(AccentColorTestCollection.Name)]
public class LoadingOverlayTests : IDisposable
{
    private readonly Form _form;
    private readonly Panel _area;
    private readonly TextBox _box;

    public LoadingOverlayTests()
    {
        _form = new Form
        {
            FormBorderStyle = FormBorderStyle.None,
            StartPosition = FormStartPosition.Manual,
            Location = new Point(-3000, 0),
            ShowInTaskbar = false,
            ClientSize = new Size(400, 300)
        };
        _area = new Panel { Bounds = new Rectangle(20, 30, 200, 120) };
        _box = new TextBox { Bounds = new Rectangle(10, 10, 100, 23) };
        _area.Controls.Add(_box);
        _form.Controls.Add(_area);
        _form.Show();
    }

    public void Dispose()
    {
        _form.Dispose();
    }

    private Control? Cover() => _form.Controls.Cast<Control>().FirstOrDefault(control => control.GetType().Name == "Cover");

    [Fact]
    public void TheControl_IsCoveredAndLocked_AndComesBackWhenDisposed()
    {
        Overlay overlay = UIStyles.Spinners.ShowOverlay(_area, "Loading...");
        Control cover = Cover()!;

        Assert.Equal(_area.Bounds, cover.Bounds);
        Assert.False(_area.Enabled);
        Assert.Equal(0, _form.Controls.GetChildIndex(cover));
        Assert.Equal("Loading...", overlay.Text);
        Spinner ring = cover.Controls.OfType<Spinner>().Single();
        Assert.Equal("Loading...", ring.Text);
        Assert.True(cover.ClientRectangle.Contains(ring.Bounds));

        overlay.Text = "2 of 3";
        Assert.Equal("2 of 3", ring.Text);

        overlay.Dispose();
        overlay.Dispose();

        Assert.Null(Cover());
        Assert.True(_area.Enabled);
    }

    [Fact]
    public void ADisabledControl_StaysDisabled()
    {
        _area.Enabled = false;

        using (UIStyles.Spinners.ShowOverlay(_area))
        {
        }

        Assert.False(_area.Enabled);
    }

    [Fact]
    public void TwoCalls_AreOneOverlay_UntilBothAreDisposed()
    {
        Overlay first = UIStyles.Spinners.ShowOverlay(_area);
        Overlay second = UIStyles.Spinners.ShowOverlay(_area);
        Assert.Single(_form.Controls.Cast<Control>(), control => control.GetType().Name == "Cover");

        first.Dispose();
        Assert.NotNull(Cover());
        second.Dispose();
        Assert.Null(Cover());
    }

    [Fact]
    public void ItFollowsTheControl_AndStaysInFront()
    {
        using Overlay overlay = UIStyles.Spinners.ShowOverlay(_area);

        _area.Bounds = new Rectangle(50, 60, 250, 90);
        Assert.Equal(_area.Bounds, Cover()!.Bounds);

        _form.Controls.Add(new Button());
        Assert.Equal(0, _form.Controls.GetChildIndex(Cover()!));

        _area.Visible = false;
        Assert.False(Cover()!.Visible);
        _area.Visible = true;
        Assert.True(Cover()!.Visible);
    }

    [Fact]
    public void AWindow_IsCoveredBelowItsTitleBar_AndItsControlsAreLocked()
    {
        using (UIStyles.Spinners.ShowOverlay(_form))
        {
            Assert.Equal(_form.ClientRectangle, Cover()!.Bounds);
            Assert.False(_area.Enabled);
            Assert.True(_form.Enabled);
        }

        Assert.True(_area.Enabled);
    }

    [Fact]
    public void ASmallControl_GetsTheRingAlone_AndDisposingItRemovesTheOverlay()
    {
        var button = new Button { Bounds = new Rectangle(0, 200, 80, 26) };
        _form.Controls.Add(button);
        UIStyles.Spinners.ShowOverlay(button, "Saving");
        Spinner ring = Cover()!.Controls.OfType<Spinner>().Single();

        Assert.Equal("", ring.Text);
        Assert.True(ring.Height <= button.Height);

        button.Dispose();

        Assert.Null(Cover());
    }

    [Fact]
    public void TheFocus_GoesBack()
    {
        _form.ActiveControl = _box;
        Overlay overlay = UIStyles.Spinners.ShowOverlay(_area);
        Assert.NotSame(_box, _form.ActiveControl);

        overlay.Dispose();

        Assert.Same(_box, _form.ActiveControl);
    }
}
