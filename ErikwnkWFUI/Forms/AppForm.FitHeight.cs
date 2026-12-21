using System;
using System.Drawing;
using System.Windows.Forms;
using ErikwnkWFUI.Controls;

namespace ErikwnkWFUI.Forms
{
    public partial class AppForm
    {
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

            if (WindowState == FormWindowState.Normal)
            {
                // The limits of an earlier call are lifted first, so that the window can move to the new height.
                if (lockHeight)
                {
                    MinimumSize = new Size(MinimumSize.Width, 0);
                    MaximumSize = new Size(MaximumSize.Width, 0);
                }

                int wanted = Height + table.PreferredHeight - table.Height;
                Height = Math.Max(wanted, MinimumSize.Height);
            }

            if (lockHeight)
            {
                MinimumSize = new Size(MinimumSize.Width, Height);
                MaximumSize = new Size(MaximumSize.Width, Height);
            }
        }
    }
}
