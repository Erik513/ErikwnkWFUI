using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Windows.Forms;
using ErikwnkWFUI.Helpers;

namespace ErikwnkWFUI.Controls
{
    // The columns as the user left them.
    public partial class ListView
    {
        private string _rememberColumnsKey;
        private bool _columnsRestored;
        private ColumnMemory _pendingSort;

        /// <summary>
        /// A name under which the widths, the order and the sorting of the columns are kept from one start of the program to the next (one per
        /// list). Set it before the list is shown; items that arrive later are sorted by <see cref="RestoreColumns"/>. Null (the default)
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

        // (After the program has filled the list: its own code runs before a posted message.)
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
                ColumnHeader column = FindColumn(saved.Id);

                if (column == null)
                    continue;

                column.DisplayIndex = Math.Max(0, Math.Min(saved.Display, Columns.Count - 1));
                column.Width = Px(saved.Width);
            }

            ColumnHeader sorted = memory.SortId == null ? null : FindColumn(memory.SortId);

            if (sorted == null || memory.SortOrder == SortOrder.None || !IsColumnSortable(sorted.Index))
                return;

            if (Items.Count == 0)
            {
                _pendingSort = memory;
                return;
            }

            if (_sortedColumnIndex < 0)
                _originalOrder = new List<ListViewItem>(Items.Cast<ListViewItem>());

            _sortedColumnIndex = sorted.Index;
            _sortOrder = memory.SortOrder;
            ApplySort(sorted.Index);
        }

        /// <summary>Saves the columns now; the list does it by itself when it is closed.</summary>
        public void SaveColumns()
        {
            if (string.IsNullOrEmpty(_rememberColumnsKey) || !_columnsRestored || Columns.Count == 0)
                return;

            ColumnMemory memory = new ColumnMemory();

            foreach (ColumnHeader column in Columns)
            {
                memory.Columns.Add(new ColumnMemory.Column
                {
                    Id = ColumnId(column),
                    Width = (int)Math.Round(column.Width * 96.0 / Px(96)),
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

        private static string ColumnId(ColumnHeader column)
        {
            return string.IsNullOrEmpty(column.Name) ? "#" + column.Index : column.Name;
        }

        private ColumnHeader FindColumn(string id)
        {
            return Columns.Cast<ColumnHeader>().FirstOrDefault(column => ColumnId(column) == id);
        }
    }
}
