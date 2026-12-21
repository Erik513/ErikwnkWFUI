using System;
using System.Windows.Forms;
using ErikwnkCore.Updater;
using ErikwnkWFUI.Helpers;

namespace ErikwnkWFUI.Forms
{
    public partial class AppForm
    {
        private Button _updateButton;

        /// <summary>
        /// Puts the "update available" button into the version strip of the window (<see cref="VersionStrip"/>), next to the version text - in the main
        /// window as well as in an options window, whatever the program found out first. A second call replaces the button of the first. The click
        /// asks the user as <see cref="AppUpdater.CreateUpdateAvailableButton(UpdateCheckResult, Version, Form)"/> does.
        /// </summary>
        /// <param name="updater">The updater that made the check (it is asked when the button is clicked).</param>
        /// <param name="result">The result of the check, with a newer version.</param>
        /// <param name="currentVersion">The running version; the entry assembly's version when left out.</param>
        /// <returns>The button, or null when the window has no version strip (see <see cref="FormOptions.ShowVersion"/>).</returns>
        public Button AddUpdateButton(AppUpdater updater, UpdateCheckResult result, Version currentVersion = null)
        {
            if (updater == null)
                throw new ArgumentNullException(nameof(updater));

            if (result == null)
                throw new ArgumentNullException(nameof(result));

            if (VersionStrip == null || IsDisposed)
                return null;

            if (_updateButton != null)
            {
                VersionStrip.Controls.Remove(_updateButton);
                _updateButton.Dispose();
            }

            _updateButton = updater.CreateUpdateAvailableButton(result, currentVersion ?? EntryAssemblyVersion.Get() ?? new Version(1, 0, 0), this);
            VersionStrip.Controls.Add(_updateButton);

            return _updateButton;
        }
    }
}
