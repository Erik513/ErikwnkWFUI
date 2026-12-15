using System.Drawing;
using System.Windows.Forms;
using ErikwnkWFUI.Styles;
using ErikwnkWFUI.Tests.Infrastructure;
using TextBox = System.Windows.Forms.TextBox;
using Panel = System.Windows.Forms.Panel;

namespace ErikwnkWFUI.Tests.Controls.TextBoxes;

/// <summary>The text box without a fill of its own: it has the color of the surface it stands on, and follows that.</summary>
[Collection(AccentColorTestCollection.Name)]
public class TextBoxTransparentTests : IDisposable
{
    private readonly TextBoxHost _host = new TextBoxHost();

    public void Dispose()
    {
        _host.Dispose();

        UIColors.ApplyTheme(UIThemes.Dark);
    }

    [Fact]
    public void ABoxOnAColoredParent_HasTheColorOfTheParent_AndFollowsIt()
    {
        using Panel outer = new Panel { BackColor = Color.FromArgb(10, 60, 90) };
        using Panel inner = new Panel { BackColor = Color.Transparent };
        TextBox box = UIStyles.TextBoxes.CreateTransparent("text", "hint");

        Assert.Equal(BorderStyle.None, box.BorderStyle);

        inner.Controls.Add(box);
        outer.Controls.Add(inner);

        // The inner panel is transparent: the first opaque parent counts.
        Assert.Equal(outer.BackColor, box.BackColor);

        outer.BackColor = Color.FromArgb(120, 20, 20);
        Assert.Equal(Color.FromArgb(120, 20, 20), box.BackColor);

        inner.BackColor = Color.FromArgb(30, 30, 140);
        Assert.Equal(Color.FromArgb(30, 30, 140), box.BackColor);

        // Taken out of the parents: it has the color of the theme now, and the old parents are let go.
        inner.Controls.Remove(box);
        Assert.Equal(UIColors.BackgroundMedium, box.BackColor);
        inner.BackColor = Color.White;
        Assert.Equal(UIColors.BackgroundMedium, box.BackColor);
        box.Dispose();
    }

    [Fact]
    public void AColorSetByHand_Stays()
    {
        using Panel parent = new Panel { BackColor = Color.FromArgb(10, 60, 90) };
        TextBox box = UIStyles.TextBoxes.CreateTransparent();
        parent.Controls.Add(box);

        box.BackColor = Color.Red;
        parent.BackColor = Color.FromArgb(120, 20, 20);

        Assert.Equal(Color.Red, box.BackColor);
        box.Dispose();
    }

    [Fact]
    public void AReadOnlyOrDisabledBox_IsDimmedFromThePageColor()
    {
        using Panel parent = new Panel { BackColor = Color.FromArgb(60, 60, 60) };
        TextBox box = UIStyles.TextBoxes.CreateTransparent("text");
        parent.Controls.Add(box);

        box.ReadOnly = true;
        Color readOnly = box.BackColor;
        Assert.NotEqual(parent.BackColor, readOnly);

        box.ReadOnly = false;
        Assert.Equal(parent.BackColor, box.BackColor);

        box.Enabled = false;
        Assert.NotEqual(parent.BackColor, box.BackColor);
        box.Dispose();
    }

    [Fact]
    public void ABoxWithoutAParent_HasABackgroundOfTheTheme_AndFollowsTheThemeOnAThemedParent()
    {
        TextBox alone = UIStyles.TextBoxes.CreateTransparent();
        Assert.Equal(UIColors.BackgroundMedium, alone.BackColor);
        alone.Dispose();

        using Panel card = UIStyles.Panels.CreateMedium();
        TextBox box = _host.Show(UIStyles.TextBoxes.CreateTransparent("x"));
        card.Controls.Add(box);
        Assert.Equal(card.BackColor, box.BackColor);

        UIColors.ApplyTheme(UIThemes.Light);
        Assert.Equal(card.BackColor, box.BackColor);
    }
}
