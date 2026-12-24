using System;
using System.Windows.Forms;
using ErikwnkWFUI.Controls;

namespace ErikwnkWFUI
{
    /// <summary>Shorter ways to build a table (any <see cref="System.Windows.Forms.TableLayoutPanel"/>).</summary>
    public static class TableLayoutExtensions
    {
        /// <summary>
        /// Makes the table have exactly these columns, from left to right; the count and the sizes set before are replaced.
        /// <c>table.SetColumns(TableSize.Percent(100), TableSize.Pixels(200), TableSize.Auto);</c>
        /// </summary>
        public static void SetColumns(this System.Windows.Forms.TableLayoutPanel table, params TableSize[] columns)
        {
            Check(table, columns);
            table.SuspendLayout();
            table.ColumnStyles.Clear();
            table.ColumnCount = columns.Length;

            foreach (TableSize column in columns)
                table.ColumnStyles.Add(new ColumnStyle(column.Type, column.Value));

            table.ResumeLayout();
        }

        /// <summary>Like <see cref="SetColumns"/> for the rows, from top to bottom.</summary>
        public static void SetRows(this System.Windows.Forms.TableLayoutPanel table, params TableSize[] rows)
        {
            Check(table, rows);
            table.SuspendLayout();
            table.RowStyles.Clear();
            table.RowCount = rows.Length;

            foreach (TableSize row in rows)
                table.RowStyles.Add(new RowStyle(row.Type, row.Value));

            table.ResumeLayout();
        }

        /// <summary>
        /// Puts a control into the cell at <paramref name="column"/> and <paramref name="row"/> (from 0), over as many
        /// columns and rows as given. It keeps its own margin and docking.
        /// </summary>
        public static void Add(this System.Windows.Forms.TableLayoutPanel table, Control control, int column, int row, int columnSpan = 1, int rowSpan = 1)
        {
            if (table == null)
                throw new ArgumentNullException(nameof(table));

            if (control == null)
                throw new ArgumentNullException(nameof(control));

            if (columnSpan < 1)
                throw new ArgumentOutOfRangeException(nameof(columnSpan));

            if (rowSpan < 1)
                throw new ArgumentOutOfRangeException(nameof(rowSpan));

            table.SuspendLayout();
            table.Controls.Add(control, column, row);
            table.SetColumnSpan(control, columnSpan);
            table.SetRowSpan(control, rowSpan);
            table.ResumeLayout();
        }

        private static void Check(System.Windows.Forms.TableLayoutPanel table, TableSize[] sizes)
        {
            if (table == null)
                throw new ArgumentNullException(nameof(table));

            if (sizes == null || sizes.Length == 0)
                throw new ArgumentException("At least one size is needed.", nameof(sizes));
        }
    }
}
