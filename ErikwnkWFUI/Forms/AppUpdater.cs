using System;
using System.Drawing;
using System.IO;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using ErikwnkWFUI.Factories;
using ErikwnkWFUI.Helpers;
using ErikwnkWFUI.Styles;
using ErikwnkWFUI.Localization;
using ErikwnkCore.Updater;

namespace ErikwnkWFUI.Forms
{
    /// <summary>
    /// Self-contained "check for update" flow for apps hosting their releases on
    /// GitHub. Provides all the UI itself (prompt, progress, failure message) and
    /// only needs the repo coordinates and a couple of HttpClients to talk to
    /// ErikwnkCore.Updater - the consuming app never touches that library directly.
    /// </summary>
    public class AppUpdater : IDisposable
    {
        // How long the program waits for the toast "the update is ready" before it closes (about the time the toast stays for its text).
        private const int ReadyToastMilliseconds = 4000;

        // Set once an update is in place and the program is about to close: a second click on the update button during that time
        // must not start another download.
        private bool _updateApplied;

        private readonly GitHubUpdateChecker _updateChecker;
        private readonly SelfUpdater _selfUpdater;
        private readonly HttpClient _ownedCheckClient;
        private readonly HttpClient _ownedDownloadClient;

        /// <summary>
        /// Whether the version the user skips ("Skip this version" in the question) is remembered by the library: in
        /// <c>%AppData%\ErikwnkWFUI\&lt;program&gt;\skipped-update.txt</c>. Off by default. When on, the combined
        /// <see cref="CheckForUpdateAsync(Version, TimeSpan, Form)"/> shows the "Skip this version" button and does not ask again for a version that was
        /// skipped (a newer one asks again); <see cref="IsSkipped"/> tells a program with the silent check the same. The update button of the
        /// <see cref="ErikwnkWFUI.Controls.VersionPanel"/> stays: a click on it asks, whatever was skipped.
        /// </summary>
        public bool RememberSkippedVersion { get; set; }

        // Where the skipped version is kept (for the tests: another folder).
        internal static string SkippedVersionDirectory;

        private static string GetSkippedVersionPath()
        {
            return GetFilePath("skipped-update.txt");
        }

        private static string GetFilePath(string name)
        {
            string folder = SkippedVersionDirectory
                ?? Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "ErikwnkWFUI", EntryAssemblyName.Get());

            return Path.Combine(folder, name);
        }

        /// <summary>
        /// Whether <see cref="CheckOnStartupAsync"/> asks about a version only once: the window with the question comes at the first start after the
        /// release, at the next starts only the update button is there (a newer version asks again). Kept in
        /// <c>%AppData%\ErikwnkWFUI\&lt;program&gt;\notified-update.txt</c>. Off by default.
        /// </summary>
        public bool PromptOncePerVersion { get; set; }

        // Whether the question was shown for this version (or a newer one) at an earlier start.
        internal bool WasNotified(UpdateCheckResult result)
        {
            try
            {
                string path = GetFilePath("notified-update.txt");

                return PromptOncePerVersion && File.Exists(path)
                    && Version.TryParse(File.ReadAllText(path).Trim(), out Version notified)
                    && result.LatestVersion <= notified;
            }
            catch
            {
                return false;
            }
        }

        private void RememberNotified(UpdateCheckResult result)
        {
            // Without the option nothing reads the note: no file is written, and switching it on later starts fresh.
            if (!PromptOncePerVersion)
                return;

            try
            {
                string path = GetFilePath("notified-update.txt");

                Directory.CreateDirectory(Path.GetDirectoryName(path));
                ErikwnkCore.AtomicFile.WriteAllText(path, result.LatestVersion.ToString());
            }
            catch
            {
                // (Not written: the question comes again at the next start.)
            }
        }

        /// <summary>
        /// Whether the version of <paramref name="result"/> was skipped by the user (and is not newer than the one skipped), for a program that
        /// decides itself whether to show a notice after the silent check. Always false without <see cref="RememberSkippedVersion"/>.
        /// </summary>
        public bool IsSkipped(UpdateCheckResult result)
        {
            if (!RememberSkippedVersion || result == null)
                return false;

            try
            {
                string path = GetSkippedVersionPath();

                return File.Exists(path)
                    && Version.TryParse(File.ReadAllText(path).Trim(), out Version skipped)
                    && result.LatestVersion <= skipped;
            }
            catch
            {
                return false;
            }
        }

