using System.Collections.Generic;
using System.Windows.Forms;

namespace ErikwnkWFUI.Forms
{
    /// <summary>
    /// A stand-in for tests (<c>UIStyles.Dialogs.Service = new RecordingDialogService();</c>): opens nothing, notes what would have been shown
    /// in <see cref="Shown"/> and answers with what was set.
    /// </summary>
    public class RecordingDialogService : IDialogService
    {
        /// <summary>One line per dialog: the kind, a colon and the text ("Confirm: Delete it?").</summary>
        public List<string> Shown { get; } = new List<string>();

        /// <summary>The answer of <c>Confirm</c>; false (No) unless set.</summary>
        public bool ConfirmAnswer { get; set; }

        /// <summary>The answer of <c>AskYesNoCancel</c>; No unless set.</summary>
        public DialogResult YesNoCancelAnswer { get; set; } = DialogResult.No;

        /// <summary>The answer of <c>Input</c>; null (cancelled) unless set.</summary>
        public string InputAnswer { get; set; }

        /// <inheritdoc/>
        public void Info(string message, string title, IWin32Window owner)
        {
            Shown.Add("Info: " + message);
        }

        /// <inheritdoc/>
        public void Warning(string message, string title, IWin32Window owner)
        {
            Shown.Add("Warning: " + message);
        }

        /// <inheritdoc/>
        public void Error(string message, string title, IWin32Window owner, string details)
        {
            Shown.Add("Error: " + message);
        }

        /// <inheritdoc/>
        public bool Confirm(string question, string title, IWin32Window owner)
        {
            Shown.Add("Confirm: " + question);

            return ConfirmAnswer;
        }

        /// <inheritdoc/>
        public DialogResult AskYesNoCancel(string question, string title, IWin32Window owner)
        {
            Shown.Add("AskYesNoCancel: " + question);

            return YesNoCancelAnswer;
        }

        /// <inheritdoc/>
        public void Notify(string message, IWin32Window owner)
        {
            Shown.Add("Notify: " + message);
        }

        /// <inheritdoc/>
        public string Input(string prompt, string title, string text, IWin32Window owner)
        {
            Shown.Add("Input: " + prompt);

            return InputAnswer;
        }
    }
}
