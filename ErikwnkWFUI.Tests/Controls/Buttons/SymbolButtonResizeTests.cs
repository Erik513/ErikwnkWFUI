using System.Drawing;
using System.Windows.Forms;
using ErikwnkWFUI.Tests.Infrastructure;

namespace ErikwnkWFUI.Tests.Controls.Buttons;

/// <summary>The symbol of a symbol button grows and shrinks with a button that is resized after it was made.</summary>
public class SymbolButtonResizeTests
{
    [Fact]
    public void AButtonMadeBigger_AndSmallerAgain_HasTheSymbolOfAButtonMadeThatSize()
    {
        using Button button = UIStyles.Buttons.CreateSymbol(UIStyles.Buttons.Presets.Add, "", new Size(34, 34));
        using Button big = UIStyles.Buttons.CreateSymbol(UIStyles.Buttons.Presets.Add, "", new Size(50, 50));
        float small = button.Font.Size;

        button.Size = new Size(50, 50);
        float expected = 50 * 96f / button.DeviceDpi;
        Assert.Equal(big.Font.Size * expected / 50, button.Font.Size, 2);

        button.Size = new Size(34, 34);
        Assert.True(button.Font.Size <= small + 0.01f);
    }

    [Fact]
    public void AButtonThatIsOnlyWider_KeepsTheSymbol()
    {
        using Button button = UIStyles.Buttons.CreateSymbol(UIStyles.Buttons.Presets.Add, "", new Size(32, 32));
        float before = button.Font.Size;

        button.Width = 200;

        Assert.Equal(before * 96f / button.DeviceDpi, button.Font.Size, 2);
    }
}
