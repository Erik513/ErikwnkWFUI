using System;
using System.Drawing;
using ErikwnkWFUI.Styles;
using ErikwnkWFUI.Tests.Infrastructure;

namespace ErikwnkWFUI.Tests.Controls.Symbols;

/// <summary>A symbol as a picture.</summary>
[Collection(AccentColorTestCollection.Name)]
public class SymbolImageTests
{
    private static (int Seen, Color Strongest) Look(Bitmap picture)
    {
        int seen = 0;
        Color strongest = Color.Transparent;

        for (int y = 0; y < picture.Height; y++)
        for (int x = 0; x < picture.Width; x++)
        {
            Color color = picture.GetPixel(x, y);

            if (color.A > 0)
                seen++;

            if (color.A > strongest.A)
                strongest = color;
        }

        return (seen, strongest);
    }

    [Theory]
    [InlineData("Warning")]
    [InlineData("Add")]
    [InlineData("Document")]
    [InlineData("MicrophoneHandheld")]
    public void ASymbol_IsDrawnInItsColor_OnTransparent(string name)
    {
        string symbol = (string)typeof(UIStyles.Symbols).GetField(name)!.GetRawConstantValue()!;

        using Bitmap picture = UIStyles.Symbols.ToImage(symbol, 24, Color.Orange);
        (int seen, Color strongest) = Look(picture);

        Assert.Equal(new Size(24, 24), picture.Size);
        Assert.InRange(seen, 20, 24 * 24 - 20);
        Assert.Equal(0, picture.GetPixel(0, 0).A);
        Assert.InRange(strongest.R - Color.Orange.R, -3, 3);
        Assert.InRange(strongest.G - Color.Orange.G, -3, 3);
    }

    [Fact]
    public void WithoutAColor_ItHasTheTextColorOfTheTheme()
    {
        using Bitmap picture = UIStyles.Symbols.ToImage(UIStyles.Symbols.Warning);
        Color strongest = Look(picture).Strongest;

        Assert.Equal(16, picture.Width);
        Assert.InRange(strongest.R - UIStyles.Colors.TextPrimary.R, -3, 3);
    }

    [Fact]
    public void NoSymbol_OrNoSize_IsRefused()
    {
        Assert.Throws<ArgumentException>(() => UIStyles.Symbols.ToImage(""));
        Assert.Throws<ArgumentOutOfRangeException>(() => UIStyles.Symbols.ToImage(UIStyles.Symbols.Add, 0));
    }
}
