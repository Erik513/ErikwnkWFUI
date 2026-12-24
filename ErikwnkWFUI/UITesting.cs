using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.Windows.Forms;

namespace ErikwnkWFUI
{
    /// <summary>
    /// Helpers for looking at windows and controls without showing them: for a test that wants a picture, a check by an assistant, a screenshot
    /// for a document. Nothing is shown on the screen, nothing takes the focus and no message loop runs (so the <c>Shown</c> event of a window,
    /// which is posted, and what it starts do not run).
    /// </summary>
    /// <remarks>
    /// The picture is made with <see cref="Control.DrawToBitmap"/>, which asks the window to print itself (<c>WM_PRINT</c>): the controls of the
    /// library answer it. The picture comes from the way a control paints itself when it is printed - a control that paints a little
    /// differently on the screen (a scroll bar of a standard text box, for example, is not in a print) looks as it does in that print.
    /// </remarks>
    public static class UITesting
    {
        /// <summary>
        /// A picture of <paramref name="control"/> as it looks now: its handle is made and it is laid out when that has not happened yet; a window
        /// that is not shown is not shown by this (it is printed as it is, with its themed title bar). The window of a form keeps its size; for a
        /// control that has none the size it has is used.
        /// </summary>
        public static Bitmap Render(Control control)
        {
            if (control == null)
                throw new ArgumentNullException(nameof(control));

            if (!control.IsHandleCreated)
                control.CreateControl();

            // (A control that was never shown has not been laid out: the printed picture would show every child where it was made.)
            control.PerformLayout();

            // A window that is not shown prints as an empty one: it is made visible for the moment of the print - far off the screen, without
            // being activated, with no message handled - and hidden again.
            Form form = control as Form;
            bool showForPrint = form != null && !form.Visible && form.TopLevel;

            if (showForPrint)
                ShowOffScreen(form);

            try
            {
                int width = Math.Max(1, control.Width);
                int height = Math.Max(1, control.Height);
                Bitmap picture = new Bitmap(width, height, PixelFormat.Format32bppArgb);

                try
                {
                    control.DrawToBitmap(picture, new Rectangle(0, 0, width, height));

                    using (Graphics graphics = Graphics.FromImage(picture))
                        PaintOverlapsAsOnScreen(control, graphics, ScreenLocation(control), new Rectangle(0, 0, width, height));
                }
                catch
                {
                    picture.Dispose();

                    throw;
                }

                return picture;
            }
            finally
            {
                if (showForPrint)
                    ShowWindow(form.Handle, SW_HIDE);
            }
        }

        // DrawToBitmap paints the children of a control from the front one to the back one, so of two that overlap the hidden one ends up on
        // top. Those that overlap a neighbor are painted again, from the back to the front.
        private static void PaintOverlapsAsOnScreen(Control parent, Graphics graphics, Point pictureOrigin, Rectangle clip)
        {
            if (parent.Controls.Count == 0 || !parent.IsHandleCreated)
                return;

            Rectangle client = parent.RectangleToScreen(parent.ClientRectangle);
            client.Offset(-pictureOrigin.X, -pictureOrigin.Y);
            clip = Rectangle.Intersect(clip, client);

            if (clip.IsEmpty)
                return;

            for (int i = parent.Controls.Count - 1; i >= 0; i--)
            {
                Control child = parent.Controls[i];

                if (!IsShownInParent(child) || child.Width <= 0 || child.Height <= 0)
                    continue;

                Point location = ScreenLocation(child);
                location.Offset(-pictureOrigin.X, -pictureOrigin.Y);

                if (OverlapsNeighbor(parent, child))
                {
                    using (Bitmap picture = new Bitmap(child.Width, child.Height, PixelFormat.Format32bppArgb))
                    {
                        child.DrawToBitmap(picture, new Rectangle(0, 0, child.Width, child.Height));

                        using (Graphics own = Graphics.FromImage(picture))
                            PaintOverlapsAsOnScreen(child, own, ScreenLocation(child), new Rectangle(0, 0, child.Width, child.Height));

                        graphics.SetClip(clip);
                        graphics.DrawImageUnscaled(picture, location);
                        graphics.ResetClip();
                    }
                }
                else
                {
                    PaintOverlapsAsOnScreen(child, graphics, pictureOrigin, clip);
                }
            }
        }

        private static bool OverlapsNeighbor(Control parent, Control child)
        {
            foreach (Control other in parent.Controls)
            {
                if (other != child && IsShownInParent(other) && other.Bounds.IntersectsWith(child.Bounds))
                    return true;
            }

            return false;
        }

        // Where the window of the control is on the screen.
        private static Point ScreenLocation(Control control)
        {
            return control.Parent == null ? control.Location : control.Parent.PointToScreen(control.Location);
        }

        // Its own visible state: Control.Visible is false as well when only a parent is not shown.
        private static bool IsShownInParent(Control control)
        {
            return control.IsHandleCreated && (GetWindowLong(control.Handle, GWL_STYLE) & WS_VISIBLE) != 0;
        }

        private static void ShowOffScreen(Form form)
        {
            // (Not Form.Show: that activates the window, which takes the focus of whoever works. The window is only made visible to the system.)
            SetWindowPos(form.Handle, IntPtr.Zero, -20000, -20000, 0, 0, SWP_NOSIZE | SWP_NOZORDER | SWP_NOACTIVATE);
            ShowWindow(form.Handle, SW_SHOWNOACTIVATE);
        }

        private const int SW_HIDE = 0;
        private const int SW_SHOWNOACTIVATE = 4;
        private const int SWP_NOSIZE = 0x0001;
        private const int SWP_NOZORDER = 0x0004;
        private const int SWP_NOACTIVATE = 0x0010;
        private const int GWL_STYLE = -16;
        private const int WS_VISIBLE = 0x10000000;

        [System.Runtime.InteropServices.DllImport("user32.dll")]
        private static extern int GetWindowLong(IntPtr handle, int index);

        [System.Runtime.InteropServices.DllImport("user32.dll")]
        private static extern bool ShowWindow(IntPtr handle, int command);

        [System.Runtime.InteropServices.DllImport("user32.dll")]
        private static extern bool SetWindowPos(IntPtr handle, IntPtr insertAfter, int x, int y, int width, int height, int flags);

        /// <summary>Saves <see cref="Render(Control)"/> as a PNG file at <paramref name="path"/> (the folder is made when it is not there).</summary>
        public static void Render(Control control, string path)
        {
            if (string.IsNullOrEmpty(path))
                throw new ArgumentException("A path is needed.", nameof(path));

            string folder = System.IO.Path.GetDirectoryName(System.IO.Path.GetFullPath(path));

            if (!string.IsNullOrEmpty(folder))
                System.IO.Directory.CreateDirectory(folder);

            using (Bitmap picture = Render(control))
                picture.Save(path, ImageFormat.Png);
        }
    }
}
