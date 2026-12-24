using System;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace ErikwnkWFUI.Forms
{
    // The window tells Windows where its maximize button is: Windows 11 then offers its arrangements there (snap layouts). The mouse over the
    // button is the window's from then on, so hover and click are done here.
    public partial class AppForm
    {
        private const int WmNcHitTestMessage = 0x0084;
        private const int WmNcMouseMove = 0x00A0;
        private const int WmNcLButtonDown = 0x00A1;
        private const int WmNcLButtonUp = 0x00A2;
        private const int WmNcLButtonDblClk = 0x00A3;
        private const int WmNcMouseLeave = 0x02A2;
        private const int HtMaxButton = 9;
        private const uint TmeLeave = 0x00000002;
        private const uint TmeNonClient = 0x00000010;

        private bool _maximizePressed;

        [StructLayout(LayoutKind.Sequential)]
        private struct TrackMouse
        {
            public int Size;
            public uint Flags;
            public IntPtr Window;
            public int HoverTime;
        }

        [DllImport("user32.dll")]
        private static extern bool TrackMouseEvent(ref TrackMouse track);

        private void AnswerMaximizeHitTest(ref Message m)
        {
            if (!_canSnap || m.Msg != WmNcHitTestMessage)
                return;

            long packed = (long)m.LParam;
            Point point = new Point(unchecked((short)(packed & 0xFFFF)), unchecked((short)((packed >> 16) & 0xFFFF)));

            if (_titleBar.MaximizeButtonOnScreen.Contains(point))
                m.Result = (IntPtr)HtMaxButton;
        }

        // True when the message is done with.
        private bool HandleMaximizeButtonMessage(ref Message m)
        {
            if (!_canSnap)
                return false;

            bool onButton = (m.Msg == WmNcMouseMove || m.Msg == WmNcLButtonDown || m.Msg == WmNcLButtonUp || m.Msg == WmNcLButtonDblClk)
                && (int)(long)m.WParam == HtMaxButton;

            switch (m.Msg)
            {
                case WmNcMouseMove:
                    if (!onButton)
                        _maximizePressed = false;

                    _titleBar.ShowMaximizeButtonState(onButton, _maximizePressed);

                    if (onButton)
                    {
                        TrackMouse track = new TrackMouse { Size = Marshal.SizeOf(typeof(TrackMouse)), Flags = TmeLeave | TmeNonClient, Window = Handle };
                        TrackMouseEvent(ref track);
                    }

                    return false;

                case WmNcMouseLeave:
                    _maximizePressed = false;
                    _titleBar.ShowMaximizeButtonState(false, false);

                    return false;

                // (Not handed on: the system would draw and run a caption button of its own.)
                case WmNcLButtonDown:
                case WmNcLButtonDblClk:
                    if (!onButton)
                        return false;

                    _maximizePressed = true;
                    _titleBar.ShowMaximizeButtonState(true, true);
                    m.Result = IntPtr.Zero;

                    return true;

                case WmNcLButtonUp:
                    if (!onButton)
                        return false;

                    bool clicked = _maximizePressed;
                    _maximizePressed = false;
                    _titleBar.ShowMaximizeButtonState(false, false);

                    if (clicked)
                        _titleBar.ClickMaximizeButton();

                    m.Result = IntPtr.Zero;

                    return true;

                default:
                    return false;
            }
        }
    }
}
