using System.Drawing;
using System.Reflection;
using System.Windows.Forms;
using ErikwnkWFUI.Controls;
using ErikwnkWFUI.Styles;
using ErikwnkWFUI.Tests.Infrastructure;
using Panel = System.Windows.Forms.Panel;

namespace ErikwnkWFUI.Tests.Controls.TextBoxes;

/// <summary>The x that empties a box, the search box, marking all with a click and the color of a box without a frame.</summary>
[Collection(AccentColorTestCollection.Name)]
public class TextFieldConvenienceTests : IDisposable
{
    private readonly Form _form;

    public TextFieldConvenienceTests()
    {
        _form = new Form
        {
            FormBorderStyle = FormBorderStyle.None,
            StartPosition = FormStartPosition.Manual,
            Location = new Point(-3000, 0),
            ShowInTaskbar = false,
            ClientSize = new Size(400, 200)
        };
        _form.Show();
    }

    public void Dispose()
    {
        _form.Dispose();
    }

    private T Add<T>(T box) where T : Control
    {
        box.Bounds = new Rectangle(10, 10, 200, 28);
        _form.Controls.Add(box);

        return box;
    }

    private static void Click(TextField box, Rectangle bounds)
    {
        IntPtr at = (IntPtr)((bounds.Top + bounds.Height / 2 << 16) | (bounds.Left + bounds.Width / 2));
        MethodInfo window = typeof(TextField).GetMethod("WndProc", BindingFlags.Instance | BindingFlags.NonPublic)!;

        foreach (int message in new[] { 0x0201, 0x0202 })
            window.Invoke(box, new object[] { Message.Create(box.Handle, message, IntPtr.Zero, at) });
    }

    private static T Get<T>(object target, string name) =>
        (T)typeof(TextField).GetProperty(name, BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(target)!;

    [Fact]
    public void TheClearButton_IsThereOnlyForAText_ThatMayBeChanged_AndEmptiesTheBox()
    {
        TextField box = Add((TextField)UIStyles.TextBoxes.CreateStandard());
        box.ShowClearButton = true;

        Assert.False(Get<bool>(box, "IsClearButtonVisible"));
        box.Text = "hello";
        Assert.True(Get<bool>(box, "IsClearButtonVisible"));
        Rectangle x = Get<Rectangle>(box, "ClearBounds");
        Assert.True(x.Width > 0 && x.Right == box.ClientSize.Width);

        box.ReadOnly = true;
        Assert.False(Get<bool>(box, "IsClearButtonVisible"));
        Click(box, x);
        Assert.Equal("hello", box.Text);

        box.ReadOnly = false;
        Click(box, x);
        Assert.Equal("", box.Text);
    }

    [Fact]
    public void BesideTheSymbolOfAPasswordBox_TheClearButtonStandsLeftOfIt()
    {
        TextField box = Add((TextField)UIStyles.TextBoxes.CreatePassword("secret"));
        box.ShowClearButton = true;

        Rectangle x = Get<Rectangle>(box, "ClearBounds");
        Rectangle eye = Get<Rectangle>(box, "InnerBounds");

        Assert.Equal(eye.Left, x.Right);
    }

    private static void Key(Control box, Keys key)
    {
        MethodInfo down = box.GetType().GetMethod("OnKeyDown", BindingFlags.Instance | BindingFlags.NonPublic)!;
        down.Invoke(box, new object[] { new KeyEventArgs(key) });
    }

    private static void Pause(int milliseconds)
    {
        var watch = System.Diagnostics.Stopwatch.StartNew();

        while (watch.ElapsedMilliseconds < milliseconds)
        {
            Application.DoEvents();
            Thread.Sleep(5);
        }
    }

    [Fact]
    public void TheSearchBox_AsksOnce_AfterThePause()
    {
        SearchTextBox box = Add(UIStyles.TextBoxes.CreateSearch("Find"));
        box.SearchDelay = 60;
        var asked = new List<string>();
        box.SearchRequested += (s, e) => asked.Add(box.Text);

        box.Text = "a";
        box.Text = "ab";
        Assert.Empty(asked);
        Pause(300);

        Assert.Equal(new[] { "ab" }, asked);
    }

    [Fact]
    public void Enter_SearchesAtOnce_AndEscapeEmptiesAndSaysSo()
    {
        SearchTextBox box = Add(UIStyles.TextBoxes.CreateSearch());
        box.SearchDelay = 60000;
        var asked = new List<string>();
        box.SearchRequested += (s, e) => asked.Add(box.Text);

        box.Text = "abc";
        Key(box, Keys.Enter);
        Key(box, Keys.Escape);

        Assert.Equal(new[] { "abc", "" }, asked);
        Assert.Equal("", box.Text);
    }

    [Fact]
    public void WithSelectAllOnClick_AClickMarksEverything()
    {
        TextField box = Add((TextField)UIStyles.TextBoxes.CreateStandard("a link"));
        MethodInfo up = typeof(TextField).GetMethod("OnMouseUp", BindingFlags.Instance | BindingFlags.NonPublic)!;
        var click = new object[] { new MouseEventArgs(MouseButtons.Left, 1, 5, 5, 0) };
        box.Select(2, 0);

        up.Invoke(box, click);
        Assert.Equal(0, box.SelectionLength);

        box.SelectAllOnClick = true;
        up.Invoke(box, click);
        Assert.Equal("a link", box.SelectedText);

        box.Select(0, 1);
        up.Invoke(box, click);
        Assert.Equal("a", box.SelectedText);
    }

    [Fact]
    public void ABoxWithoutAFrame_CarriesTheColorSetInItsText()
    {
        TextBox plain = UIStyles.TextBoxes.CreateBorderless("x");
        TextBox colored = UIStyles.TextBoxes.CreateBorderless("x", colors: UIStyles.Colors.Sets.Yellow);
        Add(plain);
        Add(colored);

        Assert.Equal(UIStyles.Colors.TextPrimary, plain.ForeColor);
        Assert.NotEqual(plain.ForeColor, colored.ForeColor);
    }
}
