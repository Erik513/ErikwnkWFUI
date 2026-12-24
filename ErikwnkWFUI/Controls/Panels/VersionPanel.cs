using System;
using System.ComponentModel;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;
using ErikwnkCore.Updater;
using ErikwnkWFUI.Forms;
using ErikwnkWFUI.Helpers;
using ErikwnkWFUI.Styles;

namespace ErikwnkWFUI.Controls
{
    /// <summary>
    /// A narrow strip with the version of the program at its right end and - while an update is known - a small green button
    /// next to it that leads to the update. It is the version strip of a settings window as an element of its own, made by
    /// <c>UIStyles.VersionPanels</c>: it can be put in any window or page, not only in <c>AppForm</c>.
    /// </summary>
    /// <remarks>
    /// The version is the one of the program (the entry assembly, like "v1.2.3"; <see cref="VersionText"/> changes it). The button is not
    /// there until <see cref="ShowUpdate"/> or <see cref="CheckForUpdateAsync"/> says that there is an update; a click on it
    /// shows the update prompt of the <see cref="AppUpdater"/> over the window the strip is in.
    /// </remarks>
    public class VersionPanel : Panel
    {
        private const int Height96 = 24;
        private const int RightInset96 = 10;
        private const int Gap96 = 6;
        private const int ButtonWidth96 = 22;
        private const int ButtonHeight96 = 20;
        private const double TextBlend = 0.45;
        private const double DisabledFade = 0.5;

        private string _versionText = EntryAssemblyVersion.GetText() ?? string.Empty;
        private bool _versionTextSet;
        private Button _updateButton;

        /// <summary>Makes a strip 24 pixels high with the version of the program at its right end; <c>UIStyles.VersionPanels</c> makes the usual ones.</summary>
        private bool _overVersion;

        /// <summary>
        /// When set, the version is a link: a click on it opens the "About" window with these texts (its version is this strip's unless set).
        /// </summary>
        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public AboutInfo About { get; set; }

        // The room of the version text, at the right end.
        internal Rectangle VersionBounds
        {
            get
            {
                Size size = MeasureText();

                return new Rectangle(ClientSize.Width - Dpi.Scale(this, RightInset96) - size.Width, 0, size.Width, ClientSize.Height);
            }
        }

        /// <inheritdoc/>
        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            SetOverVersion(About != null && _versionText.Length > 0 && VersionBounds.Contains(e.Location));
        }

        /// <inheritdoc/>
        protected override void OnMouseLeave(EventArgs e)
        {
            base.OnMouseLeave(e);
            SetOverVersion(false);
        }

        /// <inheritdoc/>
        protected override void OnMouseClick(MouseEventArgs e)
        {
            base.OnMouseClick(e);

            if (e.Button == MouseButtons.Left && About != null && VersionBounds.Contains(e.Location))
                ShowAbout();
        }

        private void SetOverVersion(bool over)
        {
            if (over == _overVersion)
                return;

            _overVersion = over;
            Cursor = over ? Cursors.Hand : Cursors.Default;
            Invalidate();
        }

        // The window with the texts of About and the version of the strip.
        internal AboutInfo AboutShown()
        {
            return new AboutInfo
            {
                Name = About.Name,
                Version = About.Version ?? _versionText,
                Copyright = About.Copyright,
                License = About.License,
                Link = About.Link
            };
        }

        private void ShowAbout()
        {
            AboutShown().Show(FindForm());
        }

        /// <summary>An empty strip; set the version and the button.</summary>
        public VersionPanel()
        {
            // The text is painted at the right end: a change of the width has to paint the whole strip again (it invalidated the new part at the
            // right only, and the old text stayed behind at every old position while the window was dragged wider).
            SetStyle(ControlStyles.ResizeRedraw, true);

            Height = Dpi.Scale(this, Height96);
            Padding = new Padding(0);
            Margin = new Padding(0);
        }

        /// <summary>The text at the right end; the version of the program ("v1.2.3") until it is set, an empty text shows none.</summary>
        public string VersionText
        {
            get { return _versionText; }
            set
            {
                _versionText = value ?? string.Empty;
                _versionTextSet = true;
                PerformLayout();
                Invalidate();
            }
        }

        // The designer writes the text only where it was set: the default is the version of the program that runs, which at design time is the
        // one of the designer, and must not be written into the code.
        private bool ShouldSerializeVersionText()
        {
            return _versionTextSet;
        }

        private void ResetVersionText()
        {
            _versionText = EntryAssemblyVersion.GetText() ?? string.Empty;
            _versionTextSet = false;
            PerformLayout();
            Invalidate();
        }

        /// <summary>Whether the update button is there (an update was announced with <see cref="ShowUpdate"/> or found by <see cref="CheckForUpdateAsync"/>).</summary>
        [Browsable(false)]
        public bool UpdateAvailable
        {
            get { return _updateButton != null; }
        }

