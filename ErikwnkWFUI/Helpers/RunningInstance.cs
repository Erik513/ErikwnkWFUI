using System;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace ErikwnkWFUI.Helpers
{
    // Brings a window of this program, or of another instance of it, in front of the user.
    internal static class RunningInstance
    {
        private const int Restore = 9;

        [DllImport("user32.dll")]
        private static extern bool ShowWindow(IntPtr handle, int command);

        [DllImport("user32.dll")]
        private static extern bool SetForegroundWindow(IntPtr handle);

        [DllImport("user32.dll")]
        private static extern bool IsIconic(IntPtr handle);

        public static void BringForward(Form form)
        {
            if (!form.Visible)
                form.Show();

            if (form.WindowState == FormWindowState.Minimized)
                ShowWindow(form.Handle, Restore);

            form.Activate();
        }

        public static bool BringOtherForward()
        {
            using (Process current = Process.GetCurrentProcess())
            {
                foreach (Process process in Process.GetProcessesByName(current.ProcessName))
                {
                    using (process)
                    {
                        if (process.Id == current.Id || process.SessionId != current.SessionId || process.MainWindowHandle == IntPtr.Zero)
                            continue;

                        if (IsIconic(process.MainWindowHandle))
                            ShowWindow(process.MainWindowHandle, Restore);

                        return SetForegroundWindow(process.MainWindowHandle);
                    }
                }
            }

            return false;
        }
    }
}
