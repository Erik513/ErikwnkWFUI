using System.Drawing;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Windows.Forms;

namespace ErikwnkWFUI.Tests.Infrastructure;

/// <summary>
/// On the hidden desktop of the test run every window that becomes the active one waits two seconds for the system - unless the process
/// already has another visible window. So one is kept for the whole run: a bare window far off the screen on a thread of its own (it is not
/// a Form, so it is not in Application.OpenForms and no test sees it).
/// </summary>
internal static class ActivationAnchor
{
    private sealed class AnchorWindow : NativeWindow
    {
        public AnchorWindow()
        {
            CreateHandle(new CreateParams
            {
                Caption = "ErikwnkWFUI.Tests anchor",
                X = -32000,
                Y = -32000,
                Width = 10,
                Height = 10,
                Style = unchecked((int)0x80000000), // WS_POPUP
                ExStyle = 0x80                      // WS_EX_TOOLWINDOW
            });
        }
    }

    [System.Runtime.InteropServices.DllImport("user32.dll")]
    private static extern bool ShowWindow(IntPtr window, int command);

    [System.Runtime.InteropServices.DllImport("user32.dll")]
    private static extern IntPtr SetActiveWindow(IntPtr window);

    [ModuleInitializer]
    internal static void Init()
    {
        using ManualResetEventSlim ready = new ManualResetEventSlim();

        Thread thread = new Thread(() =>
        {
            try
            {
                AnchorWindow anchor = new AnchorWindow();
                ShowWindow(anchor.Handle, 5); // SW_SHOW: the anchor is the active window of the process
                SetActiveWindow(anchor.Handle);
            }
            finally
            {
                ready.Set();
            }

            Application.Run();
        })
        { IsBackground = true, Name = "Test anchor window" };

        thread.SetApartmentState(ApartmentState.STA);
        thread.Start();
        ready.Wait(5000);
    }
}
