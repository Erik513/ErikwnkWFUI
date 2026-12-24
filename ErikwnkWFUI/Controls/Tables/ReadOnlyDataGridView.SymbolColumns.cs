using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using ErikwnkWFUI.Styles;

namespace ErikwnkWFUI.Controls
{
    // Columns with a symbol that does something for its row.
    public partial class ReadOnlyDataGridView
    {
        private const int SymbolColumnWidth = 40;
        private const float SymbolScale = 1.2f;   // a symbol next to text reads better a little larger

        // The fonts of the symbols (many are in a font of their own), shared by all grids: there are only a few.
        private static readonly Dictionary<string, Font> SymbolFonts = new Dictionary<string, Font>();

        private sealed class SymbolAction
        {
            public DataGridViewColumn Column;
            public string Symbol;
            public string Tooltip;
            public Action<DataGridViewRow> OnClick;
            public Func<DataGridViewRow, bool> IsEnabled;
        }

        private readonly List<SymbolAction> _symbolActions = new List<SymbolAction>();

        /// <summary>
        /// Adds a narrow column at the right with a symbol in every row; a click on it (or Space / Enter) calls <paramref name="onClick"/> with
        /// the row, whose <c>DataBoundItem</c> is the item of it. It is a column of the library's own: not sorted, moved, resized or pasted into.
        /// <c>grid.AddSymbolColumn(UIStyles.Symbols.Folder, "Open folder", row => Open(row.DataBoundItem));</c>
        /// </summary>
        /// <param name="symbol">The symbol, one of <c>UIStyles.Symbols</c> or any text of one character.</param>
        /// <param name="tooltip">Says what it does.</param>
        /// <param name="onClick">What it does.</param>
        /// <param name="isEnabled">For which rows it can be pressed (the others show it faded); all when left out. Asked while painting: keep it quick.</param>
        /// <returns>The column, to hide or remove it.</returns>
        public DataGridViewColumn AddSymbolColumn(
            string symbol, string tooltip, Action<DataGridViewRow> onClick, Func<DataGridViewRow, bool> isEnabled = null)
        {
            if (string.IsNullOrEmpty(symbol))
                throw new ArgumentNullException(nameof(symbol));

            if (onClick == null)
                throw new ArgumentNullException(nameof(onClick));

            var column = new DataGridViewTextBoxColumn
            {
                Name = "__symbol" + Guid.NewGuid().ToString("N"),
                HeaderText = "",
                ReadOnly = true,
                Resizable = DataGridViewTriState.False,
                SortMode = DataGridViewColumnSortMode.NotSortable,
                AutoSizeMode = DataGridViewAutoSizeColumnMode.None,
                Width = SymbolColumnWidth,
                MinimumWidth = SymbolColumnWidth
            };

            column.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            column.HeaderCell.ToolTipText = tooltip;

            // (Known before it is added: the grid treats it as its own as it comes in.)
            _symbolActions.Add(new SymbolAction { Column = column, Symbol = symbol, Tooltip = tooltip, OnClick = onClick, IsEnabled = isEnabled });
            Columns.Add(column);
            SetColumnReorderable(column.Index, false);
            SetColumnResizable(column.Index, false);

            return column;
        }

        private SymbolAction GetSymbolAction(int columnIndex)
        {
            if (columnIndex < 0 || columnIndex >= Columns.Count || _symbolActions.Count == 0)
                return null;

            DataGridViewColumn column = Columns[columnIndex];

            return _symbolActions.Find(action => action.Column == column);
        }

        // Behind the other columns, in the order they were added (the delete column of an editable grid goes behind them).
        private void PinSymbolColumns()
        {
            foreach (SymbolAction action in _symbolActions)
            {
                if (action.Column.DataGridView == this)
                    action.Column.DisplayIndex = Columns.Count - 1;
            }
        }

        private bool CanPress(SymbolAction action, int rowIndex)
        {
            return Enabled && rowIndex >= 0 && rowIndex < Rows.Count && !IsPlaceholderRowIndex(rowIndex)
                && (action.IsEnabled == null || action.IsEnabled(Rows[rowIndex]));
        }

        private bool Press(int columnIndex, int rowIndex)
        {
            SymbolAction action = GetSymbolAction(columnIndex);

            if (action == null || !CanPress(action, rowIndex))
                return false;

            DataGridViewRow row = Rows[rowIndex];

            // Deferred, like the delete column: the action may remove the row, and the click handling of its cell is still on the call stack.
            if (IsHandleCreated)
                BeginInvoke(new Action(() => { if (row.DataGridView == this) action.OnClick(row); }));
            else
                action.OnClick(row);

            return true;
        }

        /// <inheritdoc/>
        protected override void OnCellClick(DataGridViewCellEventArgs e)
        {
            base.OnCellClick(e);
            Press(e.ColumnIndex, e.RowIndex);
        }

        private void FormatSymbolCell(DataGridViewCellFormattingEventArgs e)
        {
            SymbolAction action = GetSymbolAction(e.ColumnIndex);

            if (action == null || e.RowIndex < 0)
                return;

            e.CellStyle.SelectionBackColor = e.CellStyle.BackColor;

            if (IsPlaceholderRowIndex(e.RowIndex))
                return;

            e.CellStyle.Font = SymbolFont(action.Symbol);
            e.Value = action.Symbol;
            e.FormattingApplied = true;

            Color fore = e.CellStyle.ForeColor.IsEmpty ? ForeColor : e.CellStyle.ForeColor;

            if (!CanPress(action, e.RowIndex))
                fore = UIColors.BlendToward(fore, e.CellStyle.BackColor, 0.65);

            e.CellStyle.ForeColor = fore;
            e.CellStyle.SelectionForeColor = fore;
        }

        private Font SymbolFont(string symbol)
        {
            string family = UIStyles.Symbols.GetFontName(symbol);
            float points = Font.SizeInPoints * SymbolScale * UIStyles.Symbols.GetSizeFactor(symbol);
            string key = family + "|" + points.ToString("0.0");
            Font font;

            if (!SymbolFonts.TryGetValue(key, out font))
                SymbolFonts[key] = font = new Font(family, points);

            return font;
        }

        /// <inheritdoc/>
        protected override void OnCellMouseEnter(DataGridViewCellEventArgs e)
        {
            base.OnCellMouseEnter(e);

            SymbolAction action = GetSymbolAction(e.ColumnIndex);

            if (action == null || e.RowIndex < 0 || IsPlaceholderRowIndex(e.RowIndex))
                return;

            Rows[e.RowIndex].Cells[e.ColumnIndex].ToolTipText = action.Tooltip;
            Cursor = CanPress(action, e.RowIndex) ? Cursors.Hand : Cursors.Default;
        }

        /// <inheritdoc/>
        protected override void OnCellMouseLeave(DataGridViewCellEventArgs e)
        {
            base.OnCellMouseLeave(e);

            if (GetSymbolAction(e.ColumnIndex) != null)
                Cursor = Cursors.Default;
        }
    }
}
