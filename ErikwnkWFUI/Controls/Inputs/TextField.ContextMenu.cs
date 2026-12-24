using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using ErikwnkWFUI.Factories;
using ErikwnkWFUI.Localization;

namespace ErikwnkWFUI.Controls
{
    // The right-click menu of the box: the standard edit menu of Windows does not follow the theme, so the box shows its own (Undo, Cut, Copy,
    // Paste, Select all) in the theme and in the language of the library. A menu the program set (ContextMenuStrip) is left alone.
    public partial class TextField
    {
        private const int WM_CONTEXTMENU = 0x007B;

        private ContextMenuStrip _editMenu;
        private ToolStripMenuItem _undoItem;
        private ToolStripMenuItem _cutItem;
        private ToolStripMenuItem _copyItem;
        private ToolStripMenuItem _pasteItem;
        private ToolStripMenuItem _selectAllItem;

        /// <summary>
        /// Whether a right click shows the menu of the library (Undo, Cut, Copy, Paste, Select all - in the theme, in the language of the
        /// application) instead of the plain one of Windows. On by default. A read-only box has Copy and Select all only; a box for a
        /// password never offers Cut or Copy. A <see cref="Control.ContextMenuStrip"/> of your own always wins.
        /// </summary>
        [DefaultValue(true)]
        [Category("Behavior")]
        public bool ThemedContextMenu { get; set; } = true;

        // The message goes to the base when the program has a menu of its own or the box does not use ours.
        private bool HandleContextMenuMessage(ref Message m)
        {
            if (m.Msg != WM_CONTEXTMENU || !ThemedContextMenu || ContextMenuStrip != null || !ShortcutsEnabled)
                return false;

            // (lParam is -1 when the menu key or Shift+F10 opened it: then the menu is at the caret.)
            long position = m.LParam.ToInt64();
            Point screen;

            if (position == -1)
                screen = PointToScreen(new Point(Math.Max(0, GetCaretX()), Height / 2));
            else
                screen = new Point((short)(position & 0xFFFF), (short)((position >> 16) & 0xFFFF));

            ShowEditMenu(screen);

            return true;
        }

        private int GetCaretX()
        {
            Point pos = GetPositionFromCharIndex(Math.Min(SelectionStart, Math.Max(0, TextLength - 1)));

            return pos.X;
        }

        internal ContextMenuStrip EditMenu
        {
            get
            {
                if (_editMenu == null)
                    BuildEditMenu();

                return _editMenu;
            }
        }

        private void ShowEditMenu(Point screen)
        {
            Focus();
            EditMenu.Show(screen);
        }

        private void BuildEditMenu()
        {
            // (No item has an image: the room for one on the left would stay empty.)
            _editMenu = UIContextMenuStripFactory.CreatePrimary();
            _editMenu.ShowImageMargin = false;

            _undoItem = new ToolStripMenuItem(string.Empty, null, (sender, e) => Undo()) { ShortcutKeyDisplayString = "Ctrl+Z" };
            _cutItem = new ToolStripMenuItem(string.Empty, null, (sender, e) => Cut()) { ShortcutKeyDisplayString = "Ctrl+X" };
            _copyItem = new ToolStripMenuItem(string.Empty, null, (sender, e) => Copy()) { ShortcutKeyDisplayString = "Ctrl+C" };
            _pasteItem = new ToolStripMenuItem(string.Empty, null, (sender, e) => Paste()) { ShortcutKeyDisplayString = "Ctrl+V" };
            _selectAllItem = new ToolStripMenuItem(string.Empty, null, (sender, e) => SelectAll()) { ShortcutKeyDisplayString = "Ctrl+A" };

            _editMenu.Items.Add(_undoItem);
            _editMenu.Items.Add(new ToolStripSeparator());
            _editMenu.Items.Add(_cutItem);
            _editMenu.Items.Add(_copyItem);
            _editMenu.Items.Add(_pasteItem);
            _editMenu.Items.Add(new ToolStripSeparator());
            _editMenu.Items.Add(_selectAllItem);

            _editMenu.Opening += (sender, e) => UpdateEditMenu();
        }

        // The texts (in the language of the moment) and what is possible now.
        internal void UpdateEditMenu()
        {
            ContextMenuStrip menu = EditMenu;
            bool editable = !ReadOnly;
            bool secret = UseSystemPasswordChar || PasswordChar != '\0';
            bool selected = SelectionLength > 0;

            _undoItem.Text = UIStrings.Get("TextField.Undo");
            _cutItem.Text = UIStrings.Get("TextField.Cut");
            _copyItem.Text = UIStrings.Get("TextField.Copy");
            _pasteItem.Text = UIStrings.Get("TextField.Paste");
            _selectAllItem.Text = UIStrings.Get("TextField.SelectAll");

            // (A read-only box keeps only what does not change the text.)
            _undoItem.Available = editable;
            _cutItem.Available = editable;
            _pasteItem.Available = editable;
            menu.Items[1].Available = editable;
            menu.Items[5].Available = editable;

            _undoItem.Enabled = editable && CanUndo;
            _cutItem.Enabled = editable && selected && !secret;
            _copyItem.Enabled = selected && !secret;
            _pasteItem.Enabled = editable && Clipboard.ContainsText();
            _selectAllItem.Enabled = TextLength > 0;
        }

        private void DisposeEditMenu()
        {
            if (_editMenu != null)
            {
                _editMenu.Dispose();
                _editMenu = null;
            }
        }
    }
}