        /// <summary>Takes the remembered skipped version away: the next check asks again.</summary>
        public void ForgetSkippedVersion()
        {
            try
            {
                string path = GetSkippedVersionPath();

                if (File.Exists(path))
                    File.Delete(path);
            }
            catch
            {
                // (Nothing to forget, or no right to: the question comes again at worst.)
            }
        }

        private void RememberSkipped(UpdateCheckResult result)
        {
            try
            {
                string path = GetSkippedVersionPath();

                Directory.CreateDirectory(Path.GetDirectoryName(path));
                ErikwnkCore.AtomicFile.WriteAllText(path, result.LatestVersion.ToString());
            }
            catch
            {
                // (Not written: the question comes again at the next start.)
            }
        }

        /// <summary>
        /// Asked on the thread of the windows after the user chose to update and before anything is downloaded, with the owner window of the
        /// question (null: none): the place to ask for unsaved work - at the end of an update the program is closed with <c>Application.Exit()</c>, and
        /// a dialog in <c>FormClosing</c> does not work then. False stops the update: nothing is downloaded, no release page is opened, the version is
        /// not remembered as skipped (<see cref="UpdateOutcome.Cancelled"/>), and the update button asks again. Used for every way to the update
        /// (the check at start, <see cref="ShowUpdatePromptAsync"/>, the update button and the <see cref="ErikwnkWFUI.Controls.VersionPanel"/>). Null
        /// (the default): the update starts at once.
        /// </summary>
        public Func<Form, bool> BeforeUpdate { get; set; }

        /// <summary>checkHttpClient/downloadHttpClient are typically two separate <see cref="HttpClient"/>s so the download's own timeout/headers don't have to match the (usually much shorter) update-check ones.</summary>
        public AppUpdater(
            string repositoryOwner,
            string repositoryName,
            HttpClient checkHttpClient,
            HttpClient downloadHttpClient)
            : this(repositoryOwner, repositoryName, checkHttpClient, downloadHttpClient, false)
        {
        }

        private AppUpdater(string repositoryOwner, string repositoryName, HttpClient checkHttpClient, HttpClient downloadHttpClient, bool ownsClients)
        {
            _updateChecker = new GitHubUpdateChecker(repositoryOwner, repositoryName, checkHttpClient);
            _selfUpdater = new SelfUpdater(downloadHttpClient);

            if (ownsClients)
            {
                _ownedCheckClient = checkHttpClient;
                _ownedDownloadClient = downloadHttpClient;
            }
        }

        /// <summary>
        /// An updater that makes and keeps its two <see cref="HttpClient"/>s itself (disposed by <see cref="Dispose"/>, at the end of the program).
        /// </summary>
        public AppUpdater(string repositoryOwner, string repositoryName)
            : this(repositoryOwner, repositoryName, new HttpClient(), new HttpClient(), true)
        {
        }

        /// <summary>Disposes the clients an updater made itself (the one made with a repository only); the clients that were handed in stay the program's.</summary>
        public void Dispose()
        {
            if (_ownedCheckClient != null)
                _ownedCheckClient.Dispose();

            if (_ownedDownloadClient != null)
                _ownedDownloadClient.Dispose();
        }

        /// <summary>
        /// Whether <see cref="CheckOnStartupAsync"/> opens the question (the default). False: the check at the start only shows the update button
        /// (and sets <see cref="LastResult"/>); the question comes when the user clicks the button.
        /// </summary>
        public bool AskOnStartup { get; set; } = true;

        /// <summary>
        /// The newer version that the last check of this updater found (<see cref="CheckOnStartupAsync"/> or a silent check), null when it found none.
        /// Set before the question of the start check opens: for a button that sits elsewhere, in an options window that is opened later, say
        /// (<c>window.AddUpdateButton(updater, updater.LastResult)</c>).
        /// </summary>
        public UpdateCheckResult LastResult { get; private set; }

