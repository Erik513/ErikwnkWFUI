using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace ErikwnkWFUI.Tests.Controls.ComboBoxes;

// The text field of a disabled box asks for its colors as a "static" control, which the system would answer with white.
public class ComboBoxDisabledFieldTests
{
    [DllImport("user32.dll")] private static extern IntPtr SendMessage(IntPtr handle, int message, IntPtr wParam, IntPtr lParam);
    [DllImport("gdi32.dll")] private static extern int GetObject(IntPtr handle, int size, int[] brush);

    [Theory]
    [InlineData(ComboBoxStyle.DropDown)]
    [InlineData(ComboBoxStyle.Simple)]
    public void ADisabledTextField_GetsTheColorOfTheBox(ComboBoxStyle style)
    {
        using ErikwnkWFUI.Controls.ComboBox box = UIStyles.ComboBoxes.CreateStandard();
        box.DropDownStyle = style;
        _ = box.Handle;
        box.Enabled = false;
        using Bitmap canvas = new Bitmap(10, 10);
        using Graphics graphics = Graphics.FromImage(canvas);
        IntPtr dc = graphics.GetHdc();

        try
        {
            IntPtr brush = SendMessage(box.Handle, 0x0138 /* WM_CTLCOLORSTATIC */, dc, box.Handle);

            // (A LOGBRUSH: style, color as 0x00BBGGRR, hatch.)
            int[] parts = new int[4];
            Assert.True(GetObject(brush, parts.Length * sizeof(int), parts) > 0);
            Assert.Equal(ColorTranslator.ToWin32(box.BackColor), parts[1]);
        }
        finally
        {
            graphics.ReleaseHdc(dc);
        }
    }
}
