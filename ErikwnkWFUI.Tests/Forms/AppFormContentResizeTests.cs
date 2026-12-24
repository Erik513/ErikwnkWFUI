using ErikwnkWFUI.Forms;
using ErikwnkWFUI.Tests.Infrastructure;

namespace ErikwnkWFUI.Tests.Forms;

/// <summary>
/// <see cref="AppForm.HideContentWhileResizing"/>: the content is hidden only while the size changes in a drag, comes back as it was - what was
/// hidden before stays hidden, the focus returns, nothing is validated - and is laid out for the new size.
/// </summary>
public class AppFormContentResizeTests
{
    private sealed class Sample : IDisposable
    {
        public readonly AppForm Form;
        public readonly Panel Filling = new Panel { Dock = DockStyle.Fill };
        public readonly Panel Hidden = new Panel { Visible = false };
        public readonly TextBox Box = new TextBox { Dock = DockStyle.Bottom };

        public Sample(bool hide = true)
        {
            FormOptions options = FormOptions.CreateStandard("t");
            options.HideContentWhileResizing = hide;
            Form = new AppForm(options) { ShowInTaskbar = false, Opacity = 0, StartPosition = FormStartPosition.Manual, Location = new Point(-3000, 0) };
            Form.ContentPanel.Controls.Add(Filling);
            Form.ContentPanel.Controls.Add(Hidden);
            Form.ContentPanel.Controls.Add(Box);
            Form.Show();
        }

        public void Begin() => Form.InvokePrivate("OnResizeBegin", EventArgs.Empty);

        public void End() => Form.InvokePrivate("OnResizeEnd", EventArgs.Empty);

        public void Dispose() => Form.Dispose();
    }

    [Fact]
    public void ADragThatChangesTheSize_HidesTheContent_AndLettingGoShowsItAsItWas()
    {
        using Sample sample = new Sample();
        int width = sample.Filling.Width;

        sample.Begin();
        Assert.True(sample.Filling.Visible);

        sample.Form.Width += 50;
        sample.Form.Width += 50;

        Assert.False(sample.Filling.Visible);
        Assert.False(sample.Box.Visible);
        Assert.True(sample.Form.TitleBar.Visible);
        Assert.Equal(width, sample.Filling.Width);   // not laid out meanwhile

        sample.End();

        Assert.True(sample.Filling.Visible);
        Assert.True(sample.Box.Visible);
        Assert.False(sample.Hidden.Visible);
        Assert.Equal(width + 100, sample.Filling.Width);
    }

    [Fact]
    public void Moving_ASizeSetInCode_AndAWindowWithoutTheOption_HideNothing()
    {
        using Sample sample = new Sample();
        sample.Begin();
        sample.Form.Left += 40;
        Assert.True(sample.Filling.Visible);
        sample.End();

        sample.Form.Width += 40;
        Assert.True(sample.Filling.Visible);

        using Sample without = new Sample(hide: false);
        without.Begin();
        without.Form.Width += 40;
        Assert.True(without.Filling.Visible);
        without.End();
    }

    [Fact]
    public void TheFocusReturns_AndNothingIsValidated()
    {
        using Sample sample = new Sample();
        int validated = 0;
        sample.Box.Validating += (sender, e) => validated++;
        sample.Form.ActiveControl = sample.Box;
        AutoValidate before = sample.Form.AutoValidate;

        sample.Begin();
        sample.Form.Width += 50;
        sample.End();

        Assert.Same(sample.Box, sample.Form.ActiveControl);
        Assert.Equal(0, validated);
        Assert.Equal(before, sample.Form.AutoValidate);
    }

    [Fact]
    public void AControlThatIsDisposedMeanwhile_IsLeftAlone()
    {
        using Sample sample = new Sample();
        sample.Begin();
        sample.Form.Width += 50;
        sample.Box.Dispose();

        sample.End();

        Assert.True(sample.Filling.Visible);
    }
}
