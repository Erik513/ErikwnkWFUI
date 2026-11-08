using System;
using System.Linq;
using System.Windows.Forms;

namespace ErikwnkWFUI.Controls
{
    // What counts as "somewhere else" for a list or grid that deselects when the user clicks elsewhere: a press in a window that is not the
    // owner itself or something that belongs to it (its header, the editor of a cell, its scroll bars), that is one of this application's own
    // windows (not another application's), and that is not a control that takes input or gives a command - a button, a tool bar, a menu bar or its
    // menus, a track bar, a volume control, a switch, a combo box, a text box, a number box, a check box - because a command like "Delete" works on the
    // selection and would find it gone, and the selection that something else in the window works with (the track a player plays, the item an editor
    // beside the list shows) is not to be taken away by a click on the seek bar or into the box of that editor. A click on the empty background, a
    // label or a panel is what deselects.
    internal static class SelectionOutsideClick
    {
        // <paramref name="insideRoot"/>: the control that holds the owner and the parts that belong with it (the title of a titled list); the owner itself
        // when there is none.
        public static bool IsElsewhere(IntPtr window, Control owner, Control insideRoot = null, params IntPtr[] alsoInside)
        {
            if (window == owner.Handle || alsoInside.Contains(window))
                return false;

            Control clicked = Control.FromChildHandle(window);

            if (clicked == null)
            {
                // (A window of another application.)
                return false;
            }

            Control root = insideRoot ?? owner;

            if (clicked == root || root.Contains(clicked))
                return false;

            // (The control that was hit may be a part of one that takes input: the text box inside a number box, the slider inside a volume control.)
            for (Control control = clicked; control != null && !(control is Form); control = control.Parent)
            {
                if (TakesInput(control))
                    return false;
            }

            return true;
        }

        private static bool TakesInput(Control control)
        {
            return control is ButtonBase
                || control is ToolStrip
                || control is TrackBar
                || control is ErikwnkWFUI.Controls.TrackBar
                || control is VolumeControl
                || control is ToggleSwitch
                || control is System.Windows.Forms.ComboBox
                || control is TextBoxBase
                || control is UpDownBase
                || control is DateTimePicker
                || control is MonthCalendar
                || control is ScrollBar;
        }
    }
}