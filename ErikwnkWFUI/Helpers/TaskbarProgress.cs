using System;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace ErikwnkWFUI.Helpers
{
    internal enum TaskbarState
    {
        None = 0,
        Indeterminate = 1,
        Normal = 2,
        Error = 4
    }

    // The bar on the program's button in the taskbar.
    internal static class TaskbarProgress
    {
        // (The tests look here instead of at the taskbar.)
        internal static Action<IntPtr, TaskbarState, int> Sink;

        private static ITaskbarList3 _taskbar;
        private static bool _unavailable;

        public static void Set(IntPtr window, TaskbarState state, int percent)
        {
            if (window == IntPtr.Zero)
                return;

            if (Sink != null)
            {
                Sink(window, state, percent);
                return;
            }

            if (_unavailable)
                return;

            try
            {
                if (_taskbar == null)
                {
                    _taskbar = (ITaskbarList3)new TaskbarList();
                    _taskbar.HrInit();
                }

                _taskbar.SetProgressState(window, (int)state);

                if (state == TaskbarState.Normal || state == TaskbarState.Error)
                    _taskbar.SetProgressValue(window, (ulong)percent, 100UL);
            }
            catch (Exception)
            {
                // No taskbar (a service, another shell): the window shows the progress by itself.
                _unavailable = true;
            }
        }

        // The window whose button in the taskbar stands for this one: itself or an owner; else (a dialog without an owner) the program's window.
        public static Form FindTaskbarWindow(Form form)
        {
            for (Form at = form; at != null; at = at.Owner)
            {
                if (at.ShowInTaskbar && at.IsHandleCreated && at.Visible)
                    return at;
            }

            foreach (Form open in Application.OpenForms)
            {
                if (open != form && open.ShowInTaskbar && open.IsHandleCreated && open.Visible && open.Owner == null)
                    return open;
            }

            return null;
        }

        [ComImport, Guid("56FDF344-FD6D-11d0-958A-006097C9A090")]
        private class TaskbarList
        {
        }

        // (The methods in the order of the interface; the ones before those used here have to be declared.)
        [ComImport, Guid("ea1afb91-9e28-4b86-90e9-9e9f8a5eefaf"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
        private interface ITaskbarList3
        {
            void HrInit();
            void AddTab(IntPtr window);
            void DeleteTab(IntPtr window);
            void ActivateTab(IntPtr window);
            void SetActiveAlt(IntPtr window);
            void MarkFullscreenWindow(IntPtr window, [MarshalAs(UnmanagedType.Bool)] bool fullscreen);
            void SetProgressValue(IntPtr window, ulong completed, ulong total);
            void SetProgressState(IntPtr window, int flags);
        }
    }
}
