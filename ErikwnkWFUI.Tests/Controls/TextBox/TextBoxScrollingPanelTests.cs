using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using ErikwnkWFUI.Styles;

namespace ErikwnkWFUI.Tests.Controls.TextBoxes;

/// <summary>A box that scrolls into view in an AutoScroll panel has the edge at its right in the color of the box, not dark.</summary>
public class TextBoxScrollingPanelTests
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
            BitBlt(target, 0, 0, box.Width, box.Height, source, 0, 0, 0x00CC0020 | 0x40000000);
            ReleaseDC(box.Handle, source);
            g.ReleaseHdc(target);
        }

        return picture;
    }

    [Fact]
    public void TheEdgeAtTheRight_OfBoxesThatScrollIntoView_HasTheColorOfTheBox()
    {
        using Form form = new Form { StartPosition = FormStartPosition.Manual, Location = new Point(50, 50), ClientSize = new Size(320, 200), ShowInTaskbar = false };
        ErikwnkWFUI.Controls.Panel scroll = new ErikwnkWFUI.Controls.Panel { Dock = DockStyle.Fill, AutoScroll = true };
        List<System.Windows.Forms.TextBox> boxes = new List<System.Windows.Forms.TextBox>();

        for (int i = 0; i < 20; i++)
        {
            System.Windows.Forms.TextBox box = UIStyles.TextBoxes.CreateStandard("value " + i, "Hint");
            box.TabStop = false;
            box.Location = new Point(10, 10 + i * 40);
            box.Size = new Size(250, 26);
            scroll.Controls.Add(box);
            boxes.Add(box);
        }

        form.Controls.Add(scroll);
        form.Show();
        Application.DoEvents();

        scroll.AutoScrollPosition = new Point(0, 300);
        Application.DoEvents();
        scroll.AutoScrollPosition = new Point(0, 500);
        Application.DoEvents();

        List<string> dark = new List<string>();
        int looked = 0;

        foreach (System.Windows.Forms.TextBox box in boxes)
        {
            Rectangle visible = scroll.RectangleToClient(box.RectangleToScreen(box.ClientRectangle));

            if (visible.Top < 0 || visible.Bottom > scroll.ClientSize.Height)
                continue;

            looked++;
            using Bitmap picture = Grab(box);
            Color pixel = picture.GetPixel(box.Width - 4, box.Height / 2);

            if (Math.Abs(pixel.R - box.BackColor.R) + Math.Abs(pixel.G - box.BackColor.G) + Math.Abs(pixel.B - box.BackColor.B) > 30)
                dark.Add(box.Text + " " + pixel);
        }

        Assert.True(looked >= 3, "boxes in view: " + looked);
        Assert.True(dark.Count == 0, "boxes with a wrong right edge: " + string.Join("; ", dark));
    }
}
