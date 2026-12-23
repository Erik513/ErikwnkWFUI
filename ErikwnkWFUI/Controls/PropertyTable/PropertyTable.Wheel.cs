using System;
using System.Windows.Forms;
using ErikwnkWFUI.Native;

namespace ErikwnkWFUI.Controls
{
    // The mouse wheel scrolls the table: an editor under the pointer (a combo box, a number box, a list, a long text) takes it only while it
    // has the focus, or a turn meant to scroll the table would change a value on the way.
    public partial class PropertyTable
    {
        private WheelFilter _wheelFilter;

        /// <inheritdoc/>
        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);

            if (_wheelFilter == null)
            {
                _wheelFilter = new WheelFilter(this);
                Application.AddMessageFilter(_wheelFilter);
            }
        }

        /// <inheritdoc/>
        protected override void OnHandleDestroyed(EventArgs e)
        {
            if (_wheelFilter != null)
            {
                Application.RemoveMessageFilter(_wheelFilter);
                _wheelFilter = null;
            }

            base.OnHandleDestroyed(e);
        }

        // True when the turn was given to the table instead of the editor it was meant for.
        private bool TakeWheel(ref Message m)
        {
            if (m.Msg != NativeMethods.WM_MOUSEWHEEL || !IsHandleCreated)
                return false;

            // (The editor, or a part of one: a number box and a combo box have windows of their own inside.)
            for (Control control = Control.FromChildHandle(m.HWnd); control != null && control != this; control = control.Parent)
            {
                // (A label of the left column has nothing to scroll: it is always the table that scrolls.)
                if (!(control is SelectableText))
                {
                    if (!_editors.Contains(control))
                        continue;

                    if (control.ContainsFocus)
                        return false;
                }

                NativeMethods.SendMessage(Handle, m.Msg, m.WParam, m.LParam);

                return true;
            }

            return false;
        }

        private sealed class WheelFilter : IMessageFilter
        {
            private readonly PropertyTable _table;

            public WheelFilter(PropertyTable table)
            {
                _table = table;
            }

            public bool PreFilterMessage(ref Message m)
            {
                return _table.TakeWheel(ref m);
            }
        }
    }
}
