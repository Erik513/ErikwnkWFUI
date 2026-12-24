using System;
using System.Drawing;
using System.Windows.Forms;
using ErikwnkWFUI.Helpers;

namespace ErikwnkWFUI.Factories
{
    internal static partial class UIFlowLayoutPanelFactory
    {
        // A table of one row: the button at the left, the room between, the buttons at the right, each column as wide as its button.
        public static TableLayoutPanel CreateButtonRow(Control[] right, Control left)
        {
            if (right == null)
                throw new ArgumentNullException(nameof(right));

            TableLayoutPanel row = new TableLayoutPanel
            {
                Dock = DockStyle.Bottom,
                BackColor = Color.Transparent,
                Margin = new Padding(0),
                RowCount = 1,
                ColumnCount = right.Length + 2
            };

            row.Padding = new Padding(Dpi.Scale(row, 12), Dpi.Scale(row, 8), Dpi.Scale(row, 12), Dpi.Scale(row, 8));
            row.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            row.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            row.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));

            if (left != null)
            {
                left.Margin = new Padding(0);

                // (Docked to fill: a hint, say, that takes all the room left of the buttons.)
                if (left.Dock == DockStyle.Fill)
                {
                    row.ColumnStyles[0] = new ColumnStyle(SizeType.Percent, 100);
                    row.ColumnStyles[1] = new ColumnStyle(SizeType.Absolute, 0);
                }
                else
                {
                    left.Anchor = AnchorStyles.Left;
                }

                row.Controls.Add(left, 0, 0);
            }

            int height = left?.Height ?? 0;

            for (int i = 0; i < right.Length; i++)
            {
                Control button = right[i];
                row.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
                button.Anchor = AnchorStyles.Right;
                button.Margin = new Padding(Dpi.Scale(row, 8), 0, 0, 0);
                row.Controls.Add(button, i + 2, 0);
                height = Math.Max(height, button.Height);
            }

            row.Height = Math.Max(height, Dpi.Scale(row, 30)) + row.Padding.Vertical;

            return row;
        }
    }
}
