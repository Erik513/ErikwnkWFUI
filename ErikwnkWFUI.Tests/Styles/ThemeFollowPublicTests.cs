using System.Drawing;
using System.Windows.Forms;
using ErikwnkWFUI.Styles;
using ErikwnkWFUI.Tests.Infrastructure;
using Panel = System.Windows.Forms.Panel;

namespace ErikwnkWFUI.Tests.Styles;

/// <summary>The public way for an application to color something per theme: <c>UIStyles.Colors.IsLight</c>, <c>Follow</c>, <c>FollowBackColor</c> and <c>FollowForeColor</c>.</summary>
[Collection(AccentColorTestCollection.Name)]
public class ThemeFollowPublicTests : IDisposable
{
    private readonly List<Control> _controls = new List<Control>();

    public void Dispose()
    {
        foreach (Control control in _controls)
            control.Dispose();

        UIColors.ApplyTheme(UIThemes.Dark);
        UIColors.SetAccent(UIAccentColors.Blue);
    }

    private Panel Make()
    {
        Panel panel = new Panel();
        _controls.Add(panel);
        _ = panel.Handle;

        return panel;
    }

    [Fact]
    public void IsLight_SaysWhichThemeIsApplied()
    {
        UIColors.ApplyTheme(UIThemes.Dark);
        Assert.False(UIStyles.Colors.IsLight);

        UIColors.ApplyTheme(UIThemes.Light);
        Assert.True(UIStyles.Colors.IsLight);
    }

    [Fact]
    public void Follow_AppliesAtOnce_AgainOnEveryChange_AndStopsWhenTheControlIsGone()
    {
        Panel panel = Make();
        List<bool> seen = new List<bool>();

        UIStyles.Colors.Follow(panel, () => seen.Add(UIStyles.Colors.IsLight));
        Assert.Equal(new[] { false }, seen);

        UIColors.ApplyTheme(UIThemes.Light);
        Application.DoEvents();
        Assert.Equal(new[] { false, true }, seen);

        UIColors.SetAccent(Color.OrangeRed);
        Application.DoEvents();
        Assert.Equal(3, seen.Count);

        panel.Dispose();
        UIColors.ApplyTheme(UIThemes.Dark);
        Application.DoEvents();
        Assert.Equal(3, seen.Count);
    }

    [Fact]
    public void FollowBackColorAndForeColor_PickByTheme_AndALaterColorByHandStays()
    {
        Panel panel = Make();
        Panel byHand = Make();
        Color darkBack = Color.FromArgb(40, 40, 40), lightBack = Color.FromArgb(200, 220, 245);
        Color darkFore = Color.FromArgb(230, 230, 230), lightFore = Color.FromArgb(10, 50, 100);

        UIStyles.Colors.FollowBackColor(panel, darkBack, lightBack);
        UIStyles.Colors.FollowForeColor(panel, darkFore, lightFore);
        UIStyles.Colors.FollowBackColor(byHand, darkBack, lightBack);
        byHand.BackColor = Color.Red;

        Assert.Equal(darkBack, panel.BackColor);
        Assert.Equal(darkFore, panel.ForeColor);

        UIColors.ApplyTheme(UIThemes.Light);
        Application.DoEvents();

        Assert.Equal(lightBack, panel.BackColor);
        Assert.Equal(lightFore, panel.ForeColor);
        Assert.Equal(Color.Red, byHand.BackColor);

        UIColors.ApplyTheme(UIThemes.Dark);
        Application.DoEvents();
        Assert.Equal(darkBack, panel.BackColor);
    }

    [Fact]
    public void NullArguments_Throw()
    {
        Panel panel = Make();

        Assert.Throws<ArgumentNullException>(() => UIStyles.Colors.Follow(null!, () => { }));
        Assert.Throws<ArgumentNullException>(() => UIStyles.Colors.Follow(panel, null!));
        Assert.Throws<ArgumentNullException>(() => UIStyles.Colors.FollowBackColor(null!, Color.Black, Color.White));
        Assert.Throws<ArgumentNullException>(() => UIStyles.Colors.FollowForeColor(null!, Color.Black, Color.White));
    }
}
