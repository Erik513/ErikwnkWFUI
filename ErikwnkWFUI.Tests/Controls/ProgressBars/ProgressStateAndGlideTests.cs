using System.Drawing;
using System.Windows.Forms;
using ErikwnkWFUI.Controls;
using ErikwnkWFUI.Helpers;
using ErikwnkWFUI.Styles;
using ErikwnkWFUI.Tests.Infrastructure;
using Bar = ErikwnkWFUI.Controls.ProgressBar;

namespace ErikwnkWFUI.Tests.Controls.ProgressBars;

/// <summary>The fill that glides to a new value, and the states "error" and "paused".</summary>
[Collection(AccentColorTestCollection.Name)]
public class ProgressStateAndGlideTests : IDisposable
{
    private readonly Func<bool> _animations = AnimationSettings.Enabled;
    private readonly Form _form;

    public ProgressStateAndGlideTests()
    {
        AnimationSettings.Enabled = () => true;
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
        AnimationSettings.Enabled = _animations;
    }

    private T Added<T>(T control, int width, int height) where T : Control
    {
        control.Size = new Size(width, height);
        _form.Controls.Add(control);

        return control;
    }

    private static Color PixelAt(Control control, int x, int y)
    {
        using var picture = new Bitmap(control.Width, control.Height);
        control.DrawToBitmap(picture, new Rectangle(Point.Empty, control.Size));

        return picture.GetPixel(x, y);
    }

    private static ValueGlide GlideOf(Control control) => control.GetPrivateField<ValueGlide>("_glide");

    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(2)]
    public void TheFill_GlidesToAGreaterValue_AndJumpsBack(int kind)
    {
        Control control = kind == 0 ? Added(new Bar(), 200, 20)
            : kind == 1 ? Added(new SlimProgressBar(), 200, 4)
            : Added<Control>(new Spinner { IsIndeterminate = false }, 40, 40);
        void Set(int value)
        {
            if (control is Bar bar) bar.Value = value;
            else if (control is SlimProgressBar slim) slim.Value = value;
            else ((Spinner)control).Value = value;
        }
        if (control is Bar thick) thick.Animated = true;
        else if (control is SlimProgressBar thin) thin.Animated = true;
        else ((Spinner)control).Animated = true;

        PixelAt(control, 0, 0);
        Set(100);
        PixelAt(control, 0, 0);
        ValueGlide glide = GlideOf(control);
        Assert.True(glide.IsGliding);

        glide.Advance(ValueGlide.Milliseconds / 2);
        double half = glide.Show(1, true);
        Assert.InRange(half, 0.5, 0.99);

        glide.Advance(ValueGlide.Milliseconds);
        Assert.False(glide.IsGliding);
        Assert.Equal(1, glide.Show(1, true));

        Set(20);
        PixelAt(control, 0, 0);
        Assert.False(glide.IsGliding);
        Assert.Equal(0.2, glide.Show(0.2, true), 3);
    }

    [Fact]
    public void WithoutAnimations_TheValueIsShownAtOnce()
    {
        Bar bar = Added(new Bar { Animated = true }, 200, 20);
        PixelAt(bar, 0, 0);
        AnimationSettings.Enabled = () => false;

        bar.Value = 100;

        Assert.Equal(Color.FromArgb(bar.ForeColor.ToArgb()), PixelAt(bar, 190, 10));
        Assert.False(GlideOf(bar).IsGliding);
    }

    [Fact]
    public void AState_ColorsTheFill_AndNormalGivesTheOwnColorBack()
    {
        Bar bar = Added(new Bar { Value = 100 }, 200, 20);
        SlimProgressBar slim = Added(new SlimProgressBar { Value = 100 }, 200, 4);
        bar.ForeColor = slim.ForeColor = Color.Fuchsia;

        foreach (ProgressFillState state in new[] { ProgressFillState.Error, ProgressFillState.Paused })
        {
            bar.State = slim.State = state;
            Assert.Equal(ProgressStateColors.Of(state, bar.BackColor).ToArgb(), PixelAt(bar, 100, 10).ToArgb());
            Assert.Equal(ProgressStateColors.Of(state, slim.BackColor).ToArgb(), PixelAt(slim, 100, 2).ToArgb());
        }

        bar.State = slim.State = ProgressFillState.Normal;

        Assert.Equal(Color.Fuchsia.ToArgb(), PixelAt(bar, 100, 10).ToArgb());
        Assert.Equal(Color.Fuchsia.ToArgb(), PixelAt(slim, 100, 2).ToArgb());
    }

    [Fact]
    public void AState_ColorsTheRingToo()
    {
        Spinner ring = Added(new Spinner { IsIndeterminate = false, Value = 100, Thickness = 8 }, 40, 40);
        ring.State = ProgressFillState.Error;

        Assert.Equal(ProgressStateColors.Of(ProgressFillState.Error, ring.GetTrackColor()).ToArgb(), PixelAt(ring, 20, 5).ToArgb());
    }
}
