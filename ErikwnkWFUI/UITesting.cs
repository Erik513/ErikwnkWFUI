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
