using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using ErikwnkWFUI.Factories;
using ErikwnkWFUI.Forms;
using ErikwnkWFUI.Styles;

namespace ErikwnkWFUI.Controls
{
    /// <summary>What happened to the check box of an item of a <see cref="ListBox"/>.</summary>
    public sealed class ItemCheckedEventArgs : EventArgs
    {
        internal ItemCheckedEventArgs(object item, bool isChecked)
        {
            Item = item;
            IsChecked = isChecked;
        }

        /// <summary>The item.</summary>
        public object Item { get; }

        /// <summary>Whether it is checked now.</summary>
        public bool IsChecked { get; }
    }

    // What the list has beyond the standard one: a text while it is empty, a check box on each item, and a popup about the item under
    // the mouse.
    public partial class ListBox
    {
        private const int CheckBoxSize = 16;
        private const int CheckBoxLeft = 8;

        private const int WM_PAINT = 0x000F;
        private const int WM_PRINTCLIENT = 0x0318;
        private const int LB_ADDSTRING = 0x0180;
        private const int LB_INSERTSTRING = 0x0181;
        private const int LB_DELETESTRING = 0x0182;
        private const int LB_RESETCONTENT = 0x0184;
        private const int LB_GETCOUNT = 0x018B;

        private string _emptyText = "";
        private bool _showCheckBoxes;

        // By the item itself, not by its place: a mark stays with its item when the list is sorted, reordered or filled again.
        private readonly HashSet<object> _checked = new HashSet<object>(new SameObject());

        private Func<UIColorSet> _colors;
        private Func<object, InfoPopupSection[]> _itemPopup;
        private InfoPopupForm _popup;
        private readonly ColorSetHolder _itemPopupColors = new ColorSetHolder();

        // ---- the empty list ----

        /// <summary>A text in the middle of the list while it has no items ("No entries"). Empty (the default) shows none.</summary>
        [DefaultValue("")]
        [Category("Appearance")]
        public string EmptyText
        {
            get { return _emptyText; }
            set
            {
                _emptyText = value ?? "";
                Invalidate();
            }
        }

        // The native list fills its empty room while it paints, so the text goes on top afterwards: on the screen, or into the
        // picture that was asked for.
        private void PaintEmptyList(ref Message m)
        {
            if ((m.Msg != WM_PAINT && m.Msg != WM_PRINTCLIENT) || _emptyText.Length == 0 || !IsHandleCreated || Items.Count > 0)
                return;

            if (m.Msg == WM_PRINTCLIENT)
            {
                using (Graphics graphics = Graphics.FromHdc(m.WParam))
                    DrawEmptyText(graphics);
            }
            else
            {
                using (Graphics graphics = Graphics.FromHwnd(Handle))
                    DrawEmptyText(graphics);
            }
        }

        private void DrawEmptyText(Graphics graphics)
        {
            TextRenderer.DrawText(graphics, _emptyText, Font, ClientRectangle, UIColors.EnsureContrast(UIColors.TextMuted, BackColor, 4.5),
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.WordBreak | TextFormatFlags.NoPrefix);
        }

        // The native list only paints what an item covers: the text has to go, or to come, where the number of items changes.
        private void AfterItemsMessage(int message)
        {
            if (message != LB_ADDSTRING && message != LB_INSERTSTRING && message != LB_DELETESTRING && message != LB_RESETCONTENT)
                return;

            HideItemPopup();
            ItemCountChanged?.Invoke(this, EventArgs.Empty);

            if (_emptyText.Length > 0)
                Invalidate();
        }

        // ---- the number of items ----

        // For a title bar that shows it. (The collection is not yet changed while the native list is told of a removal: once there is
        // a window, its count is the one to ask.)
        internal event EventHandler ItemCountChanged;

        internal int ItemCount
        {
            get { return IsHandleCreated ? (int)Native.NativeMethods.SendMessage(Handle, LB_GETCOUNT, IntPtr.Zero, IntPtr.Zero) : Items.Count; }
        }

        // ---- the check boxes ----

        /// <summary>
        /// A check box in front of each item, clicked with the mouse or toggled with Space (every selected item in a multiple
        /// selection). The mark belongs to the item, not to its place: it stays when the list is reordered, sorted or filled again with
        /// the same objects. Off by default.
        /// </summary>
        [DefaultValue(false)]
        [Category("Behavior")]
        public bool ShowCheckBoxes
        {
            get { return _showCheckBoxes; }
            set
            {
                _showCheckBoxes = value;
                Invalidate();
            }
        }

        /// <summary>Raised when an item is checked or unchecked, by the user or by the program.</summary>
        public event EventHandler<ItemCheckedEventArgs> ItemCheckedChanged;

        /// <summary>The checked items that are in the list, in the order of the list.</summary>
        [Browsable(false)]
        public IReadOnlyList<object> CheckedItems
        {
            get
            {
                var result = new List<object>();

                foreach (object item in Items)
                {
                    if (_checked.Contains(item))
                        result.Add(item);
                }

                return result;
            }
        }

        /// <summary>Whether the item at this place is checked.</summary>
        public bool IsChecked(int index)
        {
            return _checked.Contains(Items[index]);
        }

        /// <summary>Checks or unchecks the item at this place.</summary>
        public void SetChecked(int index, bool value)
        {
            SetItemChecked(Items[index], value);
        }

        /// <summary>Checks every item, or takes every mark away (also of items that are not in the list any more).</summary>
        public void SetAllChecked(bool value)
        {
            var items = new object[Items.Count];
            Items.CopyTo(items, 0);

            foreach (object item in items)
                SetItemChecked(item, value);

            if (!value)
                _checked.Clear();
        }

