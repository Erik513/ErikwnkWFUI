using System.Linq;
using System.Windows.Forms;
using ErikwnkWFUI.Localization;

namespace ErikwnkWFUI.Forms
{
    /// <summary>The real dialogs: the message box, the input box and the toast of the library.</summary>
    public class DialogService : IDialogService
    {
        /// <inheritdoc/>
        public virtual void Info(string message, string title, IWin32Window owner)
        {
            MessageBox.Show(message, title ?? UIStrings.Get("Dialogs.Info"), MessageBoxButtons.OK, MessageBoxIcon.Info, owner);
        }

        /// <inheritdoc/>
        public virtual void Warning(string message, string title, IWin32Window owner)
        {
            MessageBox.Show(message, title ?? UIStrings.Get("Dialogs.Warning"), MessageBoxButtons.OK, MessageBoxIcon.Warning, owner);
        }

        /// <inheritdoc/>
        public virtual void Error(string message, string title, IWin32Window owner, string details)
        {
            MessageBox.Show(message, title ?? UIStrings.Get("Dialogs.Error"), MessageBoxButtons.OK, MessageBoxIcon.Error, owner, details: details);
        }

        /// <inheritdoc/>
        public virtual bool Confirm(string question, string title, IWin32Window owner)
        {
            return MessageBox.Show(question, title ?? UIStrings.Get("Dialogs.Confirm"), MessageBoxButtons.YesNo, MessageBoxIcon.Question, owner)
                == DialogResult.Yes;
        }

        /// <inheritdoc/>
        public virtual DialogResult AskYesNoCancel(string question, string title, IWin32Window owner)
        {
            return MessageBox.Show(question, title ?? UIStrings.Get("Dialogs.Confirm"), MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question, owner,
                defaultButton: MessageBoxDefault.Button2);
        }

        /// <inheritdoc/>
        public virtual void Notify(string message, IWin32Window owner)
        {
            Form window = FindVisibleWindow(owner);

            if (window != null)
                UIStyles.Toasts.ShowStandard(message, window);
            else
                Info(message, null, owner);
        }

        /// <inheritdoc/>
        public virtual string Input(string prompt, string title, string text, IWin32Window owner)
        {
            return InputBox.Show(prompt, title, text ?? "", owner: owner);
        }

        // The window a toast can stand over: the owner, the active one or any of the program - shown and not minimized.
        internal static Form FindVisibleWindow(IWin32Window owner)
        {
            Form given = owner as Form ?? (owner as Control)?.FindForm();

            if (given != null)
                return CanCarryToast(given) ? given : null;

            if (Form.ActiveForm != null && CanCarryToast(Form.ActiveForm))
                return Form.ActiveForm;

            return Application.OpenForms.Cast<Form>().FirstOrDefault(form => form.ShowInTaskbar && CanCarryToast(form));
        }

        private static bool CanCarryToast(Form form)
        {
            return !form.IsDisposed && form.Visible && form.WindowState != FormWindowState.Minimized;
        }
    }
}