        /// <summary>
        /// The whole check at the start of a program, in one call: asks GitHub (silent), shows the update button in the version strip of the window while
        /// the update is not installed (also for a skipped version), and shows the question unless <see cref="AskOnStartup"/> is off, the version was
        /// skipped (<see cref="RememberSkippedVersion"/>) or already shown at an earlier start (<see cref="PromptOncePerVersion"/>). Awaited until the
        /// question is answered. Never throws: a failure goes to the <see cref="ErikwnkCore.ErrorLog"/> and means no update. For a
        /// <see cref="ErikwnkWFUI.Controls.VersionPanel"/> see its <c>CheckOnStartupAsync</c>.
        /// </summary>
        /// <param name="owner">The window; its <c>VersionStrip</c> takes the button when it has one.</param>
        /// <param name="timeout">How long the check may take; 10 seconds when left out.</param>
        /// <param name="currentVersion">The version that runs; the one of the program when left out.</param>
        /// <returns>Whether there is a newer version (<see cref="LastResult"/> has it).</returns>
        public Task<bool> CheckOnStartupAsync(Form owner, TimeSpan? timeout = null, Version currentVersion = null)
        {
            AppForm appForm = owner as AppForm;
            Action<UpdateCheckResult, Version> showButton = null;

            if (appForm != null && appForm.VersionStrip != null)
                showButton = (result, version) => ShowStartupButton(appForm, result, version);

            return CheckAndAnnounceAsync(owner, () => owner, showButton, timeout, currentVersion);
        }

        // The check at the start for a window (host and owner are the same) or for a panel in one: the button goes where showButton puts it.
        internal async Task<bool> CheckAndAnnounceAsync(Control host, Func<Form> getOwner, Action<UpdateCheckResult, Version> showButton, TimeSpan? timeout,
            Version currentVersion)
        {
            try
            {
                Version version = currentVersion ?? EntryAssemblyVersion.Get() ?? new Version(1, 0, 0);
                UpdateCheckResult result = await CheckForUpdateAsync(version, timeout ?? TimeSpan.FromSeconds(10));

                if (result == null || host == null || host.IsDisposed)
                    return false;

                // (The windows belong to their thread: where the check continues on another one - no synchronization context - the button is put in there.)
                if (showButton != null)
                {
                    if (host.InvokeRequired)
                        host.Invoke(new Action(() => showButton(result, version)));
                    else
                        showButton(result, version);
                }

                Form owner = getOwner();

                if (AskOnStartup && owner != null && !owner.IsDisposed && !IsSkipped(result) && !WasNotified(result))
                {
                    RememberNotified(result);
                    await ShowUpdatePromptAsync(result, version, owner, RememberSkippedVersion);
                }

                return true;
            }
            catch (Exception error)
            {
                ErikwnkCore.ErrorLog.Write("Update check", error);

                return false;
            }
        }

        private void ShowStartupButton(AppForm form, UpdateCheckResult result, Version version)
        {
            form.AddUpdateButton(this, result, version);
        }

        /// <summary>
        /// Best-effort check against GitHub's latest release that
        /// immediately shows the "update available" prompt if there is one. The check
        /// does not block the window (it is awaited); the prompt is modal like every
        /// <see cref="UpdatePrompt"/> window, so the task ends when its windows are closed. Never
        /// throws; a failed or slow check just means no prompt is shown. On "Update
        /// now", downloads and swaps in the new build and exits the app so the swap
        /// helper can finish the job.
        ///
        /// For a settings screen that would rather notify about a new version once
        /// (not on every single startup) and otherwise show a quiet "update
        /// available" button instead of an unprompted popup, use the silent
        /// <see cref="CheckForUpdateAsync(Version, TimeSpan)"/> overload together
        /// with <see cref="ShowUpdatePromptAsync"/> and
        /// <see cref="CreateUpdateAvailableButton(UpdateCheckResult, Version, Form)"/> instead.
        /// </summary>
        public async Task CheckForUpdateAsync(Version currentVersion, TimeSpan checkTimeout, Form owner)
        {
            try
            {
                UpdateCheckResult result = await CheckForUpdateAsync(currentVersion, checkTimeout);

                if (result != null && !IsSkipped(result))
                    await ShowUpdatePromptAsync(result, currentVersion, owner, RememberSkippedVersion);
            }
            catch
            {
                // A check for an update runs on its own in the background: a failure (no network,
                // GitHub not reachable, a window that is gone) must never disturb the application.
            }
        }

