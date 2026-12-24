using System;
using System.ComponentModel;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using ErikwnkWFUI.Native;
using ErikwnkWFUI.Styles;
using static ErikwnkWFUI.Native.NativeMethods;

namespace ErikwnkWFUI.Controls
{
    // The text that stands in an empty box.
    public partial class ComboBox
    {
        private string _placeholder = "";
        private EditPainter _editPainter;

        /// <summary>
        /// A pale text in the box while nothing is chosen ("Please choose ...") - also in a drop-down list, which the standard box cannot do. In the
        /// editable style it stands in the empty text field. Empty (the default) shows none.
        /// </summary>
        [DefaultValue("")]
        [Category("Appearance")]
        public string Placeholder
        {
            get { return _placeholder; }
            set
            {
                _placeholder = value ?? "";
                Invalidate(true);
            }
        }

        private Color PlaceholderColor
        {
            get { return UIColors.EnsureContrast(UIColors.TextMuted, BackColor, 3.0); }
        }

        // The text field of the editable style is a window of the system: the text is drawn over it while it is empty.
        private void AttachEditPainter()
        {
            _editPainter?.ReleaseHandle();

            NativeComboBoxInfo info = new NativeComboBoxInfo { cbSize = Marshal.SizeOf(typeof(NativeComboBoxInfo)) };

            if (DropDownStyle == ComboBoxStyle.DropDownList || !GetComboBoxInfo(Handle, ref info) || info.hwndEdit == IntPtr.Zero)
                return;

            _editPainter = new EditPainter(this);
            _editPainter.AssignHandle(info.hwndEdit);
        }

        private sealed class EditPainter : NativeWindow
        {
            private const int WmPaint = 0x000F, WmGetTextLength = 0x000E;

            private readonly ComboBox _owner;
            private bool _empty = true;

            public EditPainter(ComboBox owner)
            {
                _owner = owner;
            }

            [DllImport("user32.dll", CharSet = CharSet.Unicode)]
            private static extern int GetWindowTextLength(IntPtr window);

            [DllImport("user32.dll")]
            private static extern bool InvalidateRect(IntPtr window, IntPtr rect, bool erase);

            protected override void WndProc(ref Message m)
            {
                base.WndProc(ref m);

                // (Asking for the length is a message to this window too.)
                if (m.Msg == WmGetTextLength || _owner._placeholder.Length == 0 || Handle == IntPtr.Zero)
                    return;

                bool empty = GetWindowTextLength(Handle) == 0;

                // (The field draws typed characters without repainting the rest: the pale text has to be wiped.)
                if (empty != _empty)
                {
                    _empty = empty;
                    InvalidateRect(Handle, IntPtr.Zero, true);
                }

                if (m.Msg != WmPaint || !empty)
                    return;

                using (Graphics g = Graphics.FromHwnd(Handle))
                {
                    TextRenderer.DrawText(g, _owner._placeholder, _owner.Font, Point.Empty, _owner.PlaceholderColor,
                        TextFormatFlags.NoPrefix | TextFormatFlags.NoPadding);
                }
            }
        }
    }
}
