using System.ComponentModel;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace ErikwnkWFUI.Forms
{
    // Full screen: the window covers the whole screen, taskbar included - next to the maximized window, which covers the work area.
    public partial class AppForm
    {
        private bool _fullScreen;
        private FormWindowState _stateBeforeFullScreen;
        private FormBorderStyle _borderBeforeFullScreen;
        private bool _titleBarVisibleBeforeFullScreen;

        /// <summary>
        /// Whether the window covers the whole screen, the taskbar too (the title bar is hidden then). False (the default) is the normal window; a
        /// window that is maximized covers the work area of the screen, without the taskbar - the choice between the two is this property.
        /// Setting it back to false gives the window the state it had before (normal or maximized). The window needs a maximize button
        /// (<see cref="FormOptions.ShowMaximizeButton"/>) or <see cref="Form.MaximizeBox"/> only for the user; code can always switch it.
        /// </summary>
        [DefaultValue(false)]
        public bool FullScreen
        {
            get { return _fullScreen; }
            set
            {
                if (value == _fullScreen)
                    return;

                if (value)
                    EnterFullScreen();
                else
                    LeaveFullScreen();

                FullScreenChanged?.Invoke(this, EventArgs.Empty);
            }
        }

        /// <summary>Raised after the window went into full screen or back.</summary>
        public event EventHandler FullScreenChanged;

        /// <summary>Switches between the normal window and full screen (<see cref="FullScreen"/>); a key like F11 calls it.</summary>
        public void ToggleFullScreen()
        {
            FullScreen = !FullScreen;
        }

        private void EnterFullScreen()
        {
            SuspendLayout();

            _stateBeforeFullScreen = WindowState;
            _borderBeforeFullScreen = FormBorderStyle;
            _titleBarVisibleBeforeFullScreen = _titleBar.Visible;

            // (Back to normal first, so that the maximize that follows asks the system for its size again.)
            if (WindowState != FormWindowState.Normal)
                WindowState = FormWindowState.Normal;

            _fullScreen = true;
            FormBorderStyle = FormBorderStyle.None;
            _titleBar.Visible = false;
            WindowState = FormWindowState.Maximized;

            ResumeLayout(true);
        }

        private void LeaveFullScreen()
        {
            SuspendLayout();

            _fullScreen = false;
            WindowState = FormWindowState.Normal;
            FormBorderStyle = _borderBeforeFullScreen;
            _titleBar.Visible = _titleBarVisibleBeforeFullScreen;
            WindowState = _stateBeforeFullScreen == FormWindowState.Minimized ? FormWindowState.Normal : _stateBeforeFullScreen;

            ResumeLayout(true);

            // A view that was asked for in full screen takes its size now.
            ApplyViewSize();
        }

        /// <summary>Where a window that covers the whole screen goes: the bounds of the screen, relative to its top left corner (as the system asks for it).</summary>
        internal static Rectangle GetFullScreenPlacement(Rectangle screenBounds)
        {
            return new Rectangle(0, 0, screenBounds.Width, screenBounds.Height);
        }
    }
}
