using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using ErikwnkWFUI.Localization;

namespace ErikwnkWFUI.Controls
{
    // Removing an entry of the open list by a right click.
    public partial class ComboBox
    {
        private const int WmRightButtonDown = 0x0204;
        private const int WmRightButtonUp = 0x0205;
        private const int LbItemFromPoint = 0x01A9;

        private ContextMenuStrip _removeMenu;
        private int _removeIndex = -1;
        private bool _removeFromNativeList;

        /// <summary>
        /// Whether a right click on an entry of the open list offers to remove it (for lists the user owns: recent files, addresses, search words).
        /// Off by default; not for the <c>Simple</c> style. <see cref="ItemRemoving"/> can refuse it, <see cref="ItemRemoved"/> is the place to
        /// save the list. Entries of a <c>DataSource</c> are removed from it when it is a binding list; else the program does that.
        /// </summary>
        [DefaultValue(false)]
        [Category("Behavior")]
        public bool AllowRemoveItems { get; set; }

        /// <summary>Raised before an entry is removed; <c>Cancel</c> keeps it.</summary>
        public event EventHandler<ComboBoxItemEventArgs> ItemRemoving;

        /// <summary>Raised after an entry was removed by the user.</summary>
        public event EventHandler<ComboBoxItemEventArgs> ItemRemoved;

        // A right button message of the open list of the system: swallowed (the list would treat it as a choice), the menu on release.
        private bool HandleRightClick(IntPtr list, ref Message m)
        {
            if (!AllowRemoveItems || (m.Msg != WmRightButtonDown && m.Msg != WmRightButtonUp))
                return false;

            long result = (long)Native.NativeMethods.SendMessage(list, LbItemFromPoint, IntPtr.Zero, m.LParam);
            int index = (int)(result & 0xFFFF);

            // (Beside the list - it holds the mouse while it is open - the click is the system's.)
            if (((result >> 16) & 0xFFFF) != 0 || index >= Items.Count)
                return false;

            if (m.Msg == WmRightButtonUp)
            {
                Point where = Cursor.Position;

                // (The open list holds the mouse: it has to close before a menu can be used. It opens again after a removal.)
                BeginInvoke(new Action(() =>
                {
                    DroppedDown = false;
                    ShowRemoveMenu(index, where, true);
                }));
            }

            return true;
        }

        internal void ShowRemoveMenu(int index, Point screen, bool fromNativeList)
        {
            if (index < 0 || index >= Items.Count)
                return;

            if (_removeMenu == null)
            {
                _removeMenu = (ContextMenuStrip)UIStyles.ContextMenuStrips.CreateStandard();
                _removeMenu.ShowImageMargin = false;
                _removeMenu.Items.Add("", null, (sender, e) => RemoveChosen());
            }

            _removeIndex = index;
            _removeFromNativeList = fromNativeList;
            _removeMenu.Items[0].Text = UIStrings.Get("ComboBox.Remove");
            _removeMenu.Show(screen);
        }

        private void RemoveChosen()
        {
            if (!RemoveByUser(_removeIndex))
                return;

            if (IsSearchOpen)
                ShowSearch(Text);
            else if (_removeFromNativeList && Items.Count > 0 && IsHandleCreated)
                BeginInvoke(new Action(() => DroppedDown = true));
        }

        // What the menu does; false when the program refused.
        internal bool RemoveByUser(int index)
        {
            if (index < 0 || index >= Items.Count)
                return false;

            ComboBoxItemEventArgs args = new ComboBoxItemEventArgs(Items[index], index);
            ItemRemoving?.Invoke(this, args);

            if (args.Cancel)
                return false;

            if (DataSource == null)
                Items.RemoveAt(index);
            else if (DataSource is IBindingList list && list.AllowRemove)
                list.RemoveAt(index);

            ItemRemoved?.Invoke(this, args);

            return true;
        }
    }
}
