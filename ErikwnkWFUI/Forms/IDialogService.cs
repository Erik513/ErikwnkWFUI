using System.Windows.Forms;

namespace ErikwnkWFUI.Forms
{
    /// <summary>What <c>UIStyles.Dialogs</c> can show: implemented by <see cref="DialogService"/> and, for tests, <see cref="RecordingDialogService"/>.</summary>
    public interface IDialogService
    {
        /// <summary>A message.</summary>
        void Info(string message, string title, IWin32Window owner);

        /// <summary>A warning.</summary>
        void Warning(string message, string title, IWin32Window owner);

        /// <summary>An error.</summary>
        void Error(string message, string title, IWin32Window owner, string details);

        /// <summary>A yes / no question.</summary>
        bool Confirm(string question, string title, IWin32Window owner);

        /// <summary>A yes / no / cancel question.</summary>
        DialogResult AskYesNoCancel(string question, string title, IWin32Window owner);

        /// <summary>News that needs no answer.</summary>
        void Notify(string message, IWin32Window owner);

        /// <summary>A question for a text; null when cancelled.</summary>
        string Input(string prompt, string title, string text, IWin32Window owner);
    }
}
