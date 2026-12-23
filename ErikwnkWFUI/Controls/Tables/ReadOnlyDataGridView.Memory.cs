using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using ErikwnkWFUI.Helpers;
using ErikwnkWFUI.Styles;

namespace ErikwnkWFUI.Controls
{
    // The text of an empty grid, and the columns as the user left them.
    public partial class ReadOnlyDataGridView
    {
        private string _emptyText = "";
        private string _rememberColumnsKey;
        private bool _columnsRestored;
        private ColumnMemory _pendingSort;

        /// <summary>A text in the middle of the grid while it has no rows ("No entries"). Empty (the default) shows none.</summary>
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

        /// <summary>
        /// A name under which the widths, the order and the sorting of the columns are kept from one start of the program to the next (one per
        /// table). Set it before the grid is shown; rows that arrive later are sorted by <see cref="RestoreColumns"/>. Null (the default)
        /// keeps nothing.
        /// </summary>
        [DefaultValue(null)]
        [Category("Behavior")]
        public string RememberColumnsKey
        {
            get { return _rememberColumnsKey; }
            set
            {
                _rememberColumnsKey = value;
                _columnsRestored = false;
                RestoreColumnsLater();
            }
        }

        internal bool IsEmpty
        {
            get { return Rows.GetRowCount(DataGridViewElementStates.Visible) - (NewRowIndex >= 0 ? 1 : 0) <= 0; }
        }

        private void DrawEmptyText(Graphics graphics)
        {
            if (_emptyText.Length == 0 || !IsEmpty)
                return;

            int top = ColumnHeadersVisible ? ColumnHeadersHeight : 0;

            if (NewRowIndex >= 0)
                top += Rows[NewRowIndex].Height;

            Rectangle area = new Rectangle(0, top, ClientSize.Width, ClientSize.Height - top);

            TextRenderer.DrawText(graphics, _emptyText, Font, area, UIColors.EnsureContrast(UIColors.TextMuted, BackgroundColor, 4.5),
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.WordBreak | TextFormatFlags.NoPrefix);
        }

        // (After the program has filled the grid: its own code runs before a posted message.)
        private void RestoreColumnsLater()
        {
            if (!string.IsNullOrEmpty(_rememberColumnsKey) && IsHandleCreated)
                BeginInvoke(new MethodInvoker(() =>
                {
                    if (!_columnsRestored && Columns.Count > 0)
                        RestoreColumns();
                }));
        }

        /// <summary>Arranges and sorts the columns as they were saved (see <see cref="RememberColumnsKey"/>).</summary>
        public void RestoreColumns()
        {
            if (string.IsNullOrEmpty(_rememberColumnsKey) || IsDisposed)
                return;

            ColumnMemory memory = ColumnMemory.Load(_rememberColumnsKey);
            _columnsRestored = true;
            _pendingSort = null;

            foreach (ColumnMemory.Column saved in memory.ByPlace())
            {
                DataGridViewColumn column = FindColumn(saved.Id);

                if (column == null)
                    continue;

                column.DisplayIndex = Math.Max(0, Math.Min(saved.Display, Columns.Count - 1));
                column.Width = Math.Max(column.MinimumWidth, Dpi.Scale(this, saved.Width));
            }

            DataGridViewColumn sorted = memory.SortId == null ? null : FindColumn(memory.SortId);

            if (sorted == null || memory.SortOrder == SortOrder.None || !SortingEnabled || sorted.SortMode == DataGridViewColumnSortMode.NotSortable)
                return;

            if (IsEmpty)
            {
                _pendingSort = memory;
                return;
            }

            _sortedColumnIndex = sorted.Index;
            _sortOrder = memory.SortOrder;
            ApplySort(sorted.Index);
        }

        /// <summary>Saves the columns now; the grid does it by itself when it is closed.</summary>
        public void SaveColumns()
        {
            if (string.IsNullOrEmpty(_rememberColumnsKey) || !_columnsRestored || Columns.Count == 0)
                return;

            ColumnMemory memory = new ColumnMemory();

            foreach (DataGridViewColumn column in Columns)
            {
                if (IsSystemColumn(column.Index))
                    continue;

                memory.Columns.Add(new ColumnMemory.Column
                {
                    Id = ColumnId(column),
                    Width = (int)Math.Round(column.Width * 96.0 / Dpi.Scale(this, 96)),
                    Display = column.DisplayIndex
                });
            }

            if (_sortOrder != SortOrder.None && _sortedColumnIndex >= 0 && _sortedColumnIndex < Columns.Count)
            {
                memory.SortId = ColumnId(Columns[_sortedColumnIndex]);
                memory.SortOrder = _sortOrder;
            }
            else if (_pendingSort != null)
            {
                // (There was never anything to sort: the saved sorting stays.)
                memory.SortId = _pendingSort.SortId;
                memory.SortOrder = _pendingSort.SortOrder;
            }

            memory.Save(_rememberColumnsKey);
        }

        private static string ColumnId(DataGridViewColumn column)
        {
            return string.IsNullOrEmpty(column.Name) ? "#" + column.Index : column.Name;
        }

        private DataGridViewColumn FindColumn(string id)
        {
            foreach (DataGridViewColumn column in Columns)
            {
                if (!IsSystemColumn(column.Index) && ColumnId(column) == id)
                    return column;
            }

            return null;
        }

        /// <inheritdoc/>
        protected override void OnRowsAdded(DataGridViewRowsAddedEventArgs e)
        {
            base.OnRowsAdded(e);

            if (_emptyText.Length > 0)
                Invalidate();
        }

        /// <inheritdoc/>
        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);

            if (_emptyText.Length > 0)
                Invalidate();
        }
    }
}
