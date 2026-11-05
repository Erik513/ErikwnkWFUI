using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using ErikwnkWFUI.Styles;
using WfuiListBox = ErikwnkWFUI.Controls.ListBox;

namespace ErikwnkWFUI.Tests.Controls.ListBox;

/// <summary>An item that the mouse enters is painted again; the system must not erase it in the color of the list first (the item flashed).</summary>
public class ListBoxEraseTests
{
    [DllImport("user32.dll")]
    private static extern IntPtr SendMessage(IntPtr handle, int message, IntPtr wParam, IntPtr lParam);

    [DllImport("user32.dll")]
    private static extern IntPtr GetDC(IntPtr handle);

    [DllImport("user32.dll")]
    private static extern int ReleaseDC(IntPtr handle, IntPtr dc);

    [DllImport("gdi32.dll")]
    private static extern bool BitBlt(IntPtr destination, int x, int y, int width, int height, IntPtr source, int sourceX, int sourceY, int operation);

    [Fact]
    public void TheEraseOfTheBackground_LeavesTheItemsAlone_AndPaintsOnlyBelowThem()
    {
        using Form form = new Form { StartPosition = FormStartPosition.Manual, Location = new Point(50, 50), ClientSize = new Size(200, 300), ShowInTaskbar = false };
        WfuiListBox list = (WfuiListBox)UIStyles.ListBoxes.CreateStandard();
        list.Dock = DockStyle.Fill;
        list.Items.AddRange(new object[] { "A", "B", "C" });
        form.Controls.Add(list);
        form.Show();
        Application.DoEvents();

        using Bitmap picture = new Bitmap(list.ClientSize.Width, list.ClientSize.Height);
        using (Graphics g = Graphics.FromImage(picture))
            g.Clear(Color.Magenta);

        using (Graphics g = Graphics.FromImage(picture))
        {
            IntPtr hdc = g.GetHdc();

            try
            {
                Assert.Equal(1, (int)SendMessage(list.Handle, 0x0014, hdc, IntPtr.Zero));
            }
            finally
            {
                g.ReleaseHdc(hdc);
            }
        }

        Rectangle item = list.GetItemRectangle(1);
        Assert.Equal(Color.Magenta.ToArgb(), picture.GetPixel(item.Left + 5, item.Top + 5).ToArgb());

        int below = list.GetItemRectangle(2).Bottom + 10;
        Assert.Equal(list.BackColor.ToArgb(), picture.GetPixel(10, below).ToArgb());
    }

    [Fact]
    public void EveryItem_ShowsItsText_AsPaintedOnTheWindow()
    {
        using Form form = new Form { StartPosition = FormStartPosition.Manual, Location = new Point(50, 50), ClientSize = new Size(200, 300), ShowInTaskbar = false };
        WfuiListBox list = (WfuiListBox)UIStyles.ListBoxes.CreateStandard();
        list.Dock = DockStyle.Fill;
        list.Items.AddRange(new object[] { "Alpha", "Beta", "Gamma", "Delta" });
        list.SelectedIndex = 2;
        form.Controls.Add(list);
        form.Show();
        Application.DoEvents();
        list.Update();

        // (What the window shows: the device context of the window, not a print of it.)
        using Bitmap picture = new Bitmap(list.ClientSize.Width, list.ClientSize.Height);

        using (Graphics g = Graphics.FromImage(picture))
        {
            IntPtr target = g.GetHdc();
            IntPtr source = GetDC(list.Handle);
            BitBlt(target, 0, 0, picture.Width, picture.Height, source, 0, 0, 0x00CC0020);
            ReleaseDC(list.Handle, source);
            g.ReleaseHdc(target);
        }

        for (int index = 0; index < 4; index++)
        {
            Rectangle item = list.GetItemRectangle(index);
            int ground = picture.GetPixel(item.Right - 4, item.Top + 4).ToArgb();
            int ink = 0;

            for (int x = item.Left + 8; x < item.Left + 60; x++)
            {
                for (int y = item.Top + 3; y < item.Bottom - 3; y++)
                {
                    if (picture.GetPixel(x, y).ToArgb() != ground)
                        ink++;
                }
            }

            Assert.True(ink > 20, "item " + index + " shows no text");
        }
    }
}
