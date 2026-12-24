using System;
using System.Runtime.InteropServices;

namespace ErikwnkWFUI.Forms
{
    // The shadow of the library's own (a class style) is a rectangle: under a rounded corner it sticks out. A window that Windows rounds gets a
    // shadow of its shape from Windows, so the rectangular one is taken off then.
    public partial class AppForm
    {
        private const int GclStyle = -26;
        private const uint SwpKeepInPlace = 0x0001 | 0x0002 | 0x0004 | 0x0010;
        private const uint SwpHide = 0x0080;
        private const uint SwpShow = 0x0040;

        [DllImport("user32.dll")]
        private static extern int GetClassLong(IntPtr window, int index);

        [DllImport("user32.dll")]
        private static extern int SetClassLong(IntPtr window, int index, int value);

        internal void FollowShadow(bool roundedByWindows)
        {
            if (!_shadow)
                return;

            int style = GetClassLong(Handle, GclStyle);
            int wanted = roundedByWindows ? style & ~ClassStyleDropShadow : style | ClassStyleDropShadow;

            if (wanted == style)
                return;

            SetClassLong(Handle, GclStyle, wanted);

            // (The shadow is made when a window is shown: one that is shown already is hidden and shown again where it is.)
            if (Visible)
            {
                SetWindowPos(Handle, IntPtr.Zero, 0, 0, 0, 0, SwpKeepInPlace | SwpHide);
                SetWindowPos(Handle, IntPtr.Zero, 0, 0, 0, 0, SwpKeepInPlace | SwpShow);
            }
        }
    }
}
