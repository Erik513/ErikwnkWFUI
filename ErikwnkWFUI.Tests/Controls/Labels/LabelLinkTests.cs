using System.Drawing;
using System.Windows.Forms;
using ErikwnkWFUI.Controls;
using ErikwnkWFUI.Helpers;
using ErikwnkWFUI.Styles;
using ErikwnkWFUI.Tests.Infrastructure;

namespace ErikwnkWFUI.Tests.Controls.Labels;

/// <summary>The link label, and the tooltip of a text that ends in an ellipsis.</summary>
[Collection(AccentColorTestCollection.Name)]
public class LabelLinkTests : IDisposable
{
    private const string LongText = "A text that is much longer than the label it is shown in, so it is cut off";

    private readonly Form _form;

    public LabelLinkTests()
    {
        _form = new Form
        {
            FormBorderStyle = FormBorderStyle.None,
            StartPosition = FormStartPosition.Manual,
            Location = new Point(-3000, 0),
            ShowInTaskbar = false,
            ClientSize = new Size(300, 100)
        };
        _form.Show();
    }

    public void Dispose()
    {
        _form.Dispose();
    }

    private ScrollingLabel Add(ScrollingLabel label)
    {
        label.Location = new Point(5, 5);
        _form.Controls.Add(label);
        label.Refresh();

        return label;
    }

    private static bool IsInputKey(Control control, Keys key)
    {
        return (bool)typeof(ScrollingLabel).GetMethod("IsInputKey", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic)!.Invoke(control, new object[] { key })!;
    }

    private static string ToolTipText(ScrollingLabel label)
    {
        return label.GetPrivateField<FullTextToolTip>("_fullTextToolTip")!.Text;
    }

    [Fact]
    public void ALink_FollowsWithTheLeftButtonAndWithEnterAndSpace()
    {
        int followed = 0;
        ScrollingLabel link = Add(UIStyles.Labels.CreateLink("Web page", () => followed++));

        link.InvokePrivate("OnMouseClick", new MouseEventArgs(MouseButtons.Left, 1, 2, 2, 0));
        link.InvokePrivate("OnMouseClick", new MouseEventArgs(MouseButtons.Right, 1, 2, 2, 0));
        link.InvokePrivate("OnKeyDown", new KeyEventArgs(Keys.Enter));
        link.InvokePrivate("OnKeyDown", new KeyEventArgs(Keys.Space));
        link.InvokePrivate("OnKeyDown", new KeyEventArgs(Keys.A));

        Assert.Equal(3, followed);
        Assert.True(link.TabStop);
        Assert.True(link.AutoSize);
        Assert.Equal(Cursors.Hand, link.Cursor);
        Assert.Equal(AccessibleRole.Link, link.AccessibleRole);
        Assert.True(IsInputKey(link, Keys.Enter));
    }

    [Fact]
    public void AnOrdinaryLabel_IsNoLink()
    {
        ScrollingLabel label = Add(UIStyles.Labels.CreateStandard("Text"));

        Assert.False(label.TabStop);
        Assert.False(IsInputKey(label, Keys.Enter));
    }

    [Fact]
    public void ALink_NeedsAnAddressOrAnAction()
    {
        Assert.Throws<ArgumentException>(() => UIStyles.Labels.CreateLink("x", ""));
        Assert.Throws<ArgumentNullException>(() => UIStyles.Labels.CreateLink("x", (Action)null!));
        UIStyles.Labels.CreateLink("x", "https://example.com").Dispose();
    }

    [Fact]
    public void ACutText_HasTheTooltipOfTheLibrary()
    {
        ScrollingLabel label = UIStyles.Labels.CreateStandard(LongText);
        label.Size = new Size(120, 24);
        Add(label);

        Assert.Equal(LongText, ToolTipText(label));

        label.Width = 290;
        label.Text = "Short";
        Assert.Equal("", ToolTipText(label));

        label.Text = LongText;
        label.ShowFullTextToolTip = false;
        Assert.Equal("", ToolTipText(label));
    }

    [Fact]
    public void ACutText_NeverAsksWindowsForItsTooltip()
    {
        ScrollingLabel label = UIStyles.Labels.CreateStandard(LongText);
        label.Size = new Size(120, 24);
        Add(label);

        // The standard label remembers in this field that it has to show its own one.
        System.Reflection.FieldInfo field = typeof(Label).GetField("_showToolTip", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic)
            ?? typeof(Label).GetField("showToolTip", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic)!;

        using Bitmap picture = new Bitmap(120, 24);
        label.DrawToBitmap(picture, new Rectangle(0, 0, 120, 24));

        Assert.False((bool)field.GetValue(label)!);
    }
}
