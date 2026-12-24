using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using ErikwnkWFUI.Forms;
using ErikwnkWFUI.Tests.Controls.ToastForms;
using ErikwnkWFUI.Tests.Infrastructure;

namespace ErikwnkWFUI.Tests.Forms;

/// <summary>Docking to half a screen: the window has the styles Windows asks for, and still no frame.</summary>
[Collection(AccentColorTestCollection.Name)]
public class AppFormSnapTests : ToastTestBase
{
    private const int WsThickFrame = 0x00040000;
    private const int WsMaximizeBox = 0x00010000;

    [DllImport("user32.dll")]
    private static extern int GetWindowLong(IntPtr window, int index);

    [DllImport("user32.dll")]
    private static extern IntPtr SendMessage(IntPtr window, int message, IntPtr wParam, IntPtr lParam);

    private static IntPtr At(Point point)
    {
        return (IntPtr)((point.Y << 16) | (point.X & 0xFFFF));
    }

    private static bool CanDock(Form form)
    {
        int style = GetWindowLong(form.Handle, -16);

        return (style & WsThickFrame) != 0 && (style & WsMaximizeBox) != 0;
    }

    private static AppForm Window(FormOptions options)
    {
        AppForm form = new AppForm(options) { StartPosition = FormStartPosition.Manual, Location = new Point(100, 100) };
        form.ClientSize = new Size(500, 300);

        return form;
    }

    [Fact]
    public void AResizableWindow_CanBeDocked_AndKeepsItsSizeWithoutAFrame()
    {
        using AppForm form = Window(new FormOptions { Title = "Window" });
        Panel content = new Panel { Anchor = AnchorStyles.Top | AnchorStyles.Right, Location = new Point(380, 40), Size = new Size(100, 40) };
        form.Controls.Add(content);
        content.BringToFront();

        form.Show();

        Assert.True(CanDock(form));
        Assert.Equal(new Size(500, 300), form.Size);
        Assert.Equal(new Size(500, 300), form.ClientSize);
        Assert.Equal(380, content.Left);

        form.Size = new Size(600, 350);
        Assert.Equal(new Size(600, 350), form.ClientSize);
    }

    [Fact]
    public void TheStylesStay_WhenWindowsFormsWritesThemAnew()
    {
        using AppForm form = Window(new FormOptions { Title = "Window" });
        form.Show();

        form.ControlBox = false;
        form.ShowInTaskbar = false;
        form.TopMost = true;

        Assert.True(CanDock(form));
        Assert.Equal(form.Size, form.ClientSize);
    }

    [Fact]
    public void TheSpotOfTheMaximizeButton_IsTheWindows_AndHoverAndClickStillWork()
    {
        using AppForm form = Window(new FormOptions { Title = "Window" });
        form.Show();
        Button maximize = form.TitleBar.GetPrivateField<Button>("_maximizeButton")!;
        Point middle = maximize.PointToScreen(new Point(maximize.Width / 2, maximize.Height / 2));
        Color resting = maximize.BackColor;

        Assert.Equal(-1, (long)SendMessage(maximize.Handle, 0x84, IntPtr.Zero, At(middle)));
        Assert.Equal(-1, (long)SendMessage(form.TitleBar.Handle, 0x84, IntPtr.Zero, At(middle)));
        Assert.Equal(9, (long)SendMessage(form.Handle, 0x84, IntPtr.Zero, At(middle)));

        SendMessage(form.Handle, 0xA0, (IntPtr)9, At(middle));
        Assert.NotEqual(resting, maximize.BackColor);
        SendMessage(form.Handle, 0x2A2, IntPtr.Zero, IntPtr.Zero);
        Assert.Equal(resting, maximize.BackColor);

        SendMessage(form.Handle, 0xA1, (IntPtr)9, At(middle));
        SendMessage(form.Handle, 0xA2, (IntPtr)9, At(middle));
        Assert.Equal(FormWindowState.Maximized, form.WindowState);
        Assert.Equal(resting, maximize.BackColor);
    }

    [Fact]
    public void AWindowThatCannotBeResizedOrMaximized_IsLeftAsItWas()
    {
        foreach (FormOptions options in new[]
        {
            new FormOptions { Resizable = false },
            new FormOptions { ShowMaximizeButton = false },
            new FormOptions { AllowWindowSnapAndMaximize = false },
        })
        {
            using AppForm form = Window(options);
            form.Show();

            Assert.False(CanDock(form));
        }
    }
}
