using System;
using System.Windows.Forms;

namespace ErikwnkWFUI.Helpers
{
    /// <summary>
    /// Doing something on the thread of a window from another thread (a timer, a download, an event of a library), without the
    /// <c>if (InvokeRequired) { BeginInvoke(...); return; }</c> every time - and without the exception when the window is already gone. A control
    /// that has no window handle yet cannot tell its thread (WinForms says no invoke is required): the action runs at once, on the calling thread.
    /// </summary>
    public static class ControlThreading
    {
        /// <summary>
        /// Runs the action on the thread of the control and waits for it: at once where the call already is on that thread. Nothing happens (false)
        /// when the control is disposed - there is nobody to run it. An exception of the action reaches the caller.
        /// </summary>
        /// <returns>Whether the action was run.</returns>
        public static bool InvokeIfRequired(this Control control, Action action)
        {
            if (control == null)
                throw new ArgumentNullException(nameof(control));

            if (action == null)
                throw new ArgumentNullException(nameof(action));

            if (control.IsDisposed)
                return false;

            if (!control.InvokeRequired)
            {
                action();

                return true;
            }

            if (!control.IsHandleCreated)
                return false;

            try
            {
                control.Invoke(action);

                return true;
            }
            catch (ObjectDisposedException)
            {
                return false;
            }
            catch (InvalidOperationException) when (control.IsDisposed || !control.IsHandleCreated)
            {
                // The window closed while the call was on its way.
                return false;
            }
        }

        /// <summary>
        /// Runs the action on the thread of the control without waiting: at once where the call already is on that thread, else it is posted. A control
        /// that is disposed does nothing (false).
        /// </summary>
        /// <returns>Whether the action was run or is on its way.</returns>
        public static bool BeginInvokeIfRequired(this Control control, Action action)
        {
            if (control == null)
                throw new ArgumentNullException(nameof(control));

            if (action == null)
                throw new ArgumentNullException(nameof(action));

            if (control.IsDisposed)
                return false;

            if (!control.InvokeRequired)
            {
                action();

                return true;
            }

            if (!control.IsHandleCreated)
            {
                EventHandler onCreated = null;
                onCreated = (sender, e) =>
                {
                    control.HandleCreated -= onCreated;
                    control.BeginInvokeIfRequired(action);
                };
                control.HandleCreated += onCreated;

                return true;
            }

            try
            {
                control.BeginInvoke(action);

                return true;
            }
            catch (ObjectDisposedException)
            {
                return false;
            }
            catch (InvalidOperationException) when (control.IsDisposed || !control.IsHandleCreated)
            {
                return false;
            }
        }
    }
}
