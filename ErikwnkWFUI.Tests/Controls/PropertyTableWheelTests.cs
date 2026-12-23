using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using ErikwnkWFUI.Controls;

namespace ErikwnkWFUI.Tests.Controls;

// The wheel scrolls the table; an editor takes it only while it has the focus.
public class PropertyTableWheelTests : IDisposable
{
    [DllImport("user32.dll")]
    private static extern bool PostMessage(IntPtr window, int message, IntPtr wParam, IntPtr lParam);

    private readonly Form _form = new Form { ClientSize = new Size(400, 200), StartPosition = FormStartPosition.Manual, Location = new Point(50, 50) };
    private readonly System.Windows.Forms.Panel _scroll = new System.Windows.Forms.Panel { Dock = DockStyle.Fill, AutoScroll = true };
    private readonly System.Windows.Forms.ComboBox _combo = new System.Windows.Forms.ComboBox { DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly System.Windows.Forms.NumericUpDown _number = new System.Windows.Forms.NumericUpDown { Value = 50 };
    private readonly System.Windows.Forms.TextBox _elsewhere = new System.Windows.Forms.TextBox();

    public PropertyTableWheelTests()
    {
        _combo.Items.AddRange(new object[] { "a", "b", "c", "d" });
        _combo.SelectedIndex = 1;
        PropertyTable table = new PropertyTable();
        table.AddRow("Combo", _combo);
        table.AddRow("Number", _number);
        table.AddRow("Focus", _elsewhere);

        for (int i = 0; i < 12; i++)
            table.AddRow("More", new System.Windows.Forms.TextBox());

        _scroll.Controls.Add(table);
        _form.Controls.Add(_scroll);
        _form.Show();
        _elsewhere.Focus();
        _scroll.AutoScrollPosition = Point.Empty;
        Application.DoEvents();
    }

    public void Dispose()
    {
        _form.Dispose();
    }

    private void TurnDown(Control over)
    {
        Point middle = over.PointToScreen(new Point(over.Width / 2, over.Height / 2));
        PostMessage(over.Handle, 0x020A, (IntPtr)(-120 << 16), (IntPtr)((middle.Y << 16) | (middle.X & 0xFFFF)));
        Application.DoEvents();
    }

    [Fact]
    public void OverAnEditorWithoutTheFocus_TheTableScrolls_AndTheValueStays()
    {
        TurnDown(_combo);

        Assert.Equal(1, _combo.SelectedIndex);
        int afterCombo = -_scroll.AutoScrollPosition.Y;
        Assert.True(afterCombo > 0, "The table did not scroll.");

        // (The number box takes the wheel in the window inside it.)
        TurnDown(_number.Controls[1]);

        Assert.Equal(50, _number.Value);
        Assert.True(-_scroll.AutoScrollPosition.Y > afterCombo);
    }

    [Fact]
    public void TheEditorWithTheFocus_TakesTheWheel()
    {
        _combo.Focus();
        Application.DoEvents();
        int before = -_scroll.AutoScrollPosition.Y;

        TurnDown(_combo);

        Assert.Equal(2, _combo.SelectedIndex);
        Assert.Equal(before, -_scroll.AutoScrollPosition.Y);
    }
}
