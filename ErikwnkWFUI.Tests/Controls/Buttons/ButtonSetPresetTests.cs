using System.Drawing;
using System.Windows.Forms;
using ErikwnkWFUI.Styles;
using ErikwnkWFUI.Tests.Infrastructure;

namespace ErikwnkWFUI.Tests.Controls.Buttons;

/// <summary>A symbol button can take the symbol, the colors and the tooltip of another preset while it lives (sign in / sign out, a state color).</summary>
[Collection(AccentColorTestCollection.Name)]
public class ButtonSetPresetTests : IDisposable
{
    public void Dispose()
    {
        UIColors.ApplyTheme(UIThemes.Dark);
        UIColors.SetAccent(UIAccentColors.Blue);
    }

    [Fact]
    public void SetPreset_GivesTheButtonTheSymbolAndTheColorsOfTheOtherOne_AsIfItWereMadeWithIt()
    {
        using Button button = UIStyles.Buttons.CreateSymbol(UIStyles.Buttons.Presets.Edit, "Edit");
        using Button reference = UIStyles.Buttons.CreateSymbol(UIStyles.Buttons.Presets.Check, "Save");

        UIStyles.Buttons.SetPreset(button, UIStyles.Buttons.Presets.Check, "Save");

        Assert.Equal(reference.Text, button.Text);
        Assert.Equal(reference.BackColor.ToArgb(), button.BackColor.ToArgb());
        Assert.Equal(reference.ForeColor.ToArgb(), button.ForeColor.ToArgb());
        Assert.Equal(reference.FlatAppearance.MouseOverBackColor.ToArgb(), button.FlatAppearance.MouseOverBackColor.ToArgb());
        Assert.Equal(reference.FlatAppearance.MouseDownBackColor.ToArgb(), button.FlatAppearance.MouseDownBackColor.ToArgb());
        Assert.Equal(reference.Font.Name, button.Font.Name);
        Assert.Equal(reference.Font.Size, button.Font.Size);
    }

    [Fact]
    public void SetPreset_GoesBackAndForth_AndAnEmptyTooltipLeavesTheTooltipAlone()
    {
        using Button button = UIStyles.Buttons.CreateSymbol(UIStyles.Buttons.Presets.Edit, "Edit");
        Color edit = button.BackColor;
        string symbol = button.Text;

        UIStyles.Buttons.SetPreset(button, UIStyles.Buttons.Presets.Check);
        Assert.NotEqual(edit.ToArgb(), button.BackColor.ToArgb());

        UIStyles.Buttons.SetPreset(button, UIStyles.Buttons.Presets.Edit, "Edit");
        Assert.Equal(edit.ToArgb(), button.BackColor.ToArgb());
        Assert.Equal(symbol, button.Text);
    }

    [Fact]
    public void SetColors_ChangesOnlyTheColors_AndNoneIsTheNeutralLook()
    {
        using Button button = UIStyles.Buttons.CreateSymbol(UIStyles.Buttons.Presets.Info);
        using Button warning = UIStyles.Buttons.CreateSymbol(UIStyles.Buttons.Presets.Info.WithColors(UIStyles.Colors.Sets.Orange));
        using Button neutral = UIStyles.Buttons.CreateSymbol(UIStyles.Symbols.Info);
        string symbol = button.Text;

        UIStyles.Buttons.SetColors(button, UIStyles.Colors.Sets.Orange);
        Assert.Equal(symbol, button.Text);
        Assert.Equal(warning.BackColor.ToArgb(), button.BackColor.ToArgb());
        Assert.Equal(warning.FlatAppearance.MouseOverBackColor.ToArgb(), button.FlatAppearance.MouseOverBackColor.ToArgb());

        UIStyles.Buttons.SetColors(button, null);
        Assert.Equal(neutral.BackColor.ToArgb(), button.BackColor.ToArgb());
    }

    [Fact]
    public void TheColorsOfASetThatWasGiven_FollowTheAccentAndTheTheme_AsBefore()
    {
        using Button button = UIStyles.Buttons.CreateSymbol(UIStyles.Symbols.Info);
        UIStyles.Buttons.SetColors(button, UIStyles.Colors.Sets.Green);
        Color green = button.BackColor;
        Form form = new Form { ShowInTaskbar = false, StartPosition = FormStartPosition.Manual, Location = new Point(-20000, -20000) };
        form.Controls.Add(button);
        form.Show();

        try
        {
            UIColors.ApplyTheme(UIThemes.Light);
            Application.DoEvents();

            // (The set is a fixed one: its colors stay; a neutral button would change.)
            Assert.Equal(green.ToArgb(), button.BackColor.ToArgb());
        }
        finally
        {
            form.Close();
        }
    }

    [Fact]
    public void AButtonThatIsNotASymbolButton_IsRefused()
    {
        using Button standard = UIStyles.Buttons.CreateStandard("OK");

        Assert.Throws<ArgumentException>(() => UIStyles.Buttons.SetPreset(standard, UIStyles.Buttons.Presets.Check));
        Assert.Throws<ArgumentException>(() => UIStyles.Buttons.SetColors(standard, UIStyles.Colors.Sets.Green));
    }
}