        private void SetItemChecked(object item, bool value)
        {
            if (value ? !_checked.Add(item) : !_checked.Remove(item))
                return;

            Invalidate();
            ItemCheckedChanged?.Invoke(this, new ItemCheckedEventArgs(item, value));
        }

        // A click or a key of the user: not on a disabled item.
        private bool CanToggle(int index)
        {
            return _showCheckBoxes && index >= 0 && index < Items.Count && _isItemDisabled?.Invoke(Items[index]) != true;
        }

        // Where a click toggles: the box and the room around it, over the height of the item.
        private bool IsOverCheckBox(int index, Point location)
        {
            if (!_showCheckBoxes || index < 0 || index >= Items.Count)
                return false;

            Rectangle item = GetItemRectangle(index);

            return new Rectangle(item.X, item.Y, Px(CheckBoxLeft * 2 + CheckBoxSize), item.Height).Contains(location);
        }

        private int DrawCheckBox(Graphics graphics, Rectangle rect, object item, int textLeft, Color backColor)
        {
            var box = new Rectangle(textLeft, rect.Y + (rect.Height - Px(CheckBoxSize)) / 2, Px(CheckBoxSize), Px(CheckBoxSize));
            bool isChecked = _checked.Contains(item);
            bool enabled = Enabled && _isItemDisabled?.Invoke(item) != true;
            UIColorSet colors = _colors?.Invoke() ?? UIStyles.Colors.Sets.Gray;

            BoxLook.GetFill(colors, backColor, enabled, false, false, out Color fill, out Color mark);
            Color outline = BoxLook.GetBorderColor(colors, backColor, enabled, false, false, isChecked);

            CheckGlyph.Draw(graphics, box, isChecked ? CheckState.Checked : CheckState.Unchecked, outline, fill, mark, Px(96), this.GetCorners());

            return box.Right + Px(ItemIconMargin);
        }

        private void ToggleByKey()
        {
            var indices = new List<int>();

            if (SelectionMode == SelectionMode.One)
                indices.Add(SelectedIndex);
            else
                foreach (int index in SelectedIndices)
                    indices.Add(index);

            indices.RemoveAll(index => !CanToggle(index));

            if (indices.Count == 0)
                return;

            bool value = !IsChecked(indices[0]);

            foreach (int index in indices)
                SetChecked(index, value);
        }

        /// <inheritdoc/>
        protected override void OnKeyDown(KeyEventArgs e)
        {
            HideItemPopup();
            base.OnKeyDown(e);

            if (_showCheckBoxes && !e.Handled && e.KeyCode == Keys.Space && e.Modifiers == Keys.None)
            {
                e.Handled = true;
                e.SuppressKeyPress = true;
                ToggleByKey();
            }
        }

        // Whether a press here is meant for the list itself: its drag handle or its check box (see UIStyles.FileDrag).
        internal bool IsOverOwnPart(int index, Point location)
        {
            return IsOverCheckBox(index, location) || (CanReorder && GetDragHandleRectangle(GetItemRectangle(index)).Contains(location));
        }

        // ---- the popup of an item ----

        /// <summary>
        /// What a popup says about the item under the mouse: <c>list.ItemPopup = item =&gt; new[] { new InfoPopupSection("Title", "Text") };</c>.
        /// It is asked when the popup shows; null or an empty answer shows none. Null (the default) shows no popups.
        /// </summary>
        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Func<object, InfoPopupSection[]> ItemPopup
        {
            get { return _itemPopup; }
            set
            {
                HideItemPopup();
                _itemPopup = value;
            }
        }

        /// <summary>
        /// Whether <see cref="ItemPopup"/> shows also while another program is in front, as <c>InfoPopupForm.ShowAlways</c> does. False by default.
        /// </summary>
        [DefaultValue(false)]
        [Category("Behavior")]
        public bool ItemPopupShowAlways { get; set; }

        /// <summary>
        /// The colors of the popup of <see cref="ItemPopup"/>; null (the default) is the neutral look. <c>UIStyles.Colors.Sets.Primary</c> is the
        /// accent and follows it, as <c>InfoPopups.CreatePrimary</c> does.
        /// </summary>
        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public UIColorSet ItemPopupColors
        {
            get { return _itemPopupColors.Value; }
            set
            {
                UIColorSet accent = UIColors.PrimarySet;

                if (value != null && value.Basic == accent.Basic && value.Hover == accent.Hover && value.Pressed == accent.Pressed)
                    _itemPopupColors.Follow(() => UIColors.PrimarySet);
                else
                    _itemPopupColors.Value = value;
            }
        }

        private void ShowItemPopup(int index)
        {
            HideItemPopup();

            if (_itemPopup == null || _isDragging || index < 0 || index >= Items.Count || !IsHandleCreated)
                return;

            object item = Items[index];
            InfoPopupSection[] sections = _itemPopup(item);

            if (sections == null || sections.Length == 0)
                return;

            if (_popup == null)
                _popup = UIInfoPopupFactory.CreateStandard();

            _popup.ShowAlways = ItemPopupShowAlways;
            _popup.Colors = _itemPopupColors.Value;
            _popup.ShowAtMouseDelayed(this, Cursor.Position, sections);
        }

        private void HideItemPopup()
        {
            if (_popup == null || _popup.IsDisposed)
                return;

            _popup.CancelPendingShow();
            _popup.Hide();
        }

        private sealed class SameObject : IEqualityComparer<object>
        {
            public new bool Equals(object x, object y)
            {
                return ReferenceEquals(x, y);
            }

            public int GetHashCode(object obj)
            {
                return RuntimeHelpers.GetHashCode(obj);
            }
        }
    }
}
