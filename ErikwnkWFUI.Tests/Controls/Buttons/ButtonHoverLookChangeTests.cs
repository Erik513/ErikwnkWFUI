using System.Windows.Forms;
using ErikwnkWFUI.Controls;
using ErikwnkWFUI.Tests.Infrastructure;

namespace ErikwnkWFUI.Tests.Controls.Buttons;

/// <summary>A look that changes under the mouse to one without a text color of its own for that state does not throw.</summary>
public class ButtonHoverLookChangeTests
{
    [Fact]
    public void ClickingAToggleUnderTheMouse_ToTheNeutralLookAndBack_DoesNotThrow()
    {
        using ToggleSymbolButton button = UIStyles.Buttons.CreateToggleSymbolPrimary(UIStyles.Symbols.Microphone, isChecked: true);
        MouseEventArgs left = new MouseEventArgs(MouseButtons.Left, 1, 5, 5, 0);

        button.InvokePrivate("OnMouseEnter", EventArgs.Empty);

        for (int i = 0; i < 4; i++)
        {
            button.InvokePrivate("OnMouseDown", left);
            button.InvokePrivate("OnClick", EventArgs.Empty);
            button.InvokePrivate("OnMouseUp", left);
        }

        Assert.True(button.Checked);
    }

    [Fact]
    public void TakingTheColorsAway_WhileHovered_DoesNotThrow()
    {
        using Button button = UIStyles.Buttons.CreateSymbol(UIStyles.Symbols.Heart, "", null, UIStyles.Colors.Sets.Orange);
        MouseEventArgs left = new MouseEventArgs(MouseButtons.Left, 1, 5, 5, 0);

        button.InvokePrivate("OnMouseEnter", EventArgs.Empty);
        UIStyles.Buttons.SetColors(button, null);
        button.InvokePrivate("OnMouseDown", left);
        button.InvokePrivate("OnMouseUp", left);

        Assert.Equal(UIStyles.Symbols.Heart, button.Text);
    }
}
