using System.Drawing;
using System.Windows.Forms;
using ErikwnkWFUI.Styles;

namespace ErikwnkWFUI.Tests.Controls.ContextMenuStrip;

/// <summary>Entries of a menu in one line: text, symbol and action.</summary>
public class ContextMenuSymbolTests
{
    [Fact]
    public void Add_MakesAnEntryThatRunsTheAction()
    {
        using var menu = ErikwnkWFUI.UIStyles.ContextMenuStrips.CreateStandard();
        int runs = 0;

        ToolStripMenuItem item = menu.Add("Delete", UIStyles.Symbols.Delete, () => runs++);
        item.PerformClick();

        Assert.Equal(1, runs);
        Assert.Same(item, menu.Items[0]);
        Assert.Equal("Delete", item.Text);
        Assert.NotNull(item.Image);
    }

    [Fact]
    public void WithoutASymbol_ThereIsNoPicture()
    {
        using var menu = ErikwnkWFUI.UIStyles.ContextMenuStrips.CreateStandard();

        Assert.Null(menu.Add("Plain", () => { }).Image);
        Assert.Null(menu.Add("Submenu", null, null).Image);
    }

    [Theory]
    [InlineData("Delete")]
    [InlineData("Save")]
    [InlineData("Add")]
    [InlineData("MicrophoneHandheld")]
    public void ThePicture_IsInTheColorOfTheText_AndFits(string name)
    {
        string symbol = (string)typeof(UIStyles.Symbols).GetField(name).GetValue(null);
        using var menu = ErikwnkWFUI.UIStyles.ContextMenuStrips.CreateStandard();

        var picture = (Bitmap)menu.Add(name, symbol, null).Image;

        int solid = 0;

        for (int x = 0; x < picture.Width; x++)
        for (int y = 0; y < picture.Height; y++)
        {
            Color pixel = picture.GetPixel(x, y);

            if (pixel.A < 200)
                continue;

            solid++;
            Assert.InRange(Math.Abs(pixel.R - UIColors.TextPrimary.R), 0, 3);
        }

        Assert.True(solid > 5);
    }
}
