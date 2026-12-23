using System.Drawing;
using System.Windows.Forms;
using ErikwnkWFUI.Styles;
using S = ErikwnkWFUI.UIStyles.Symbols;

namespace ErikwnkWFUI.Tests.Controls.Buttons;

public class SymbolsButtonTests
{
    [Fact]
    public void WithoutASize_TheButtonIsAsWideAsTheSymbolsNeed()
    {
        var two = UIStyles.Buttons.CreateSymbols(new[] { S.Copy, S.Delete }, "Both");
        var four = UIStyles.Buttons.CreateSymbols(new[] { S.Copy, S.Delete, S.Play, S.Add });

        Assert.True(two.Width > two.Height);
        Assert.True(four.Width > two.Width);
        Assert.Equal(S.Copy + S.Delete, two.Text);
        Assert.Equal("Both", two.AccessibleName);
    }

    [Fact]
    public void AGivenSizeStays_AndEverySymbolIsDrawn()
    {
        var button = UIStyles.Buttons.CreateSymbols(new[] { S.Play, S.Delete }, size: new Size(100, 30), colors: UIStyles.Colors.Sets.Red);
        Assert.Equal(100, button.Width);

        using var picture = new Bitmap(button.Width, button.Height);
        button.DrawToBitmap(picture, new Rectangle(Point.Empty, button.Size));
        Color fill = picture.GetPixel(3, 3);

        bool Inked(int from, int to) => Enumerable.Range(from, to - from).Any(x => Enumerable.Range(3, 24).Any(y => picture.GetPixel(x, y) != fill));

        Assert.True(Inked(20, 50));
        Assert.True(Inked(50, 80));
        Assert.False(Inked(3, 20));
    }

    [Fact]
    public void OneSymbolSetLater_TakesTheirPlace()
    {
        var button = UIStyles.Buttons.CreateSymbols(new[] { S.Copy, S.Delete });

        UIStyles.Buttons.SetPreset(button, UIStyles.Buttons.Presets.Add);

        Assert.Equal(UIStyles.Buttons.Presets.Add.Symbol, button.Text);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    public void NoSymbols_OrAnEmptyOne_AreRefused(int count)
    {
        Assert.Throws<ArgumentException>(() => UIStyles.Buttons.CreateSymbols(new string[count].Select(_ => "").ToArray()));
    }
}
