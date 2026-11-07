using System.Drawing;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using ErikwnkWFUI.Styles;
using TextBox = System.Windows.Forms.TextBox;

namespace ErikwnkWFUI.Tests.Controls.TextBoxes;

/// <summary>The hint of an empty box is painted by the window above the box, which the system cannot paint over (it flashed while the box was resized).</summary>
public class TextBoxPlaceholderShieldTests
{
    [DllImport("user32.dll")] private static extern IntPtr GetWindowDC(IntPtr handle);
    [DllImport("user32.dll")] private static extern int ReleaseDC(IntPtr handle, IntPtr dc);
    [DllImport("gdi32.dll")] private static extern bool BitBlt(IntPtr destination, int x, int y, int width, int height, IntPtr source, int sourceX, int sourceY, int operation);

    private static Bitmap Grab(Control box)
    {
        Bitmap picture = new Bitmap(box.Width, box.Height);

        using (Graphics g = Graphics.FromImage(picture))
        {
            IntPtr target = g.GetHdc();
            IntPtr source = GetWindowDC(box.Handle);
            BitBlt(target, 0, 0, box.Width, box.Height, source, 0, 0, 0x00CC0020);
            ReleaseDC(box.Handle, source);
            g.ReleaseHdc(target);
        }

        return picture;
    }

    private static Control ShieldOf(TextBox box)
    {
        return box.Controls.Cast<Control>().Single(child => child.GetType().Name == "Shield");
    }

    private static Rectangle PlaceholderArea(TextBox box)
    {
        return (Rectangle)typeof(ErikwnkWFUI.Controls.TextField).GetMethod("GetPlaceholderArea", BindingFlags.NonPublic | BindingFlags.Instance)!.Invoke(box, null)!;
    }

    private static Form Show(TextBox box)
    {
        Form form = new Form { StartPosition = FormStartPosition.Manual, Location = new Point(50, 50), ClientSize = new Size(300, 200), ShowInTaskbar = false };
        // (Not the one control to be given the focus when the window is shown: the hint is for a box without it.)
        box.TabStop = false;
        box.Location = new Point(20, 20);
        box.Size = new Size(200, box.Multiline ? 80 : 24);
        form.Controls.Add(box);
        form.Show();
        Application.DoEvents();

        return form;
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void TheHint_IsInTheRegionOfTheWindowAboveTheBox_WhileTheBoxIsEmptyAndWithoutTheFocus(bool multiline)
    {
        TextBox box = multiline ? UIStyles.TextBoxes.CreateLockableMultiline("", "Description", lines: 3) : UIStyles.TextBoxes.CreateStandard("", "Hint");
        using Form form = Show(box);
        Rectangle area = PlaceholderArea(box);
        Point inside = new Point(area.Left + 3, area.Top + 3);

        Assert.True(ShieldOf(box).Region!.IsVisible(inside), "the hint is painted by the window above the box");

        // With a text the hint is gone, and so is its place in the region (the system paints the text there).
        box.Text = "text";
        Assert.False(ShieldOf(box).Region!.IsVisible(inside));

        box.Text = "";
        Assert.True(ShieldOf(box).Region!.IsVisible(inside));
    }

    [Fact]
    public void TheHint_IsSeenOnTheWindow_WhileTheBoxIsEmpty_AndGoneWhenItGetsTheFocus()
    {
        TextBox box = UIStyles.TextBoxes.CreateStandard("", "Hint of the box");
        using Form form = Show(box);
        Rectangle area = PlaceholderArea(box);

        int InkOf(Bitmap picture)
        {
            int ink = 0;

            for (int y = area.Top; y < Math.Min(picture.Height - 2, area.Bottom); y++)
            {
                for (int x = area.Left; x < Math.Min(picture.Width - 2, area.Left + 90); x++)
                {
                    if (picture.GetPixel(x, y).ToArgb() != box.BackColor.ToArgb())
                        ink++;
                }
            }

            return ink;
        }

        using (Bitmap before = Grab(box))
            Assert.True(InkOf(before) > 30, "the hint is painted");

        box.Focus();
        Application.DoEvents();

        using (Bitmap focused = Grab(box))
            Assert.True(InkOf(focused) < 30, "the hint is gone with the focus");
    }

    [Fact]
    public void ABoxWithoutAFrame_GetsTheWindowForItsHintToo()
    {
        TextBox box = UIStyles.TextBoxes.CreateBorderless("", "Hint");
        using Form form = Show(box);

        Assert.NotNull(ShieldOf(box));

        box.Text = "text";
        Assert.Empty(box.Controls);
    }
}
