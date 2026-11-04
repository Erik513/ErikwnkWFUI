using System.Drawing;
using System.Windows.Forms;
using ErikwnkWFUI.Controls;
using ErikwnkWFUI.Styles;
using ErikwnkWFUI.Tests.Infrastructure;
using TextBox = System.Windows.Forms.TextBox;

namespace ErikwnkWFUI.Tests.Controls.TextBoxes;

/// <summary>The message for a wrong entry: a red frame, the message as the tooltip (before the cut text) and as the description, gone when the text changes.</summary>
[Collection(AccentColorTestCollection.Name)]
public class TextBoxErrorTests : IDisposable
{
    private readonly TextBoxHost _host = new TextBoxHost();

    public void Dispose()
    {
        _host.Dispose();
        UIColors.ApplyTheme(UIThemes.Dark);
    }

    private static Color FrameColor(TextField box)
    {
        return (Color)box.GetType().GetMethod("GetErrorFrameColor", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)!.Invoke(box, null)!;
    }

    [Fact]
    public void AnErrorText_IsTheTooltip_TheDescription_AndGoesWhenTheTextChanges()
    {
        TextField box = (TextField)_host.Show(UIStyles.TextBoxes.CreateStandard("abc"));

        Assert.Null(box.ErrorText);

        box.ErrorText = "Not a URL.";
        Assert.Equal("Not a URL.", box.ErrorText);
        Assert.Equal("Not a URL.", box.AccessibleDescription);
        Assert.Equal("Not a URL.", box.ToolTipTextNow);
        Assert.True(ColorContrastTestSupport_Contrast(FrameColor(box), box.BackColor) >= 3.0);

        box.Text = "abcd";
        Assert.Null(box.ErrorText);
        Assert.Null(box.AccessibleDescription);
        Assert.Equal(string.Empty, box.ToolTipTextNow);
    }

    [Fact]
    public void AMessageSetByTheHandlerOfTextChanged_Stays_AndClearErrorOnTypingFalseKeepsOne()
    {
        TextField box = (TextField)_host.Show(UIStyles.TextBoxes.CreateStandard());
        box.TextChanged += (_, _) => box.ErrorText = box.Text.StartsWith("http") ? null : "Needs http.";

        box.Text = "x";
        Assert.Equal("Needs http.", box.ErrorText);
        box.Text = "http://a";
        Assert.Null(box.ErrorText);

        TextField kept = (TextField)_host.Show(UIStyles.TextBoxes.CreateStandard());
        kept.ClearErrorOnTyping = false;
        kept.ErrorText = "Wrong.";
        kept.Text = "y";
        Assert.Equal("Wrong.", kept.ErrorText);
    }

    private static double ColorContrastTestSupport_Contrast(Color a, Color b)
    {
        return ColorContrastHelper.GetContrastRatio(a, b);
    }
}
