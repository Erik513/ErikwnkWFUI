using System;
using System.Windows.Forms;
using ErikwnkWFUI.Forms;

namespace ErikwnkWFUI
{
    public static partial class UIStyles
    {
        /// <summary>
        /// The questions and messages a program asks most often, in one call each. They go through <see cref="Service"/>, which a test can
        /// replace (with a <see cref="RecordingDialogService"/>), so that no window opens.
        /// </summary>
        public static class Dialogs
        {
            private static IDialogService _service = new DialogService();

            /// <summary>Who shows the dialogs; null puts the real one back.</summary>
            public static IDialogService Service
            {
                get { return _service; }
                set { _service = value ?? new DialogService(); }
            }

            /// <summary>A message with an OK button.</summary>
            public static void Info(string message, string title = null, IWin32Window owner = null)
            {
                _service.Info(message, title, owner);
            }

            /// <summary>A warning with an OK button.</summary>
            public static void Warning(string message, string title = null, IWin32Window owner = null)
            {
                _service.Warning(message, title, owner);
            }

            /// <summary>An error with an OK button; <paramref name="details"/> (an exception, say) is behind a button.</summary>
            public static void Error(string message, string title = null, IWin32Window owner = null, string details = null)
            {
                _service.Error(message, title, owner, details);
            }

            /// <summary>A question with Yes and No; true for Yes. Enter and Escape answer No.</summary>
            public static bool Confirm(string question, string title = null, IWin32Window owner = null)
            {
                return _service.Confirm(question, title, owner);
            }

            /// <summary>A question with Yes, No and Cancel. Enter answers No.</summary>
            public static DialogResult AskYesNoCancel(string question, string title = null, IWin32Window owner = null)
            {
                return _service.AskYesNoCancel(question, title, owner);
            }

            /// <summary>News that needs no answer: a toast over a window of the program that is on the screen, a message box when there is none.</summary>
            public static void Notify(string message, IWin32Window owner = null)
            {
                _service.Notify(message, owner);
            }

            /// <summary>Asks for a text; null when it was cancelled.</summary>
            public static string Input(string prompt, string title = null, string text = "", IWin32Window owner = null)
            {
                return _service.Input(prompt, title, text, owner);
            }
        }
    }
}
