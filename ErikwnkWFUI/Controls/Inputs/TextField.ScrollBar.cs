using System;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace ErikwnkWFUI.Controls
{
    // The vertical scroll bar of a box of several lines: shown only while the text has more lines than the box.
    public partial class TextField
    {
        private const int EM_GETLINECOUNT = 0x00BA;
        private const int WS_VSCROLL = 0x00200000;
        private const int GWL_STYLE = -16;
        private const int SB_VERT = 1;

        private bool _updatingScrollBar;

        // With ScrollBars.Vertical the standard box shows its bar at once - also while it is empty or the text is short, with both arrows
        // out of use. The bar is shown here when the text needs more lines than the box has, and goes when it does not.
        //
        // The bar takes room from the width, and the lines wrap again. So it is left alone while it cannot go back and forth: with the bar
        // shown the lines are at least as many as without it, so a text that fits with the bar fits without it too, and a text that needs
        // the bar with the wide lines needs it with the narrow ones.
        private void UpdateVerticalScrollBar()
        {
            if (_updatingScrollBar || !IsHandleCreated || !Multiline || (ScrollBars & ScrollBars.Vertical) == 0)
                return;

            int lines = (int)SendMessage(Handle, EM_GETLINECOUNT, IntPtr.Zero, IntPtr.Zero);
            int lineHeight = Math.Max(1, Font.Height);
            int visible = Math.Max(1, GetTextArea().Height / lineHeight);
            bool needed = lines > visible;
            bool shown = (GetWindowLong(Handle, GWL_STYLE) & WS_VSCROLL) != 0;

            if (needed == shown)
                return;

            _updatingScrollBar = true;

            try
            {
                ShowScrollBar(Handle, SB_VERT, needed);
            }
            finally
            {
                _updatingScrollBar = false;
            }
        }

        // Whether the vertical scroll bar is shown now (for the tests).
        internal bool VerticalScrollBarShown
        {
            get { return IsHandleCreated && (GetWindowLong(Handle, GWL_STYLE) & WS_VSCROLL) != 0; }
        }

        [DllImport("user32.dll")]
        private static extern int GetWindowLong(IntPtr handle, int index);

        [DllImport("user32.dll")]
        private static extern bool ShowScrollBar(IntPtr handle, int bar, bool show);
    }
}
