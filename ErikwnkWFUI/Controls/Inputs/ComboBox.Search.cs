using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace ErikwnkWFUI.Controls
{
    // Search as you type: a list of the library's own below the box with the entries that contain the typed text. The focus stays in the box.
    public partial class ComboBox
    {
        private bool _searchAsYouType;
        private bool _listOnly;
        private bool _typed;
        private object _committed;
        private SearchListForm _search;
        private Form _searchOwner;

        /// <summary>
        /// Typing shows the entries that contain the typed text anywhere. In the editable style the text stays free (also one that is in no entry);
        /// a drop-down list gets a text field for the search but still takes only its entries - anything else goes back to the last choice when the
        /// box is left. Off by default.
        /// </summary>
        [DefaultValue(false)]
        [Category("Behavior")]
        public bool SearchAsYouType
        {
            get { return _searchAsYouType; }
            set
            {
                if (value == _searchAsYouType)
                    return;

                _searchAsYouType = value;

                if (value)
                {
                    if (AutoCompleteMode != AutoCompleteMode.None)
                        AutoCompleteMode = AutoCompleteMode.None;

                    _committed = SelectedItem;

                    if (DropDownStyle == ComboBoxStyle.DropDownList)
                    {
                        int selected = SelectedIndex;
                        _listOnly = true;
                        DropDownStyle = ComboBoxStyle.DropDown;
                        SelectedIndex = selected;
                    }
                }
                else
                {
                    CloseSearch();

                    if (_listOnly)
                    {
                        _listOnly = false;
                        DropDownStyle = ComboBoxStyle.DropDownList;
                    }
                }
            }
        }

        internal bool IsSearchOpen
        {
            get { return _search != null && _search.Visible; }
        }

        // The entries (their places) that contain the text.
        internal List<int> FindMatches(string text)
        {
            List<int> matches = new List<int>();

            for (int i = 0; i < Items.Count; i++)
            {
                if (string.IsNullOrEmpty(text) || GetItemText(Items[i]).IndexOf(text, StringComparison.CurrentCultureIgnoreCase) >= 0)
                    matches.Add(i);
            }

            return matches;
        }

        /// <inheritdoc/>
        protected override void OnTextUpdate(EventArgs e)
        {
            base.OnTextUpdate(e);

            if (!_searchAsYouType)
                return;

            _typed = true;
            ShowSearch(Text);
        }

        private void ShowSearch(string text)
        {
            List<int> matches = FindMatches(text);

            if (matches.Count == 0 || !IsHandleCreated || !Visible)
            {
                CloseSearch();
                return;
            }

            if (_search == null)
                _search = new SearchListForm(this);

            _search.ShowMatches(matches, _listOnly);

            int rows = Math.Min(matches.Count, Math.Max(1, MaxDropDownItems));
            Rectangle box = RectangleToScreen(ClientRectangle);
            Size size = new Size(Math.Max(Width, DropDownWidth), rows * ItemHeight + 2);
            Rectangle screen = Screen.FromControl(this).WorkingArea;
            int top = box.Bottom + size.Height <= screen.Bottom ? box.Bottom : box.Top - size.Height;

            _search.Bounds = new Rectangle(box.Left, top, size.Width, size.Height);

            if (!_search.Visible)
            {
                _searchOwner = FindForm();

                if (_searchOwner != null)
                {
                    _searchOwner.Move += CloseSearchOnWindowChange;
                    _searchOwner.Resize += CloseSearchOnWindowChange;
                    _searchOwner.Deactivate += CloseSearchOnWindowChange;
                }

                _search.Show(_searchOwner);
                _search.Bounds = new Rectangle(box.Left, top, size.Width, size.Height);
            }
        }

        private void CloseSearchOnWindowChange(object sender, EventArgs e)
        {
            CloseSearch();
        }

        private void CloseSearch()
        {
            if (_searchOwner != null)
            {
                _searchOwner.Move -= CloseSearchOnWindowChange;
                _searchOwner.Resize -= CloseSearchOnWindowChange;
                _searchOwner.Deactivate -= CloseSearchOnWindowChange;
                _searchOwner = null;
            }

            _search?.Hide();
        }

        // An entry was chosen from the found ones.
        internal void PickFound(int index)
        {
            CloseSearch();

            if (index < 0 || index >= Items.Count)
                return;

            _typed = false;
            SelectedIndex = index;
            Text = GetItemText(Items[index]);
            _committed = Items[index];
            SelectionStart = Text.Length;
            OnSelectionChangeCommitted(EventArgs.Empty);
        }

        // Typing ends: a text that is an entry chooses it; a list that takes only entries goes back to the last choice otherwise.
        internal void EndTyping()
        {
            CloseSearch();

            if (!_typed)
                return;

            _typed = false;
            int exact = FindStringExact(Text);

            if (exact >= 0)
            {
                SelectedIndex = exact;
            }
            else if (_listOnly)
            {
                int known = _committed == null ? -1 : Items.IndexOf(_committed);

                if (SelectedIndex != known)
                    SelectedIndex = known;

                Text = known < 0 ? "" : GetItemText(Items[known]);
            }
        }

        private void RememberChoice()
        {
            if (!_searchAsYouType)
                return;

            if (SelectedIndex >= 0)
                _committed = SelectedItem;
            else if (!_typed)
                _committed = null;
        }

        /// <inheritdoc/>
        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (IsSearchOpen)
            {
                switch (keyData)
                {
                    case Keys.Down:
                        _search.MoveHighlight(1);
                        return true;

                    case Keys.Up:
                        _search.MoveHighlight(-1);
                        return true;

                    case Keys.Enter:
                        if (_search.HighlightedItem >= 0)
                            PickFound(_search.HighlightedItem);
                        else
                            EndTyping();

                        return true;

                    case Keys.Escape:
                        _typed = _typed && _listOnly;
                        EndTyping();
                        return true;
                }
            }

            return base.ProcessCmdKey(ref msg, keyData);
        }

        // The list of the found entries: a window that never takes the focus.
        private sealed class SearchListForm : Form, ILibraryDropDown
        {
            private readonly ComboBox _owner;
            private readonly FoundList _list;

            public SearchListForm(ComboBox owner)
            {
                _owner = owner;
                FormBorderStyle = FormBorderStyle.None;
                ShowInTaskbar = false;
                StartPosition = FormStartPosition.Manual;
                Padding = new Padding(1);
                _list = new FoundList(owner) { Dock = DockStyle.Fill };
                Controls.Add(_list);
            }

            protected override bool ShowWithoutActivation
            {
                get { return true; }
            }

            protected override CreateParams CreateParams
            {
                get
                {
                    CreateParams cp = base.CreateParams;
                    cp.ExStyle |= 0x08000000 | 0x00000080; // no activation, not in Alt+Tab

                    return cp;
                }
            }

            public int HighlightedItem
            {
                get { return _list.SelectedIndex < 0 ? -1 : (int)_list.Items[_list.SelectedIndex]; }
            }

            public void ShowMatches(List<int> matches, bool highlightFirst)
            {
                BackColor = _owner.ListBorderColor;
                _list.BackColor = InputField.Background;
                _list.Font = _owner.Font;
                _list.ItemHeight = _owner.ItemHeight;
                _list.BeginUpdate();
                _list.Items.Clear();

                foreach (int match in matches)
                    _list.Items.Add(match);

                _list.SelectedIndex = highlightFirst ? 0 : -1;
                _list.EndUpdate();
            }

            public void MoveHighlight(int by)
            {
                if (_list.Items.Count > 0)
                    _list.SelectedIndex = Math.Max(0, Math.Min(_list.Items.Count - 1, _list.SelectedIndex + by));
            }
        }

        // Its items are places in the box's list. The mouse is handled here: the native list would take the focus on a press.
        private sealed class FoundList : System.Windows.Forms.ListBox
        {
            private readonly ComboBox _owner;

            public FoundList(ComboBox owner)
            {
                _owner = owner;
                BorderStyle = BorderStyle.None;
                DrawMode = DrawMode.OwnerDrawFixed;
                IntegralHeight = false;
            }

            protected override void OnHandleCreated(EventArgs e)
            {
                base.OnHandleCreated(e);

                if (Helpers.NativeControlTheme.IsDark)
                    Helpers.NativeControlTheme.ApplyToScrollBars(Handle);
            }

            protected override void OnDrawItem(DrawItemEventArgs e)
            {
                if (e.Index < 0 || e.Index >= Items.Count)
                    return;

                int item = (int)Items[e.Index];
                bool selected = (e.State & DrawItemState.Selected) != 0;

                if (item < _owner.Items.Count)
                    _owner.PaintRow(e.Graphics, e.Bounds, _owner.Items[item], selected, false);
            }

            protected override void OnMouseMove(MouseEventArgs e)
            {
                base.OnMouseMove(e);

                int at = IndexFromPoint(e.Location);

                if (at >= 0 && at < Items.Count && at != SelectedIndex)
                    SelectedIndex = at;
            }

            protected override void WndProc(ref Message m)
            {
                const int WmMouseActivate = 0x0021, MaNoActivate = 3, WmLeftDown = 0x0201, WmLeftUp = 0x0202, WmLeftDouble = 0x0203;

                if (m.Msg == WmMouseActivate)
                {
                    m.Result = (IntPtr)MaNoActivate;
                    return;
                }

                if (m.Msg == WmLeftDown || m.Msg == WmLeftDouble || m.Msg == WmRightButtonDown)
                    return;

                if (m.Msg == WmLeftUp || m.Msg == WmRightButtonUp)
                {
                    long at = (long)m.LParam;
                    int row = IndexFromPoint(new Point((short)(at & 0xFFFF), (short)((at >> 16) & 0xFFFF)));

                    if (row >= 0 && row < Items.Count)
                    {
                        if (m.Msg == WmLeftUp)
                            _owner.PickFound((int)Items[row]);
                        else if (_owner.AllowRemoveItems)
                            _owner.ShowRemoveMenu((int)Items[row], Cursor.Position, false);
                    }

                    return;
                }

                base.WndProc(ref m);
            }
        }
    }

    // A window of its own that belongs to a box: a click in it is not a click somewhere else (see FocusReleaseWatcher).
    internal interface ILibraryDropDown
    {
    }
}
