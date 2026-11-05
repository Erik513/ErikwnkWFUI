using System.Drawing;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using ErikwnkWFUI.Styles;
using TextBox = System.Windows.Forms.TextBox;

namespace ErikwnkWFUI.Tests.Controls.TextBoxes;

/// <summary>The frame of a text box has pixels of its own: a scroll bar lies inside it and never over it (found in ReleaseUpdaterGui: a doubled frame, a frame that flickered at the bar).</summary>
public class TextBoxScrollBarFrameTests
{
    [DllImport("user32.dll")] private static extern bool RedrawWindow(IntPtr handle, IntPtr rectangle, IntPtr region, uint flags);
    [DllImport("user32.dll")] private static extern IntPtr GetWindowDC(IntPtr handle);
    [DllImport("user32.dll")] private static extern int ReleaseDC(IntPtr handle, IntPtr dc);
    [DllImport("gdi32.dll")] private static extern bool BitBlt(IntPtr destination, int x, int y, int width, int height, IntPtr source, int sourceX, int sourceY, int operation);
    [DllImport("user32.dll")] private static extern IntPtr SendMessage(IntPtr handle, int message, IntPtr wParam, IntPtr lParam);

    // What the window shows: the device context of the window, not a print of it.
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

    private static Color FrameOf(TextBox box)
    {
        return (Color)box.GetType().GetMethod("GetFrameColorNow", BindingFlags.NonPublic | BindingFlags.Instance)!.Invoke(box, null)!;
    }

    [Fact]
    public void ThePaintOfTheNonClientArea_PaintsTheScrollBar_AndLeavesTheFrameLineToTheLibrary()
    {
        using Form form = new Form { StartPosition = FormStartPosition.Manual, Location = new Point(50, 50), ClientSize = new Size(300, 200), ShowInTaskbar = false };
        TextBox box = UIStyles.TextBoxes.CreateStandard("", "");
        box.Multiline = true;
        box.ScrollBars = ScrollBars.Vertical;
        box.Location = new Point(20, 20);
        box.Size = new Size(150, 80);
        box.Text = string.Join("\r\n", Enumerable.Range(0, 30).Select(i => "Line " + i));
        form.Controls.Add(box);
        form.Show();
        Application.DoEvents();
        RedrawWindow(box.Handle, IntPtr.Zero, IntPtr.Zero, 0x1 | 0x4 | 0x80 | 0x100 | 0x400);
        Application.DoEvents();

        int bar = box.Width - box.ClientSize.Width - 2;
        Color frame = FrameOf(box);

        // The bar is wiped out (magenta), then the system is asked to paint the non-client area as it does when the mouse crosses the frame.
        IntPtr dc = GetWindowDC(box.Handle);

        using (Graphics g = Graphics.FromHdc(dc))
        using (SolidBrush wipe = new SolidBrush(Color.Magenta))
            g.FillRectangle(wipe, box.Width - 1 - bar, 2, bar, box.Height - 4);

        ReleaseDC(box.Handle, dc);
        SendMessage(box.Handle, 0x0085, (IntPtr)1, IntPtr.Zero);

        using Bitmap picture = Grab(box);
        int middle = picture.Height / 2;

        Assert.NotEqual(Color.Magenta.ToArgb(), picture.GetPixel(picture.Width - 1 - bar / 2, middle).ToArgb());
        Assert.Equal(frame.ToArgb(), picture.GetPixel(picture.Width - 1, middle).ToArgb());
    }

    [Fact]
    public void AScrollBar_LiesInsideTheFrame_AndTheFrameIsOneLineOnEverySide()
    {
        using Form form = new Form { StartPosition = FormStartPosition.Manual, Location = new Point(50, 50), ClientSize = new Size(300, 200), ShowInTaskbar = false };
        TextBox box = UIStyles.TextBoxes.CreateStandard("", "");
        box.Multiline = true;
        box.ScrollBars = ScrollBars.Vertical;
        box.Location = new Point(20, 20);
        box.Size = new Size(150, 80);
        box.Text = string.Join("\r\n", Enumerable.Range(0, 30).Select(i => "Line " + i));
        form.Controls.Add(box);
        form.Show();
        Application.DoEvents();
        RedrawWindow(box.Handle, IntPtr.Zero, IntPtr.Zero, 0x1 | 0x4 | 0x80 | 0x100 | 0x400);
        Application.DoEvents();

        Color frame = FrameOf(box);
        int bar = box.Width - box.ClientSize.Width - 2;
        Assert.True(bar >= 8, "the box has a scroll bar");

        // (Again after the bar has been used: the messages of the bar do not touch the frame.)
        for (int pass = 0; pass < 2; pass++)
        {
            using (Bitmap picture = Grab(box))
            {
                int w = picture.Width;
                int h = picture.Height;
                int middle = h / 2;

                Assert.Equal(frame.ToArgb(), picture.GetPixel(0, middle).ToArgb());
                Assert.Equal(frame.ToArgb(), picture.GetPixel(w - 1, middle).ToArgb());
                Assert.Equal(frame.ToArgb(), picture.GetPixel(w / 3, 0).ToArgb());
                Assert.Equal(frame.ToArgb(), picture.GetPixel(w / 3, h - 1).ToArgb());

                // Next to the frame: the bar (not the frame), and left of the bar the field - no second line of the frame there.
                Assert.NotEqual(frame.ToArgb(), picture.GetPixel(w - 2, middle).ToArgb());
                int fieldEdge = w - 2 - bar;
                Assert.Equal(box.BackColor.ToArgb(), picture.GetPixel(fieldEdge, middle).ToArgb());

                // The bar itself is painted: the system's paint of the non-client area has not been taken away with the frame line.
                int barMiddle = w - 2 - bar / 2;
                bool barShows = false;

                for (int y = 4; y < h - 4; y++)
                    barShows |= picture.GetPixel(barMiddle, y).ToArgb() != box.BackColor.ToArgb();

                Assert.True(barShows, "the scroll bar is not painted");
                Assert.Equal(box.BackColor.ToArgb(), picture.GetPixel(1, middle).ToArgb());
            }

            SendMessage(box.Handle, 0x0115, (IntPtr)1, IntPtr.Zero);
            SendMessage(box.Handle, 0x00A0, (IntPtr)7, IntPtr.Zero);
            SendMessage(box.Handle, 0x0085, (IntPtr)1, IntPtr.Zero);
            Application.DoEvents();
        }
    }
}
