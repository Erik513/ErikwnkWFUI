using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using ErikwnkWFUI.Factories;
using ErikwnkWFUI.Helpers;
using ErikwnkWFUI.Localization;
using ErikwnkWFUI.Styles;
using Label = System.Windows.Forms.Label;

namespace ErikwnkWFUI.Forms
{
    public partial class AppForm
    {
        private const int CloseArmedMilliseconds = 3000;

        private Label _closeHint;
        private Timer _closeTimer;
        private ClickElsewhere _closeFilter;
        private bool _closeConfirmed;

        /// <summary>
        /// With <see cref="Forms.CloseConfirmation.ClickTwice"/> the user has to close the window twice: the first click on the close button (or
        /// Alt+F4, the taskbar, the system menu, Escape) leaves it red with a note, the second one within three seconds closes; a click elsewhere
        /// takes it back. The note says the <see cref="BusyReason"/> too, and then no box asks. <c>Close()</c> of the program and a shutdown of
        /// Windows are not held up.
        /// </summary>
        [DefaultValue(CloseConfirmation.None)]
        public CloseConfirmation CloseConfirmation { get; set; }

        internal bool IsCloseArmed
        {
            get { return _closeHint != null; }
        }

        internal string CloseHintText
        {
            get { return _closeHint?.Text; }
        }

        // What the user does to close the window.
        internal void CloseByUser()
        {
            if (CloseConfirmation != CloseConfirmation.ClickTwice)
            {
                Close();

                return;
            }

            if (!IsCloseArmed)
            {
                ArmClose();

                return;
            }

            DisarmClose();
            _closeConfirmed = true;

            try
            {
                Close();
            }
            finally
            {
                _closeConfirmed = false;
            }
        }

        private void ArmClose()
        {
            // (Closed from the taskbar while minimized, the note has to be seen.)
            if (WindowState == FormWindowState.Minimized)
                ShowWindow(Handle, ShowRestore);

            string reason = CurrentBusyReason();
            string hint = UIStrings.Get("Close.ClickAgain");

            _closeHint = new Label
            {
                AutoSize = true,
                MaximumSize = new Size(Math.Max(Dpi.Scale(this, 120), ClientSize.Width - Dpi.Scale(this, 16)), 0),
                Padding = new Padding(Dpi.Scale(this, 8), Dpi.Scale(this, 5), Dpi.Scale(this, 8), Dpi.Scale(this, 5)),
                BackColor = ErikwnkWFUI.Factories.CaptionButton.ArmedColor,
                ForeColor = Color.White,
                Font = UIFonts.Small,
                Text = reason == null ? hint : reason + Environment.NewLine + hint,
                AccessibleRole = AccessibleRole.Alert
            };

            Controls.Add(_closeHint);
            _closeHint.Location = new Point(ClientSize.Width - _closeHint.PreferredSize.Width - Dpi.Scale(this, 4), (_titleBar.Visible ? _titleBar.Bottom : 0) + Dpi.Scale(this, 2));
            _closeHint.BringToFront();
            _titleBar.CloseButtonArmed = true;

            _closeTimer = new Timer { Interval = CloseArmedMilliseconds };
            _closeTimer.Tick += (sender, e) => DisarmClose();
            _closeTimer.Start();

            _closeFilter = new ClickElsewhere(this);
            Application.AddMessageFilter(_closeFilter);
        }

        internal void DisarmClose()
        {
            if (!IsCloseArmed)
                return;

            Application.RemoveMessageFilter(_closeFilter);
            _closeTimer.Dispose();
            Controls.Remove(_closeHint);
            _closeHint.Dispose();
            _closeHint = null;
            _titleBar.CloseButtonArmed = false;
        }

        private const int ShowRestore = 9;

        [System.Runtime.InteropServices.DllImport("user32.dll")]
        private static extern bool ShowWindow(IntPtr window, int command);

        // A click anywhere but on the close button takes the first click back.
        private sealed class ClickElsewhere : IMessageFilter
        {
            private readonly AppForm _window;

            public ClickElsewhere(AppForm window)
            {
                _window = window;
            }

            public bool PreFilterMessage(ref Message m)
            {
                const int LeftDown = 0x0201, RightDown = 0x0204, FrameLeftDown = 0x00A1;

                if ((m.Msg == LeftDown || m.Msg == RightDown || m.Msg == FrameLeftDown) && !_window._titleBar.IsCloseButton(m.HWnd))
                    _window.DisarmClose();

                return false;
            }
        }
    }
}
