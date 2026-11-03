using System;
using System.IO;
using System.Threading;
using ErikwnkWFUI.Helpers;
using ErikwnkWFUI.Localization;
using ErikwnkWFUI.Styles;

namespace ErikwnkWFUI
{
    public static partial class UIStyles
    {
        // The file once RememberAppearance was called (null: the program keeps the appearance itself).
        private static string _appearancePath;

        // The folder of the file; the seam of the tests (null: the default one).
        internal static string AppearanceDirectory;

        // How long after the last change the appearance is written (a change often comes in several steps; the seam of the tests).
        internal static int AutoSaveDelay = 500;

        private static readonly object AutoSaveLock = new object();
        private static bool _autoSave;
        private static bool _autoSaveHooked;
        private static bool _autoSavePending;
        private static int _autoSaveHolds;
        private static Timer _autoSaveTimer;

        /// <summary>
        /// The one line for a program that has no settings of its own for it: the theme, accent color and language the user chose are loaded and
        /// applied now (call it at startup, before the first window is made) and kept in <c>%AppData%\ErikwnkWFUI\&lt;program&gt;\appearance.json</c>.
        /// With <paramref name="autoSave"/> (the default) every later change of the theme, the accent color or the language is written by itself,
        /// a moment after the last one and at the latest when the program ends - except while an <see cref="ErikwnkWFUI.Forms.OptionsForm"/> is
        /// open with its Save and Cancel buttons, because it takes back what was only tried: it writes when the user saves. Without it only
        /// the Save of an options window and <see cref="SaveAppearance"/> write. A program that keeps its settings itself uses
        /// <see cref="UIAppearance"/> and does not call this. Returns whether something was loaded.
        /// </summary>
        /// <param name="autoSave">Whether a change is written by itself (true by default).</param>
        public static bool RememberAppearance(bool autoSave = true)
        {
            string program = EntryAssemblyName.Get();
            string folder = AppearanceDirectory ?? Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "ErikwnkWFUI", program);

            _appearancePath = Path.Combine(folder, "appearance.json");

            UIAppearance appearance = UIAppearance.Load(_appearancePath);

            if (appearance != null)
                appearance.Apply();

            // (After the loading: what the file says is no change to write back.)
            SetAutoSave(autoSave);

            return appearance != null;
        }

        /// <summary>Stops <see cref="RememberAppearance"/>: nothing is written any more (the file stays).</summary>
        public static void ForgetAppearance()
        {
            _appearancePath = null;
            SetAutoSave(false);
        }

        /// <summary>Writes the appearance that is applied now to the file of <see cref="RememberAppearance"/>; false when it is not used or the file cannot be written.</summary>
        public static bool SaveAppearance()
        {
            lock (AutoSaveLock)
            {
                _autoSavePending = false;
            }

            return _appearancePath != null && UIAppearance.Capture().Save(_appearancePath);
        }

        // An options window with Save and Cancel is open: what is changed is only tried, so nothing is written until it ends. A change that
        // happened meanwhile is written then - unless the window has put the old state back (a cancel), then there is nothing to write.
        internal static void HoldAutoSave()
        {
            lock (AutoSaveLock)
            {
                _autoSaveHolds++;
            }
        }

        internal static void ReleaseAutoSave(bool discardPending = false)
        {
            lock (AutoSaveLock)
            {
                if (_autoSaveHolds > 0)
                    _autoSaveHolds--;

                if (discardPending)
                    _autoSavePending = false;

                if (_autoSaveHolds == 0 && _autoSavePending)
                    StartAutoSaveTimer();
            }
        }

        // Writes now what is waiting to be written (the program ends, the tests).
        internal static void FlushAppearance()
        {
            bool pending;

            lock (AutoSaveLock)
            {
                pending = _autoSavePending && _autoSave && _autoSaveHolds == 0;

                if (_autoSaveTimer != null)
                    _autoSaveTimer.Change(Timeout.Infinite, Timeout.Infinite);
            }

            if (pending)
                SaveAppearance();
        }

        private static void SetAutoSave(bool on)
        {
            lock (AutoSaveLock)
            {
                _autoSave = on;
                _autoSavePending = false;

                if (!on && _autoSaveTimer != null)
                    _autoSaveTimer.Change(Timeout.Infinite, Timeout.Infinite);

                if (_autoSaveHooked)
                    return;

                _autoSaveHooked = true;
                UIColors.ThemeChanged += OnAppearanceChanged;
                UIStrings.LanguageChanged += OnAppearanceChanged;
                AppDomain.CurrentDomain.ProcessExit += (sender, e) => FlushAppearance();
            }
        }

        private static void OnAppearanceChanged(object sender, EventArgs e)
        {
            lock (AutoSaveLock)
            {
                if (!_autoSave || _appearancePath == null)
                    return;

                _autoSavePending = true;

                if (_autoSaveHolds == 0)
                    StartAutoSaveTimer();
            }
        }

        private static void StartAutoSaveTimer()
        {
            if (_autoSaveTimer == null)
                _autoSaveTimer = new Timer(state => FlushAppearance(), null, Timeout.Infinite, Timeout.Infinite);

            _autoSaveTimer.Change(AutoSaveDelay, Timeout.Infinite);
        }
    }
}
