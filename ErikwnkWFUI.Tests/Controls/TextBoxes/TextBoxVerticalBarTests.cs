using System.Drawing;
using System.Windows.Forms;
using ErikwnkWFUI.Controls;
using ErikwnkWFUI.Styles;
using ErikwnkWFUI.Tests.Infrastructure;

namespace ErikwnkWFUI.Tests.Controls.TextBoxes;

/// <summary>The vertical scroll bar of a box of several lines is shown only while the text needs more lines than the box has.</summary>
[Collection(AccentColorTestCollection.Name)]
public class TextBoxVerticalBarTests : IDisposable
{
    private readonly TextBoxHost _host = new TextBoxHost();

    public void Dispose()
    {
        _host.Dispose();
    }

    private static string Lines(int count) => string.Join(Environment.NewLine, Enumerable.Range(1, count).Select(i => "Line " + i));

    private static bool BarShown(Control box) => ((TextField)box).VerticalScrollBarShown;

    [Fact]
    public void AnEmptyBox_AndOneWithAShortText_HaveNoBar_ALongTextBringsIt_AndShorteningItTakesItAway()
    {
        LockableTextBox box = _host.Show(UIStyles.TextBoxes.CreateLockableMultiline("", "Description", lines: 3));
        Assert.False(BarShown(box), "an empty box has no bar");

        box.Text = "one" + Environment.NewLine + "two";
        Assert.False(BarShown(box), "two lines in a box of three");

        box.Text = Lines(20);
        Assert.True(BarShown(box), "twenty lines need the bar");

        box.Text = "short";
        Assert.False(BarShown(box), "the bar goes with the lines");
    }

    [Fact]
    public void AMakingTheBoxHigher_TakesTheBarAway_WhenTheTextFitsThen()
    {
        LockableTextBox box = _host.Show(UIStyles.TextBoxes.CreateLockableMultiline(Lines(6), "", lines: 3));
        Assert.True(BarShown(box));

        box.Height = 12 * box.Font.Height;

        Assert.False(BarShown(box));
    }

    [Fact]
    public void ALongLineThatWraps_NeedsTheBarToo_AndTheButtonStaysLeftOfIt()
    {
        LockableTextBox box = _host.Show(UIStyles.TextBoxes.CreateLockableMultiline(string.Join(" ", Enumerable.Repeat("words", 80)), "", lines: 3));
        Assert.True(BarShown(box), "the lines wrap, and there are more than three");

        System.Reflection.PropertyInfo inner = box.GetType().GetProperty("InnerBounds", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)!;
        Rectangle button = (Rectangle)inner.GetValue(box)!;

        Assert.True(button.Right <= box.ClientSize.Width, "the button is inside the client area, left of the bar");
    }

    [Fact]
    public void ABoxWithoutAVerticalBar_NeverGetsOne()
    {
        TextBox box = UIStyles.TextBoxes.CreateStandard(Lines(30), "");
        box.Multiline = true;
        box.ScrollBars = ScrollBars.None;
        box.Height = 60;
        _host.Show(box);

        Assert.False(BarShown(box));
    }
}
