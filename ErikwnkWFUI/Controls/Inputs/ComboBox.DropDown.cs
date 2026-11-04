using System;
using System.ComponentModel;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using ErikwnkWFUI.Native;

namespace ErikwnkWFUI.Controls
{
    /// <summary>Where the list of a <see cref="ComboBox"/> opens.</summary>
    public enum DropDownDirection
    {
        /// <summary>Below the box (as the system does).</summary>
        Down,

        /// <summary>Above the box; below it when there is no room above.</summary>
        Up,

        /// <summary>Below the box, and above it when the list would not fit below (inside the window of the program, and the screen); below again when there is no room above either.</summary>
        Auto
    }

    // Where the list opens (a box at the bottom of a window) and whether it slides open.
    public partial class ComboBox
    {
        private const uint SPI_GETCOMBOBOXANIMATION = 0x1004;
        private const uint SPI_SETCOMBOBOXANIMATION = 0x1005;

        private DropDownDirection _dropDownDirection = DropDownDirection.Down;
        private bool _dropDownAnimation = true;
        private bool _animationSwitchedOff;
        private bool _listOpening;

        /// <summary>
        /// Where the list opens: <see cref="DropDownDirection.Down"/> (the default, as the system does), <see cref="DropDownDirection.Up"/>, or
        /// <see cref="DropDownDirection.Auto"/>: below the box, above it when the list would not fit below inside the window of the program (and the
        /// screen) - for a box at the bottom of a window. A list that opens upwards does not slide (the slide of the system always goes down).
        /// </summary>
        [DefaultValue(DropDownDirection.Down)]
        [Category("Behavior")]
        public DropDownDirection DropDownDirection
        {
            get { return _dropDownDirection; }
            set { _dropDownDirection = value; }
        }

        /// <summary>
        /// Whether the list slides open (true by default: the setting of the system for the animation of a list). False opens it at once. Only for
        /// this box: the setting of the system is put aside while its list opens and put back at once (in memory only; the setting in the Windows
        /// settings is not touched).
        /// </summary>
        [DefaultValue(true)]
        [Category("Behavior")]
        public bool DropDownAnimation
        {
            get { return _dropDownAnimation; }
            set { _dropDownAnimation = value; }
        }

        // Where the list goes: the system puts it below the box; this tells whether it goes above, from the room there is. The limits are the
        // part of the screen and of the window of the program that the list may be in (screen coordinates).
        internal static bool ShouldOpenUp(DropDownDirection direction, Rectangle box, int listHeight, Rectangle limits)
        {
            if (direction == DropDownDirection.Down || listHeight <= 0)
                return false;

            bool fitsBelow = box.Bottom + listHeight <= limits.Bottom;
            bool fitsAbove = box.Top - listHeight >= limits.Top;

            if (direction == DropDownDirection.Up)
                return fitsAbove;

            return !fitsBelow && fitsAbove;
        }

        // The part of the screen and of the window that the list may be in.
        private Rectangle GetListLimits()
        {
            Rectangle limits = Screen.FromControl(this).WorkingArea;
            Form form = FindForm();

            // (A window that is not on the screen as a whole - or a maximized one - has the screen as its limit; a smaller one keeps the list inside.)
            if (form != null && form.IsHandleCreated)
                limits = Rectangle.Intersect(limits, form.RectangleToScreen(form.ClientRectangle));

            return limits;
        }

        // The system is about to place the list (WM_WINDOWPOSCHANGING of its window): above the box when it is to go there.
        private void PlaceList(IntPtr windowPosPointer, IntPtr listHandle)
        {
            if (!_listOpening || _dropDownDirection == DropDownDirection.Down)
                return;

            NativeWindowPos position = (NativeWindowPos)Marshal.PtrToStructure(windowPosPointer, typeof(NativeWindowPos));
            int height = position.cy;
            NativeRect current;

            if (height <= 0 && NativeMethods.GetWindowRect(listHandle, out current))
                height = current.Bottom - current.Top;

            Point origin = PointToScreen(Point.Empty);
            Rectangle box = new Rectangle(origin, Size);

            if (!ShouldOpenUp(_dropDownDirection, box, height, GetListLimits()))
                return;

            // Both coordinates are set: when the system does not move the window (SWP_NOMOVE) the values in the structure are not a position at all.
            position.x = box.Left;
            position.y = box.Top - height;
            position.flags &= ~NativeMethods.SWP_NOMOVE;

            Marshal.StructureToPtr(position, windowPosPointer, false);
        }

        // What the list will be high, as far as it is known before the system places it.
        private int GetExpectedListHeight()
        {
            int rows = Math.Min(Items.Count, MaxDropDownItems);

            return Math.Min(DropDownHeight, rows * ItemHeight + 2);
        }

        // The list opens: the animation of the system is put aside when this box does not want it (or the list goes up, which the slide cannot do).
        private void BeginListOpening()
        {
            _listOpening = true;

            bool up = _dropDownDirection != DropDownDirection.Down
                && ShouldOpenUp(_dropDownDirection == DropDownDirection.Up ? DropDownDirection.Up : DropDownDirection.Auto,
                    new Rectangle(PointToScreen(Point.Empty), Size), GetExpectedListHeight(), GetListLimits());

            if (_dropDownAnimation && !up)
                return;

            bool on = false;

            if (!SystemParametersInfoGet(SPI_GETCOMBOBOXANIMATION, 0, ref on, 0) || !on)
                return;

            _animationSwitchedOff = SystemParametersInfoSet(SPI_SETCOMBOBOXANIMATION, 0, IntPtr.Zero, 0);
        }

        // The list is closed (or the box goes): the setting of the system is as it was.
        private void EndListOpening()
        {
            _listOpening = false;

            if (!_animationSwitchedOff)
                return;

            SystemParametersInfoSet(SPI_SETCOMBOBOXANIMATION, 0, new IntPtr(1), 0);
            _animationSwitchedOff = false;
        }

        [DllImport("user32.dll", EntryPoint = "SystemParametersInfoW")]
        private static extern bool SystemParametersInfoGet(uint action, uint parameter, ref bool value, uint winIni);

        [DllImport("user32.dll", EntryPoint = "SystemParametersInfoW")]
        private static extern bool SystemParametersInfoSet(uint action, uint parameter, IntPtr value, uint winIni);
    }
}
