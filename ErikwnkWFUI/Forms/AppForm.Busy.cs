using System;
using System.Linq;
using System.Windows.Forms;
using ErikwnkWFUI.Localization;

namespace ErikwnkWFUI.Forms
{
    public partial class AppForm
    {
        /// <summary>
        /// Says why the program is busy just now ("The playlist is being updated."), or null when it is not; asked each time it matters.
        /// While there is a reason, closing the window shows it and asks "Close anyway?" (No is chosen), and an <see cref="AppUpdater"/> does not
        /// update: it shows the reason instead. Closing is asked about when the user closes the window or the program calls <see cref="Form.Close"/>,
        /// not when Windows shuts down or the application exits. A window that does its own work in <see cref="Form.OnFormClosing"/> calls the base
        /// method first and returns when <c>e.Cancel</c> is set; a handler of <see cref="Form.FormClosing"/> looks at <c>e.Cancel</c> too, since the
        /// event is raised also when the user answered "No".
        /// </summary>
        public Func<string> BusyReason { get; set; }

        private string CurrentBusyReason()
        {
            string reason = BusyReason?.Invoke();

            return string.IsNullOrWhiteSpace(reason) ? null : reason;
        }

        /// <inheritdoc/>
        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            if (!e.Cancel && e.CloseReason == CloseReason.UserClosing && !_closeConfirmed)
            {
                string reason = CurrentBusyReason();

                if (reason != null)
                {
                    DialogResult answer = MessageBox.Show(
                        reason + Environment.NewLine + Environment.NewLine + UIStrings.Get("Busy.CloseAnyway"),
                        Text,
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Warning,
                        Visible ? this : null);

                    e.Cancel = answer != DialogResult.Yes;
                }
            }

            base.OnFormClosing(e);
        }

        // An update ends the whole program: any of its windows that is busy holds it back, not only the one the update was asked from.
        internal static bool HoldsBackUpdate(Form owner)
        {
            var windows = Application.OpenForms.OfType<AppForm>().ToList();

            if (owner is AppForm asking && !windows.Contains(asking))
                windows.Add(asking);

            foreach (AppForm window in windows)
            {
                string reason = window.CurrentBusyReason();

                if (reason == null)
                    continue;

                Form over = owner != null && !owner.IsDisposed ? owner : window;

                MessageBox.Show(
                    reason + Environment.NewLine + Environment.NewLine + UIStrings.Get("Busy.UpdateLater"),
                    window.Text,
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Info,
                    over.Visible ? over : null);

                return true;
            }

            return false;
        }
    }
}
