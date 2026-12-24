using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using ErikwnkWFUI.Helpers;

namespace ErikwnkWFUI
{
    public static partial class UIStyles
    {
        /// <summary>
        /// Lets the user drag the files of a list into the Explorer or another program. The program says which file belongs to an
        /// entry and, where it wants, under which name it arrives (a copy in the temporary folder is made for that, at the start
        /// of the drag; it is removed when the program ends). Call <c>Enable</c> once per list. Entries without an existing
        /// file are left out; the entry that is pressed goes with the rest of the selection.
        /// </summary>
        public static class FileDrag
        {
            /// <summary>Files out of a list view: the selected items are dragged.</summary>
            /// <param name="list">The list.</param>
            /// <param name="path">The full path of the file of an item; null for none.</param>
            /// <param name="name">The name the file arrives under; its own without one. The extension of the file is added where it is missing.</param>
            public static void Enable(System.Windows.Forms.ListView list, Func<ListViewItem, string> path, Func<ListViewItem, string> name = null)
            {
                Check(list, path);

                list.ItemDrag += (sender, e) =>
                {
                    if (e.Button != MouseButtons.Left || !(e.Item is ListViewItem pressed))
                        return;

                    List<ListViewItem> selected = list.SelectedIndices.Cast<int>().Select(index => list.Items[index]).ToList();
                    IEnumerable<ListViewItem> items = selected.Contains(pressed) ? selected : new List<ListViewItem> { pressed };

                    FileDragSupport.Drag(list, items, path, name);
                };
            }

            /// <summary>Files out of a list box. A list that can be reordered keeps its handle for that, and check boxes are not dragged by.</summary>
            /// <param name="list">The list; for a <c>TitledListBox</c> its <c>InnerListBox</c>.</param>
            /// <param name="path">The full path of the file of an item; null for none.</param>
            /// <param name="name">The name the file arrives under; its own without one.</param>
            public static void Enable(System.Windows.Forms.ListBox list, Func<object, string> path, Func<object, string> name = null)
            {
                Check(list, path);

                Watch(
                    list,
                    point =>
                    {
                        int index = list.IndexFromPoint(point);

                        return index < 0 || (list is Controls.ListBox own && own.IsOverOwnPart(index, point)) ? null : list.Items[index];
                    },
                    pressed => list.SelectedItems.Contains(pressed) ? list.SelectedItems.Cast<object>().ToList() : new List<object> { pressed },
                    items => FileDragSupport.Drag(list, items, path, name));
            }

            /// <summary>Files out of a table: the rows are dragged by their cells.</summary>
            /// <param name="grid">The table.</param>
            /// <param name="path">The full path of the file of a row; null for none.</param>
            /// <param name="name">The name the file arrives under; its own without one.</param>
            public static void Enable(System.Windows.Forms.DataGridView grid, Func<DataGridViewRow, string> path, Func<DataGridViewRow, string> name = null)
            {
                Check(grid, path);

                Watch(
                    grid,
                    point =>
                    {
                        DataGridView.HitTestInfo hit = grid.HitTest(point.X, point.Y);

                        return hit.Type == DataGridViewHitTestType.Cell && !grid.Rows[hit.RowIndex].IsNewRow && !grid.IsCurrentCellInEditMode
                            ? grid.Rows[hit.RowIndex]
                            : null;
                    },
                    pressed =>
                    {
                        List<DataGridViewRow> rows = grid.SelectedRows.Cast<DataGridViewRow>()
                            .Concat(grid.SelectedCells.Cast<DataGridViewCell>().Select(cell => grid.Rows[cell.RowIndex]))
                            .Distinct()
                            .OrderBy(row => row.Index)
                            .ToList();

                        return rows.Contains(pressed) ? rows : new List<DataGridViewRow> { pressed };
                    },
                    items => FileDragSupport.Drag(grid, items, path, name));
            }

            private static void Check(Control list, Delegate path)
            {
                if (list == null)
                    throw new ArgumentNullException(nameof(list));

                if (path == null)
                    throw new ArgumentNullException(nameof(path));
            }

            // A drag begins where the left button went down on an entry and the mouse has moved on.
            private static void Watch<T>(Control control, Func<Point, T> entryAt, Func<T, List<T>> withSelection, Action<List<T>> drag)
                where T : class
            {
                T pressed = null;
                Point start = Point.Empty;

                control.MouseDown += (sender, e) =>
                {
                    pressed = e.Button == MouseButtons.Left ? entryAt(e.Location) : null;
                    start = e.Location;
                };

                control.MouseUp += (sender, e) => pressed = null;

                control.MouseMove += (sender, e) =>
                {
                    if (pressed == null || e.Button != MouseButtons.Left)
                        return;

                    Size threshold = SystemInformation.DragSize;

                    if (Math.Abs(e.X - start.X) < threshold.Width && Math.Abs(e.Y - start.Y) < threshold.Height)
                        return;

                    T entry = pressed;
                    pressed = null;
                    drag(withSelection(entry));
                };
            }
        }
    }
}
