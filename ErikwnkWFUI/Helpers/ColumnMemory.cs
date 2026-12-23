using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace ErikwnkWFUI.Helpers
{
    // What the user arranged in a table: the width and place of every column and the sorting. Kept as text, one line per column.
    internal sealed class ColumnMemory
    {
        private const string Extension = ".columns.txt";

        public struct Column
        {
            public string Id;
            public int Width;   // at 96 dpi
            public int Display;
        }

        public readonly List<Column> Columns = new List<Column>();
        public string SortId;
        public SortOrder SortOrder = SortOrder.None;

        public static ColumnMemory Load(string key)
        {
            ColumnMemory memory = new ColumnMemory();

            foreach (string line in WindowPlacementStore.LoadText(key, Extension).Split('\n'))
            {
                string[] parts = line.TrimEnd('\r').Split('\t');
                int width, display;
                SortOrder order;

                if (parts.Length == 4 && parts[0] == "c"
                    && int.TryParse(parts[2], NumberStyles.Integer, CultureInfo.InvariantCulture, out width)
                    && int.TryParse(parts[3], NumberStyles.Integer, CultureInfo.InvariantCulture, out display))
                {
                    memory.Columns.Add(new Column { Id = parts[1], Width = width, Display = display });
                }
                else if (parts.Length == 3 && parts[0] == "s" && Enum.TryParse(parts[2], out order))
                {
                    memory.SortId = parts[1];
                    memory.SortOrder = order;
                }
            }

            return memory;
        }

        public void Save(string key)
        {
            StringBuilder text = new StringBuilder();

            foreach (Column column in Columns)
                text.AppendFormat(CultureInfo.InvariantCulture, "c\t{0}\t{1}\t{2}\n", column.Id, column.Width, column.Display);

            if (SortId != null && SortOrder != SortOrder.None)
                text.AppendFormat("s\t{0}\t{1}\n", SortId, SortOrder);

            WindowPlacementStore.SaveText(key, Extension, text.ToString());
        }

        // The saved columns that still exist, the leftmost first (so that setting their places one by one comes out right).
        public IEnumerable<Column> ByPlace()
        {
            return Columns.OrderBy(column => column.Display);
        }
    }
}
