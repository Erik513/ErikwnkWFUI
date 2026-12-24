using System;
using System.Windows.Forms;
using ErikwnkWFUI.Helpers;

namespace ErikwnkWFUI
{
    public static partial class UIStyles
    {
        /// <summary>A measure of a 96 dpi screen in the pixels of the screen <paramref name="control"/> is on - for a control or a layout of the program's own.</summary>
        public static int Scale(Control control, int pixelsAt96)
        {
            if (control == null)
                throw new ArgumentNullException(nameof(control));

            return Dpi.Scale(control, pixelsAt96);
        }
    }
}