        /// <summary>
        /// Same GitHub check as the other overload, but silent - never shows any
        /// UI, just returns the result (or null on no update/failure/timeout) so
        /// the caller can decide when, or whether, to actually prompt. Never
        /// throws.
        /// </summary>
        public async Task<UpdateCheckResult> CheckForUpdateAsync(Version currentVersion, TimeSpan checkTimeout)
        {
            return (await CheckAsync(currentVersion, checkTimeout)).Result;
        }

        /// <summary>
        /// The same silent check, but it says how it went: <see cref="UpdateCheckStatus.Available"/> with the release, <see cref="UpdateCheckStatus.UpToDate"/>
        /// or <see cref="UpdateCheckStatus.Failed"/> (offline, too slow, a bad answer) - what a "Check for updates" button needs to tell the user "You are up
        /// to date" or "The check did not work". Never shows any UI and never throws.
        /// </summary>
        public async Task<UpdateCheck> CheckAsync(Version currentVersion, TimeSpan checkTimeout)
        {
            try
            {
                using (CancellationTokenSource timeout = new CancellationTokenSource(checkTimeout))
                {
                    UpdateCheck check = await _updateChecker.CheckAsync(currentVersion, timeout.Token);

                    // (A check that failed says nothing: what was found before stays.)
                    if (check.Status != UpdateCheckStatus.Failed)
                        LastResult = check.Result;

                    return check;
                }
            }
            catch
            {
                return new UpdateCheck(UpdateCheckStatus.Failed);
            }
        }

        /// <summary>
        /// Shows the "update available" prompt for a <paramref name="result"/> from
        /// the silent <see cref="CheckForUpdateAsync(Version, TimeSpan)"/> - the
        /// same dialog+download+failure-handling flow the combined overload uses
        /// internally, just callable on its own (from a one-time startup notice, or
        /// later from an update button click). The question has a "What's new" button when the release has a text, and a
        /// "Skip this version" button with <paramref name="allowSkip"/> (<see cref="UpdateOutcome.Skipped"/>: the program should remember the version and not ask
        /// again); the download can be cancelled (<see cref="UpdateOutcome.Cancelled"/>). After a successful download a toast over <paramref name="owner"/> says so and the program exits here a few seconds later, so the swap
        /// helper can finish the job; after a failed one the progress window shows the message and, once it is closed, the release page opens.
        /// Returns how the dialog ended.
        /// </summary>
        /// <param name="result">The release, from the silent check.</param>
        /// <param name="currentVersion">The version that runs now.</param>
        /// <param name="owner">The window the dialogs stand over (null: the middle of the screen).</param>
        /// <param name="allowSkip">Whether the question has a "Skip this version" button.</param>
        /// <param name="colors">A color set for the title bar of the question; null is the normal dark one.</param>
        /// <param name="size">The size of the question: one of the three or an own <c>Size</c>.</param>
        public async Task<UpdateOutcome> ShowUpdatePromptAsync(UpdateCheckResult result, Version currentVersion, Form owner, bool allowSkip = false, UIColorSet colors = null, FormSizeOption? size = null)
        {
            if (_updateApplied)
                return UpdateOutcome.Applied;

            string displayedCurrentVersion = FormatVersion(currentVersion);

            UpdateOutcome outcome = await UpdatePrompt.ShowAsync(
                // (A busy window first, then the question of the program - which saves what is open, say.)
                window => !AppForm.HoldsBackUpdate(window) && (BeforeUpdate == null || BeforeUpdate(window)),
                displayedCurrentVersion,
                result.LatestVersion.ToString(),
                (progress, token) => ApplyUpdateAsync(result, progress, token),
                owner,
                null,
                colors,
                size,
                result.ReleaseNotes,
                allowSkip,
                true,
                // (An exe in a folder that cannot be written to cannot be replaced: nothing is downloaded, and the window says why.)
                UIStrings.Get(ErikwnkCore.Updater.SelfUpdater.CanReplaceCurrentExe() ? "Update.DownloadFailedMessage" : "Update.FolderNotWritableMessage"),
                UIStrings.Get("Update.ReadyClosing"));

            if (outcome == UpdateOutcome.Skipped && RememberSkippedVersion)
                RememberSkipped(result);

            // The update is in place: the program ends here, on the thread of the window, so that the swap helper can finish the job. The toast
            // that says so (over the owner) needs a moment to be read first; the window stays responsive meanwhile.
            if (outcome == UpdateOutcome.Applied)
            {
                _updateApplied = true;

                if (owner != null && !owner.IsDisposed)
                    await Task.Delay(ReadyToastMilliseconds);

                Application.Exit();
            }

            // The progress window has said what went wrong; the release page is the way on.
            if (outcome == UpdateOutcome.Failed)
                OpenReleasePage(result.ReleaseUrl);

            return outcome;
        }

