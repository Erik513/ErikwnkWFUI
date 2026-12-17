using System.Drawing;
using System.Windows.Forms;
using ErikwnkWFUI.Factories;
using ErikwnkWFUI.Styles;
using ErikwnkWFUI.Tests.Infrastructure;

namespace ErikwnkWFUI.Tests.Controls.Buttons;

/// <summary>With a bright accent the white symbol stays visible while a button is pressed, and the presets in the accent color follow the accent.</summary>
[Collection(AccentColorTestCollection.Name)]
public class ButtonBrightAccentTests
{
    private static readonly Color Mint = Color.FromArgb(55, 224, 139);

    private static void WithAccent(Color accent, Action check)
    {
        try
        {
            UIColors.SetAccent(accent);
            check();
        }
        finally
        {
            UIColors.SetAccent(UIAccentColors.Blue);
        }
    }

    [Fact]
    public void ThePressedFill_CarriesTheWhiteText()
    {
        WithAccent(Mint, () =>
        {
            Color standard = UIButtonFactory.GetStandardPressedFill();
            Assert.True(ColorContrastHelper.GetContrastRatio(Color.White, standard) >= 2.3, "standard: " + standard);
            Assert.True(standard.G > standard.R && standard.G > standard.B, "still the accent's color: " + standard);

            UIColorSet help = UIStyles.Buttons.Presets.Help.Colors!;
            Assert.True(ColorContrastHelper.GetContrastRatio(help.HoverText, help.Hover) >= 2.9, "hover: " + help.Hover);
            Assert.True(ColorContrastHelper.GetContrastRatio(help.PressedText, help.Pressed) >= 2.9, "pressed: " + help.Pressed);
            Assert.NotEqual(help.Basic, help.Pressed);
        });
    }

    [Fact]
    public void APresetInTheAccentColor_FollowsTheAccent()
    {
        using Button help = UIStyles.Buttons.CreateSymbol(UIStyles.Buttons.Presets.Help);
        using Button changed = UIStyles.Buttons.CreateSymbol(UIStyles.Buttons.Presets.Add);
        UIStyles.Buttons.SetPreset(changed, UIStyles.Buttons.Presets.Info);
        _ = help.Handle;
        _ = changed.Handle;

        WithAccent(Mint, () =>
        {
            Color accent = UIStyles.Buttons.Presets.Help.Colors!.Basic;
            Assert.True(accent.G > accent.R && accent.G > accent.B, "the accent's color: " + accent);
            Assert.Equal(accent, help.BackColor);
            Assert.Equal(accent, changed.BackColor);
        });
    }
}
