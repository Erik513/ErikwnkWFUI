using System.Drawing;
using System.Windows.Forms;
using ErikwnkWFUI.Factories;
using ErikwnkWFUI.Styles;
using ErikwnkWFUI.Tests.Infrastructure;

namespace ErikwnkWFUI.Tests.Controls.Buttons;

/// <summary>A pressed standard button has the accent as its fill, except a black, white or gray accent: that gives a shade of the resting fill, not a black or white block.</summary>
[Collection(AccentColorTestCollection.Name)]
public class ButtonNeutralAccentPressedTests
{
    private static void WithThemeAndAccent(bool light, Color accent, Action check)
    {
        try
        {
            UIColors.ApplyTheme(light ? UIThemes.Light : UIThemes.Dark);
            UIColors.SetAccent(accent);
            check();
        }
        finally
        {
            UIColors.ApplyTheme(UIThemes.Dark);
            UIColors.SetAccent(UIAccentColors.Blue);
        }
    }

    [Theory]
    [InlineData(false, 0, 0, 0)]
    [InlineData(false, 255, 255, 255)]
    [InlineData(true, 0, 0, 0)]
    [InlineData(true, 255, 255, 255)]
    [InlineData(true, 128, 128, 128)]
    public void ANeutralAccent_GivesAShadeOfTheRestingFill_NotABlackOrWhiteBlock(bool light, int r, int g, int b)
    {
        WithThemeAndAccent(light, Color.FromArgb(r, g, b), () =>
        {
            Color fill = UIButtonFactory.GetStandardPressedFill();
            Color rest = UIColors.BackgroundMedium;

            Assert.NotEqual(UIColors.Primary.ToArgb(), fill.ToArgb());
            Assert.True(light ? fill.GetBrightness() < rest.GetBrightness() : fill.GetBrightness() > rest.GetBrightness(),
                "darker on the light theme, lighter on the dark one: " + fill + " on " + rest);
            Assert.True(Math.Abs(fill.GetBrightness() - rest.GetBrightness()) < 0.3, "only a shade: " + fill + " on " + rest);
        });
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void AnAccentWithAColor_StaysTheFill(bool light)
    {
        WithThemeAndAccent(light, UIAccentColors.Blue, () =>
        {
            Assert.Equal(UIColors.Primary.ToArgb(), UIButtonFactory.GetStandardPressedFill().ToArgb());
        });
    }

    [Fact]
    public void TheButton_UsesIt_AndItsTextReadsOnIt()
    {
        WithThemeAndAccent(true, Color.Black, () =>
        {
            using Button button = UIStyles.Buttons.CreateStandard("Text");

            Assert.Equal(UIButtonFactory.GetStandardPressedFill().ToArgb(), button.FlatAppearance.MouseDownBackColor.ToArgb());
        });
    }
}
