using System.ComponentModel;
using System;
using System.Drawing;
using System.Windows.Forms;
using ErikwnkWFUI.Helpers;

namespace ErikwnkWFUI.Forms
{
    // The window remembers where it was (and how big, and whether it was maximized) between runs.
    public partial class AppForm
    {
        /// <summary>
        /// A name under which the window remembers its position and size between runs (<see cref="FormOptions.RememberBoundsKey"/>): it is
        /// saved when the window is closed and restored when it opens, as long as it is still on a screen that is there. Use one name per
        /// window of the program. Null (the default) remembers nothing. A fixed-size window remembers only its position. Set it before the
        /// window is shown.
        /// </summary>
        [DefaultValue(null)]
        public string RememberBoundsKey { get; set; }

        /// <inheritdoc/>
        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);

            // (Over a window that is always on top, a window whose handle was there before its owner was set lay behind it.)
            if (PopupSupport.ShouldBeTopMost(this))
                TopMost = true;

            // A place learned for the monitors as they are now (it is that of the home, also when the window was closed on another monitor).
            StartMonitorMemory();

            WindowHomeMemory.Place home;

            if (RestorePlaceAfterMonitorChange && !string.IsNullOrEmpty(RememberBoundsKey) && _home.TryGet(WindowHomeMemory.GetMonitors(), out home))
            {
                RestorePlacement(new WindowPlacementStore.Placement { Bounds = home.Bounds, Maximized = home.Maximized });
                StartViewSize();

                return;
            }

            if (!string.IsNullOrEmpty(RememberBoundsKey)
                && WindowPlacementStore.TryLoad(RememberBoundsKey, WindowPlacementStore.GetWorkingAreas(), out WindowPlacementStore.Placement placement))
            {
                RestorePlacement(placement);
                StartViewSize();

                return;
            }

            CenterOverOwner();
            StartViewSize();
        }

        // A window that opens over another one (Show(owner), ShowDialog(owner)) is centred over it, not on the screen.
        private void CenterOverOwner()
        {
            if (Owner == null || StartPosition != FormStartPosition.CenterScreen || Owner.WindowState == FormWindowState.Minimized)
                return;

            Rectangle area = Screen.FromControl(Owner).WorkingArea;
            Rectangle owner = Owner.Bounds;
            int x = owner.X + (owner.Width - Width) / 2;
            int y = owner.Y + (owner.Height - Height) / 2;

            Location = new Point(
                Math.Max(area.Left, Math.Min(x, area.Right - Width)),
                Math.Max(area.Top, Math.Min(y, area.Bottom - Height)));
        }

        private void RestorePlacement(WindowPlacementStore.Placement placement)
        {
            Rectangle bounds = placement.Bounds;

            StartPosition = FormStartPosition.Manual;

            if (_isFixedSize)
                Location = bounds.Location;
            else
                Bounds = bounds;

            if (placement.Maximized && _canMaximize && !_isFixedSize)
                WindowState = FormWindowState.Maximized;
        }

        /// <inheritdoc/>
        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            base.OnFormClosed(e);

            // A view that is shown at the close keeps what the user made of it.
            if (_viewName != null)
                LeaveViewSize();

            if (string.IsNullOrEmpty(RememberBoundsKey))
                return;

            // Not while the monitors have just changed: the window lies where the system put it, not where its place is.
            if (RestorePlaceAfterMonitorChange && !_home.IsSettled(WindowHomeMemory.Now(), MonitorSettleTime))
                return;

            GetOwnPlace(out Rectangle bounds, out bool maximized);

            WindowPlacementStore.Save(RememberBoundsKey, bounds, maximized);
            RememberPlaceAtClose();
        }
    }
}
