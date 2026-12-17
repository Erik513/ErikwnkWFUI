using System;
using System.Threading;
using System.Windows.Forms;
using ErikwnkCore;
using ErikwnkWFUI.Localization;

namespace ErikwnkWFUI
{
    public static partial class UIStyles
    {
        /// <summary>What happens to an exception nobody has caught.</summary>
        public static class Errors
        {
            private static bool _isAttached;
            private static int _isShowing;
            private static Action _beforeShow;

            /// <summary>
            /// Writes every unhandled exception - of the windows' thread and of others - to the <see cref="ErikwnkCore.ErrorLog"/> and tells the user in a
            /// themed box, never a box on top of another one. Call it at the start of <c>Main</c>, before the first window: after an error on the
            /// windows' thread the program then goes on.
            /// </summary>
            /// <param name="beforeShow">Run before the box is shown, for example to leave a full screen or stop a timer.</param>
            public static void HandleUnhandled(Action beforeShow = null)
            {
                _beforeShow = beforeShow;

                if (_isAttached)
                    return;

                _isAttached = true;

                try
                {
                    System.Windows.Forms.Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
                }
                catch (InvalidOperationException)
                {
                    // A window exists already: the mode stays what it was (by default the exceptions come here as well).
                }

                System.Windows.Forms.Application.ThreadException += (sender, e) => Handle("Unhandled exception (window)", e.Exception);
                AppDomain.CurrentDomain.UnhandledException += (sender, e) => Handle("Unhandled exception", e.ExceptionObject as Exception);
            }

            // The box itself; a test puts its own in place.
            internal static Action<string> Show = message =>
                ErikwnkWFUI.Forms.MessageBox.Show(message, null, ErikwnkWFUI.Forms.MessageBoxButtons.OK, ErikwnkWFUI.Forms.MessageBoxIcon.Error);

            internal static void Handle(string context, Exception error)
            {
                ErrorLog.Write(context, error);

                // (Further errors while the box is open - a timer that fails again and again - are only written down.)
                if (Interlocked.Exchange(ref _isShowing, 1) == 1)
                    return;

                try
                {
                    _beforeShow?.Invoke();
                    Show(string.Format(UIStrings.Get("Errors.Unexpected"), error?.Message, ErrorLog.FilePath));
                }
                catch (Exception second)
                {
                    ErrorLog.Write("Showing the error failed", second);
                }
                finally
                {
                    Interlocked.Exchange(ref _isShowing, 0);
                }
            }
        }
    }
}
