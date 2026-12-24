using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using ErikwnkWFUI.Styles;

namespace ErikwnkWFUI.Controls
{
    // Column widths that fit the header and the widest text.
    public partial class ReadOnlyDataGridView
    {
        private const int FitRoom = 12;

        private sealed class Fit
        {
            public string[] Texts;
            public bool WaitsForRows;
        }

        private readonly Dictionary<DataGridViewColumn, Fit> _fits = new Dictionary<DataGridViewColumn, Fit>();

        /// <summary>
        /// Makes the column as wide as its header (with room for the sort arrow) and the widest of the <paramref name="texts"/>, or of the cells it
        /// has when none are given. The width then stays (the user can still drag it); it is measured again when the font changes, not with
        /// new data. <c>grid.FitColumn(timeColumn, "00:00:00", "Running");</c>
        /// </summary>
        /// <param name="column">A column of this grid.</param>
        /// <param name="texts">The longest texts the column can show; none to measure its cells.</param>
        public void FitColumn(DataGridViewColumn column, params string[] texts)
        {
            if (column == null)
                throw new ArgumentNullException(nameof(column));

            if (column.DataGridView != this)
                throw new ArgumentException("The column is not one of this grid.", nameof(column));

            var fit = new Fit { Texts = texts ?? new string[0] };
            _fits[column] = fit;
            ApplyFit(column, fit);
        }

        private void ApplyFit(DataGridViewColumn column, Fit fit)
        {
            if (column.DataGridView != this)
                return;

            Font headerFont = column.HeaderCell.InheritedStyle?.Font ?? ColumnHeadersDefaultCellStyle.Font ?? Font;
            int width = TextWidth(column.HeaderText, headerFont) + (column.HeaderCell.InheritedStyle?.Padding.Horizontal ?? 0);

            if (column.SortMode != DataGridViewColumnSortMode.NotSortable)
                width += TextWidth(UIStyles.Symbols.TriangleDown, headerFont);

            Font cellFont = column.DefaultCellStyle.Font ?? DefaultCellStyle.Font ?? Font;
            int padding = column.DefaultCellStyle.Padding.Horizontal + DefaultCellStyle.Padding.Horizontal;

            foreach (string text in fit.Texts)
                width = Math.Max(width, TextWidth(text, cellFont) + padding);

            fit.WaitsForRows = false;

            if (fit.Texts.Length == 0)
            {
                fit.WaitsForRows = true;

                foreach (DataGridViewRow row in Rows)
                {
                    if (IsPlaceholderRowIndex(row.Index))
                        continue;

                    fit.WaitsForRows = false;
                    width = Math.Max(width, TextWidth(Convert.ToString(row.Cells[column.Index].FormattedValue), cellFont) + padding);
                }
            }

            column.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
            column.Width = Math.Max(column.MinimumWidth, width + FitRoom);
        }

        private static int TextWidth(string text, Font font)
        {
            return string.IsNullOrEmpty(text) ? 0 : TextRenderer.MeasureText(text, font, Size.Empty, TextFormatFlags.NoPrefix).Width;
        }

        // All of them again (another font), or only those that had no rows to measure yet.
        private void RefitColumns(bool onlyWaiting)
        {
            foreach (KeyValuePair<DataGridViewColumn, Fit> pair in new List<KeyValuePair<DataGridViewColumn, Fit>>(_fits))
            {
                if (!onlyWaiting || pair.Value.WaitsForRows)
                    ApplyFit(pair.Key, pair.Value);
            }
        }
    }
}
