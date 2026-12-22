using System;
using System.Drawing;
using System.Windows.Forms;
using ErikwnkWFUI.Controls;

namespace ErikwnkWFUI.Forms
{
    public partial class AppForm
    {
        // Wider than any desktop: "the width is free" in a MaximumSize that has to name one.
        private const int NoWidthLimit = short.MaxValue;

        /// <summary>
        /// Makes the window as high as the table needs for the rows that are shown (<see cref="PropertyTable.PreferredHeight"/>), keeping the room
        /// around the table (title bar, buttons, version strip). Call it again after rows were shown or hidden. A window that is maximized or full
        /// screen is left as it is.
        /// </summary>
        /// <param name="table">The table in this window (it should fill its place; its height is what is compared).</param>
        /// <param name="lockHeight">True also makes this height the smallest and the biggest one the user can drag the window to (the width stays free).</param>
        public void FitHeightTo(PropertyTable table, bool lockHeight = false)
        {
            if (table == null)
                throw new ArgumentNullException(nameof(table));

            // A maximized or full screen window is left as it is, its limits too.
            if (WindowState != FormWindowState.Normal)
                return;

            Size minimum = MinimumSize;
            Size maximum = MaximumSize;

            // The limits of an earlier call (or of the program) are lifted first, so that the window can move to the new height. All of the
            // biggest size at once: Windows takes a single 0 in it literally (a window 0 high), not as "no limit".
            if (lockHeight)
            {
                MaximumSize = Size.Empty;
                MinimumSize = new Size(minimum.Width, 0);
            }

            int wanted = Height + table.PreferredHeight - table.Height;
            Height = Math.Max(wanted, MinimumSize.Height);

            if (lockHeight)
            {
                MinimumSize = new Size(minimum.Width, Height);
                MaximumSize = new Size(maximum.Width > 0 ? maximum.Width : NoWidthLimit, Height);
            }
        }
    }
}