        /// <summary>
        /// Shows the update button for an update that is known: a click on it asks the user, downloads and installs the new version
        /// (see <see cref="AppUpdater.ShowUpdatePromptAsync"/>). A button that was there is replaced.
        /// </summary>
        /// <param name="updater">The updater of the program.</param>
        /// <param name="result">The newer version, from <see cref="AppUpdater.CheckForUpdateAsync(Version, TimeSpan)"/>.</param>
        /// <param name="currentVersion">The version that is running; the one of the program when left out.</param>
        public void ShowUpdate(AppUpdater updater, UpdateCheckResult result, Version currentVersion = null)
        {
            if (updater == null)
                throw new ArgumentNullException(nameof(updater));

            if (result == null)
                throw new ArgumentNullException(nameof(result));

            HideUpdate();

            // The window is asked for at the click: the strip may not be in one yet when it is made.
            Button button = updater.CreateUpdateAvailableButton(result, currentVersion ?? EntryAssemblyVersion.Get() ?? new Version(1, 0, 0), () => FindForm());
            button.Size = new Size(Dpi.Scale(this, ButtonWidth96), Dpi.Scale(this, ButtonHeight96));
            button.Margin = new Padding(0);
            _updateButton = button;
            Controls.Add(button);
            PerformLayout();
        }

        /// <summary>Takes the update button away (and disposes it).</summary>
        public void HideUpdate()
        {
            if (_updateButton == null)
                return;

            Button button = _updateButton;
            _updateButton = null;
            Controls.Remove(button);
            button.Dispose();
        }

        /// <summary>
        /// Asks GitHub whether there is a newer version and shows the update button if there is one. Silent: it never shows a message and
        /// never throws (no net, a slow answer or no newer version just leave the strip as it is).
        /// </summary>
        /// <param name="updater">The updater of the program.</param>
        /// <param name="timeout">How long the check may take.</param>
        /// <param name="currentVersion">The version that is running; the one of the program when left out.</param>
        /// <returns>Whether an update was found.</returns>
        public async Task<bool> CheckForUpdateAsync(AppUpdater updater, TimeSpan timeout, Version currentVersion = null)
        {
            if (updater == null)
                throw new ArgumentNullException(nameof(updater));

            Version version = currentVersion ?? EntryAssemblyVersion.Get() ?? new Version(1, 0, 0);
            UpdateCheckResult result = await updater.CheckForUpdateAsync(version, timeout);

            if (result == null || IsDisposed)
                return false;

            ShowUpdate(updater, result, version);

            return true;
        }

        /// <summary>
        /// The whole check at the start of a program with the button in this panel, in one call: as <see cref="AppUpdater.CheckOnStartupAsync"/> does it
        /// for a window (the question unless <see cref="AppUpdater.AskOnStartup"/> is off, the version skipped or already shown;
        /// <see cref="AppUpdater.LastResult"/> has what was found). The question stands over the window the panel is in; where it is in none yet, only
        /// the button is shown.
        /// </summary>
        /// <param name="updater">The updater of the program.</param>
        /// <param name="timeout">How long the check may take; 10 seconds when left out.</param>
        /// <param name="currentVersion">The version that is running; the one of the program when left out.</param>
        /// <returns>Whether an update was found.</returns>
        public Task<bool> CheckOnStartupAsync(AppUpdater updater, TimeSpan? timeout = null, Version currentVersion = null)
        {
            if (updater == null)
                throw new ArgumentNullException(nameof(updater));

            return updater.CheckAndAnnounceAsync(this, () => FindForm(), (result, version) => ShowUpdate(updater, result, version), timeout, currentVersion);
        }

        /// <inheritdoc/>
        protected override void OnLayout(LayoutEventArgs levent)
        {
            base.OnLayout(levent);

            if (_updateButton == null)
                return;

            int inset = Dpi.Scale(this, RightInset96);
            int gap = Dpi.Scale(this, Gap96);
            int textLeft = ClientSize.Width - inset;

            if (_versionText.Length > 0)
                textLeft -= MeasureText().Width + gap;

            _updateButton.Location = new Point(textLeft - _updateButton.Width, (ClientSize.Height - _updateButton.Height) / 2);
        }

        /// <inheritdoc/>
        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            if (_versionText.Length == 0)
                return;

            Color surface = SurfaceColor.Of(this);
            Color text = UIColors.GetMutedText(surface, TextBlend);

            // (Under the mouse the version is as clear as a text to click.)
            if (_overVersion)
                text = UIColors.GetMutedText(surface, 0.0);

            // A disabled strip is quieter still (than the muted version, not than the full text).
            if (!Enabled)
                text = UIColors.BlendToward(text, surface, DisabledFade);

            Size size = MeasureText();
            Rectangle area = new Rectangle(ClientSize.Width - Dpi.Scale(this, RightInset96) - size.Width, 0, size.Width, ClientSize.Height);

            TextRenderer.DrawText(e.Graphics, _versionText, UIFonts.Small, area, text, TextFormatFlags.VerticalCenter | TextFormatFlags.Right | TextFormatFlags.SingleLine | TextFormatFlags.NoPrefix | TextFormatFlags.NoPadding);
        }

        /// <inheritdoc/>
        protected override void OnFontChanged(EventArgs e)
        {
            base.OnFontChanged(e);
            PerformLayout();
            Invalidate();
        }

        private Size MeasureText()
        {
            return TextRenderer.MeasureText(_versionText, UIFonts.Small, Size.Empty, TextFormatFlags.SingleLine | TextFormatFlags.NoPrefix | TextFormatFlags.NoPadding);
        }
    }
}
