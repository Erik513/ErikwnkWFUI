using System;
using System.Drawing;
using System.Windows.Forms;
using ErikwnkWFUI.Native;
using ErikwnkWFUI.Styles;
using static ErikwnkWFUI.Native.NativeMethods;

namespace ErikwnkWFUI.Controls
{
    // The frame of the list: a thin line around the list, so that it is seen against the window also where its rows have the color of the
    // window (the light theme). It is the border of the window of the list (BorderStyle.FixedSingle, the default), painted over after the system
    // has painted its own; BorderStyle.None leaves the list without a frame (the list inside a TitledListBox, which frames the title too).
    public partial class ListBox
    {
        // Follows the theme until it is set: a quiet frame, only just seen against the surface the list stands on, in every variant (a frame in the
        // color of a set or of the accent would be very striking around a whole list). The surface is asked for again each time.
        private readonly ThemeColor _borderColor = new ThemeColor(() => UIColors.GetQuietFrameColor(UIColors.BackgroundMedium));

        // The surface behind the list; for the list inside a TitledListBox the one behind that control (it paints the frame itself).
        private Color GetFrameSurface()
        {
            Control surface = Parent is TitledListBox ? Parent.Parent : Parent;

            return surface != null ? ErikwnkWFUI.Helpers.SurfaceColor.Of(surface) : UIColors.BackgroundMedium;
        }

        /// <summary>
        /// The color of the frame (<see cref="System.Windows.Forms.ListBox.BorderStyle"/> <c>FixedSingle</c>, the default). Left alone it is a quiet
        /// gray line, just seen against the surface the list stands on, in every variant, also for a list made with a color set or <c>CreatePrimary</c>; set it
        /// for a frame in another color (<c>UIStyles.Colors.Sets.Green.Hover</c>, say). <c>BorderStyle = None</c> takes the frame away.
        /// </summary>
        public Color BorderColor
        {
            get { return _borderColor.Value; }
            set
            {
                _borderColor.Set(value);
                RedrawFrame();
            }
        }

        private bool ShouldSerializeBorderColor()
        {
            return _borderColor.IsSet;
        }

        private void ResetBorderColor()
        {
            _borderColor.Reset();
            RedrawFrame();
        }

        internal void RedrawFrame()
        {
            if (IsHandleCreated)
                RedrawWindow(Handle, IntPtr.Zero, IntPtr.Zero, RDW_FRAME | RDW_INVALIDATE);
        }

        // After the system has painted the frame (on the screen: WM_NCPAINT; into a picture, a print or a screenshot of the window: WM_PRINT with the
        // non-client part): the line in the color of the list.
        private void PaintBorder()
        {
            if (BorderStyle != BorderStyle.FixedSingle || !IsHandleCreated)
                return;

            IntPtr hdc = GetWindowDC(Handle);

            if (hdc == IntPtr.Zero)
                return;

            try
            {
                PaintBorder(hdc);
            }
            finally
            {
                ReleaseDC(Handle, hdc);
            }
        }

        private void PaintBorder(IntPtr hdc)
        {
            using (Graphics graphics = Graphics.FromHdc(hdc))
            using (Pen pen = new Pen(BorderColor))
            {
                // (The size of the window, not Width / Height: while it is resized the frame is asked for before those have the new size.)
                NativeRect window;

                if (GetWindowRect(Handle, out window))
                    graphics.DrawRectangle(pen, 0, 0, window.Right - window.Left - 1, window.Bottom - window.Top - 1);
            }
        }

        private void PaintBorderOfPrint(Message m)
        {
            if (BorderStyle == BorderStyle.FixedSingle && ((long)m.LParam & PRF_NONCLIENT) != 0 && m.WParam != IntPtr.Zero)
                PaintBorder(m.WParam);
        }
    }
}