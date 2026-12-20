using System.Drawing;
using System.Windows.Forms;
using ErikwnkWFUI.Controls;
using ErikwnkWFUI.Styles;
using ErikwnkWFUI.Tests.Infrastructure;

namespace ErikwnkWFUI.Tests.Controls.Buttons;

/// <summary>Symbol buttons with <c>flat: true</c>: no outline, no fill of its own, the color of what they lie on.</summary>
[Collection(AccentColorTestCollection.Name)]
public class FlatSymbolButtonTests
{
    private static Form Place(Control button, Color surface)
    {
        Form form = OffscreenForm.Create(new Size(200, 100), surface);
        button.Location = new Point(10, 10);
        form.Controls.Add(button);
        form.Show();
        Application.DoEvents();

        return form;
    }

    [Fact]
    public void AFlatButton_HasNoOutline_AndTheColorOfItsParent()
    {
        using Button button = UIStyles.Buttons.CreateSymbol(UIStyles.Symbols.Copy, "Copy", flat: true);
        using Form form = Place(button, Color.FromArgb(40, 60, 90));

        Assert.Equal(0, button.FlatAppearance.BorderSize);
        Assert.Equal(Color.FromArgb(40, 60, 90), button.BackColor);

        form.BackColor = Color.FromArgb(120, 30, 30);
        Application.DoEvents();

        Assert.Equal(Color.FromArgb(120, 30, 30), button.BackColor);
    }

    [Fact]
    public void AFlatButton_FollowsAnotherParent()
    {
        using Button button = UIStyles.Buttons.CreateSymbol(UIStyles.Symbols.Copy, "Copy", flat: true);
        using Form first = Place(button, Color.FromArgb(30, 30, 30));
        using Form second = OffscreenForm.Create(new Size(100, 100), Color.FromArgb(200, 200, 160));

        second.Controls.Add(button);

        Assert.Equal(Color.FromArgb(200, 200, 160), button.BackColor);
    }

    [Fact]
    public void TheSymbol_IsMuted_BrighterUnderTheMouse_AndPalerWhileDisabled()
    {
        using Button button = UIStyles.Buttons.CreateSymbol(UIStyles.Symbols.Copy, "Copy", flat: true);
        using Form form = Place(button, Color.FromArgb(30, 30, 30));
        Color rest = button.ForeColor;

        button.InvokePrivate("OnMouseEnter", EventArgs.Empty);
        Color hover = button.ForeColor;
        button.InvokePrivate("OnMouseLeave", EventArgs.Empty);

        Assert.True(hover.GetBrightness() > rest.GetBrightness(), rest + " -> " + hover);
        Assert.Equal(rest, button.ForeColor);

        button.Enabled = false;

        Assert.True(button.ForeColor.GetBrightness() < rest.GetBrightness(), button.ForeColor + " vs " + rest);
        Assert.NotEqual(button.FlatAppearance.MouseOverBackColor, button.BackColor);
    }

    [Fact]
    public void AFlatButton_KeepsItsLook_WhenColorsAreSetOrTheToggleIsClicked()
    {
        using Button colored = UIStyles.Buttons.CreateSymbol(UIStyles.Symbols.Delete, "Delete", flat: true);
        using ToggleSymbolButton toggle = UIStyles.Buttons.CreateToggleSymbolStandard(UIStyles.Symbols.Volume, UIStyles.Symbols.Mute, flat: true);
        using Form form = Place(colored, Color.FromArgb(30, 30, 30));
        Color before = colored.ForeColor;

        UIStyles.Buttons.SetColors(colored, UIStyles.Colors.Sets.Red);

        Assert.Equal(0, colored.FlatAppearance.BorderSize);
        Assert.NotEqual(before, colored.ForeColor);

        form.Controls.Add(toggle);
        toggle.Checked = true;
        Color on = toggle.ForeColor;
        toggle.Checked = false;

        Assert.Equal(0, toggle.FlatAppearance.BorderSize);
        Assert.Equal(form.BackColor, toggle.BackColor);
        Assert.NotEqual(on, toggle.ForeColor);
    }

    [Fact]
    public void AToggle_WithColorsOff_HasThemWhileNotChecked_AndKeepsThemAfterAClick()
    {
        UIColorSet gray = UIStyles.Colors.CreateSet(Color.FromArgb(200, 200, 200));
        using ToggleSymbolButton plain = UIStyles.Buttons.CreateToggleSymbolStandard(UIStyles.Symbols.Volume, UIStyles.Symbols.Mute, flat: true);
        using ToggleSymbolButton light = UIStyles.Buttons.CreateToggleSymbolStandard(UIStyles.Symbols.Volume, UIStyles.Symbols.Mute, flat: true, colorsOff: gray);
        using Form form = Place(plain, Color.FromArgb(30, 30, 30));
        light.Location = new Point(60, 10);
        form.Controls.Add(light);

        Assert.True(light.ForeColor.GetBrightness() > plain.ForeColor.GetBrightness(), light.ForeColor + " vs " + plain.ForeColor);

        light.Checked = true;
        light.Checked = false;

        Assert.True(light.ForeColor.GetBrightness() > plain.ForeColor.GetBrightness());
    }

    [Fact]
    public void ADefaultSymbolButton_IsAsItWas()
    {
        using Button button = UIStyles.Buttons.CreateSymbol(UIStyles.Symbols.Copy, "Copy");

        Assert.Equal(1, button.FlatAppearance.BorderSize);
    }
}