        /// <summary>
        /// A small, ready-styled green button (with an update glyph and a
        /// tooltip) for <see cref="ErikwnkWFUI.Controls.VersionPanel"/> - clicking it shows
        /// the same prompt <see cref="ShowUpdatePromptAsync"/> does. Add it once
        /// you know an update is available (e.g. after
        /// <see cref="CheckForUpdateAsync(Version, TimeSpan)"/> returned a
        /// non-null result), typically when building the settings screen.
        /// </summary>
        public Button CreateUpdateAvailableButton(UpdateCheckResult result, Version currentVersion, Form owner)
        {
            return CreateUpdateAvailableButton(result, currentVersion, () => owner);
        }

        /// <summary>
        /// The same button, for when the window it belongs to is not known yet or may change: the owner of the prompt is asked for
        /// when the button is clicked.
        /// </summary>
        public Button CreateUpdateAvailableButton(UpdateCheckResult result, Version currentVersion, Func<Form> getOwner)
        {
            // A symbol button, green with a white symbol like the other confirm buttons.
            Button button = UIStyles.Buttons.CreateSymbol(
                UIStyles.Symbols.Update,
                UIStrings.Get("Update.AvailableTooltip"),
                new Size(22, 20),
                UIColors.WithText(UIStyles.Colors.Sets.Green, UIColors.White, 3.0));

            // A FlowLayoutPanel top-aligns its children; center the button in
            // the strip. No right margin - it should sit in the corner.
            button.Margin = new Padding(6, 2, 0, 2);

            // Keep the tooltip in step with a live language switch, the way the
            // title bar's own buttons do.
            EventHandler relocalize = (s, e) =>
                UIButtonFactory.UpdateTooltip(button, UIStrings.Get("Update.AvailableTooltip"));
            UIStrings.LanguageChanged += relocalize;
            button.Disposed += (s, e) => UIStrings.LanguageChanged -= relocalize;

            button.Click += async (sender, e) => await ShowUpdatePromptAsync(result, currentVersion, getOwner());

            return button;
        }

        private async Task<bool> ApplyUpdateAsync(UpdateCheckResult result, IProgress<int> downloadProgress, CancellationToken cancellationToken)
        {
            if (string.IsNullOrWhiteSpace(result.DownloadUrl))
            {
                return false;
            }

            bool prepared = await _selfUpdater.DownloadAndPrepareUpdateAsync(
                result.DownloadUrl,
                downloadProgress,
                cancellationToken);

            // The download reports a cancelled task as a failed one: say what it was.
            if (!prepared)
                cancellationToken.ThrowIfCancellationRequested();

            return prepared;
        }

        // The version as the question shows it: three numbers; a version of two numbers has no build (-1 in .NET), which is 0 here.
        internal static string FormatVersion(Version version)
        {
            return version.Major + "." + version.Minor + "." + Math.Max(version.Build, 0);
        }

        // Only a web page is opened in the browser: the address of a release comes from outside (the answer of GitHub, or a result that the
        // program made itself), and the shell would start anything it is given.
        internal static bool IsWebAddress(string address)
        {
            return Uri.TryCreate(address, UriKind.Absolute, out Uri uri)
                && (uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps);
        }

        private static void OpenReleasePage(string releaseUrl)
        {
            if (!IsWebAddress(releaseUrl))
            {
                return;
            }

            System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
            {
                FileName = releaseUrl,
                UseShellExecute = true
            });
        }
    }
}
