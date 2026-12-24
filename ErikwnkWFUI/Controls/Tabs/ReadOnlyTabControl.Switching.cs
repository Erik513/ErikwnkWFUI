using System;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using static ErikwnkWFUI.Native.NativeMethods;

namespace ErikwnkWFUI.Controls
{
    // A page in one piece: while another one is shown (its controls get their windows then, which takes a moment on a full
    // page) the old picture stays on the screen, instead of an empty area with nothing but a scroll bar.
    public partial class ReadOnlyTabControl
    {
        // The notification of the native control, as Windows Forms hands it back to it.
        private const int ReflectedNotify = 0x2000 + 0x004E;
        private const int SelectionChanged = -551;
        private const int SetRedraw = 0x000B;

        private bool _isSwitching;

        private bool IsSelectionChange(ref Message m)
        {
            // (The code follows two pointer-sized fields.)
            return m.Msg == ReflectedNotify && m.LParam != IntPtr.Zero && Marshal.ReadInt32(m.LParam, IntPtr.Size * 2) == SelectionChanged;
        }

        private void ShowInOnePiece(Action change)
        {
            // (Turning drawing on again would show a control that is hidden.)
            if (_isSwitching || !IsHandleCreated || !Visible)
            {
                change();

                return;
            }

            _isSwitching = true;
            // (To the default handling of Windows, which takes the visible style away: the native tab control keeps the
            // message to itself, and its page would be drawn all the same.)
            DefWindowProc(Handle, SetRedraw, IntPtr.Zero, IntPtr.Zero);

            try
            {
                change();
            }
            finally
            {
                _isSwitching = false;

                if (IsHandleCreated)
                {
                    DefWindowProc(Handle, SetRedraw, (IntPtr)1, IntPtr.Zero);
                    RedrawWindow(Handle, IntPtr.Zero, IntPtr.Zero, RDW_INVALIDATE | RDW_ERASE | RDW_FRAME | RDW_ALLCHILDREN | RDW_UPDATENOW);
                    _scrollButtons.Refresh();
                }
            }
        }
    }
}
