using System;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace ErikwnkWFUI.Forms
{
    // Docking to half a screen (Win+Arrow, dragging to an edge). Windows offers it only to windows with a sizing frame and a maximize box. A
    // borderless window gets both styles, and no frame: its whole area stays its client area. The styles are set on the window that exists, not in
    // CreateParams - from those Windows Forms works out the client size of a window that is not there yet, a frame too small.
    public partial class AppForm
    {
        private const int WsThickFrame = 0x00040000;
        private const int WsMaximizeBox = 0x00010000;
        private const int GwlStyle = -16;
        private const int WmStyleChanging = 0x007C;
        private const int WmNcCalcSize = 0x0083;
        private const int WmNcActivate = 0x0086;
        private const uint SwpFrameChanged = 0x0001 | 0x0002 | 0x0004 | 0x0010 | 0x0020;
        private const int DwmWindowCornerPreference = 33;
        private const int DwmDoNotRound = 1;

        // Whether this window can be docked: borderless, resizable and with a maximize button.
        private readonly bool _canSnap;

        [StructLayout(LayoutKind.Sequential)]
        private struct StyleChange
        {
            public int Old;
            public int New;
        }

        [DllImport("user32.dll")]
        private static extern int GetWindowLong(IntPtr window, int index);

        [DllImport("user32.dll")]
        private static extern int SetWindowLong(IntPtr window, int index, int value);

        [DllImport("user32.dll")]
        private static extern bool SetWindowPos(IntPtr window, IntPtr after, int x, int y, int width, int height, uint flags);

        [DllImport("dwmapi.dll")]
        private static extern int DwmSetWindowAttribute(IntPtr window, int attribute, ref int value, int size);

        private void EnableSnapping()
        {
            if (!_canSnap)
                return;

            // (Windows 11 rounds the corners of a window with a frame; this one keeps the corners it had. Older systems refuse the call.)
            int corners = DwmDoNotRound;
            DwmSetWindowAttribute(Handle, DwmWindowCornerPreference, ref corners, sizeof(int));

            SetWindowLong(Handle, GwlStyle, GetWindowLong(Handle, GwlStyle) | WsThickFrame | WsMaximizeBox);
            SetWindowPos(Handle, IntPtr.Zero, 0, 0, 0, 0, SwpFrameChanged);
        }

        // True when the message is done with.
        private bool HandleSnapMessage(ref Message m)
        {
            if (!_canSnap)
                return false;

            switch (m.Msg)
            {
                // Windows Forms writes the styles anew when a property of the window changes: the two stay.
                case WmStyleChanging:
                    if ((int)(long)m.WParam == GwlStyle)
                    {
                        StyleChange change = (StyleChange)Marshal.PtrToStructure(m.LParam, typeof(StyleChange));
                        change.New |= WsThickFrame | WsMaximizeBox;
                        Marshal.StructureToPtr(change, m.LParam, false);
                    }

                    return false;

                // No frame: the client area is the whole window.
                case WmNcCalcSize:
                    if (m.WParam == IntPtr.Zero)
                        return false;

                    m.Result = IntPtr.Zero;

                    return true;

                // (Without this the system paints a frame of its own when the window loses or gets the focus.)
                case WmNcActivate:
                    m.LParam = new IntPtr(-1);

                    return false;

                default:
                    return false;
            }
        }
    }
}
