using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using ErikwnkWFUI.Helpers;

namespace ErikwnkWFUI.Forms
{
    // A monitor that goes away (overheating, a cable) and comes back: the system moves the windows to the monitors that are left and does not
    // move them back. The window remembers its place for each constellation of monitors and goes back to it when the constellation is as it was.
    public partial class AppForm
    {
        private const int WmDisplayChange = 0x007E;
        private const int WmEnterSizeMove = 0x0231;
        private const int WmExitSizeMove = 0x0232;

        private readonly WindowHomeMemory _home = new WindowHomeMemory();
        private Timer _rememberTimer;
        private Timer _restoreTimer;
        private string _keyWhenMoved;
        private bool _userMoving;
        private FormWindowState _lastState;
        private bool _placesLoaded;
        private int _restoreRuns;

        /// <summary>
        /// Whether the window goes back to its place when a monitor that went away is there again (the system moves the windows to the
        /// other monitors and leaves them there). The place is learned for each constellation of monitors from what the user does (a drag, a resize
        /// with the mouse, maximizing and restoring), not from a size the program sets in code; with <see cref="RememberBoundsKey"/> it is kept
        /// between runs too, and the place at the close counts as the last one. True by default.
        /// </summary>
        [DefaultValue(true)]
        public bool RestorePlaceAfterMonitorChange { get; set; } = true;

        /// <summary>Milliseconds after a change of the monitors in which nothing is learned (what moves then is the system's doing). 4000 by default.</summary>
        [DefaultValue(4000)]
        public int MonitorSettleTime { get; set; } = 4000;

        /// <summary>Milliseconds from a change of the monitors to the first try to go back (the system needs a moment to place the windows). 1500 by default.</summary>
        [DefaultValue(1500)]
        public int MonitorRestoreDelay { get; set; } = 1500;

        /// <summary>How many times, one <see cref="MonitorRestoreDelay"/> apart, the window tries to go back after a change. 2 by default.</summary>
        [DefaultValue(2)]
        public int MonitorRestoreAttempts { get; set; } = 2;

        // Whether the place of the window may be learned or kept: it is shown, normal or maximized, and the monitors have been as they are for a while.
        private bool CanLearnPlace(bool ignoreSettleTime)
        {
            return RestorePlaceAfterMonitorChange && IsHandleCreated && Visible && !FullScreen && WindowState != FormWindowState.Minimized
                && (ignoreSettleTime || _home.IsSettled(WindowHomeMemory.Now(), MonitorSettleTime));
        }

        private void StartMonitorMemory()
        {
            if (_rememberTimer != null)
                return;

            _rememberTimer = new Timer { Interval = 1000 };
            _rememberTimer.Tick += delegate
            {
                _rememberTimer.Stop();
                LearnPlace(false, _keyWhenMoved);
            };

            _restoreTimer = new Timer { Interval = MonitorRestoreDelay };
            _restoreTimer.Tick += delegate
            {
                RestorePlace();

                if (++_restoreRuns >= MonitorRestoreAttempts)
                    _restoreTimer.Stop();
            };

            if (!string.IsNullOrEmpty(RememberBoundsKey) && !_placesLoaded)
            {
                _home.Load(WindowPlacementStore.LoadPlaces(RememberBoundsKey));
                _placesLoaded = true;
            }
        }

        private void StopMonitorMemory()
        {
            if (_rememberTimer != null)
                _rememberTimer.Dispose();

            if (_restoreTimer != null)
                _restoreTimer.Dispose();

            _rememberTimer = null;
            _restoreTimer = null;
        }

        /// <inheritdoc/>
        protected override void OnSizeChanged(EventArgs e)
        {
            HideContentForResize();
            base.OnSizeChanged(e);

            // Only a change of the state (maximized, normal) is the user's here: a size the program sets in code is not learned, a drag or a resize
            // with the mouse is (see WM_EXITSIZEMOVE).
            if (WindowState != _lastState)
            {
                _lastState = WindowState;
                ScheduleLearning();
            }
        }

        // The place is learned when the window has stayed for a second.
        private void ScheduleLearning()
        {
            if (_rememberTimer == null || _userMoving || !CanLearnPlace(false))
                return;

            _keyWhenMoved = WindowHomeMemory.KeyOf(WindowHomeMemory.GetMonitors());
            _rememberTimer.Stop();
            _rememberTimer.Start();
        }

        /// <summary>Whether a place is about to be learned (the window changed its state a moment ago).</summary>
        internal bool IsLearningScheduled
        {
            get { return _rememberTimer != null && _rememberTimer.Enabled; }
        }

        // Keeps the place at the close, so that the next start has the place of the window as it was closed.
        private void RememberPlaceAtClose()
        {
            if (!RestorePlaceAfterMonitorChange || FullScreen || !_home.IsSettled(WindowHomeMemory.Now(), MonitorSettleTime))
                return;

            MonitorInfo[] monitors = WindowHomeMemory.GetMonitors();
            GetOwnPlace(out Rectangle bounds, out bool maximized);

            if (!WindowPlacementStore.IsReachable(bounds, System.Linq.Enumerable.ToArray(System.Linq.Enumerable.Select(monitors, monitor => monitor.WorkingArea))))
                return;

            _home.Remember(monitors, new WindowHomeMemory.Place { Bounds = bounds, Maximized = maximized });

            if (!string.IsNullOrEmpty(RememberBoundsKey))
                WindowPlacementStore.SavePlaces(RememberBoundsKey, _home.Serialize());
        }

        // The window message in the first place: the monitors changed (before the system tells the program), or the user starts / ends a drag.
        private void HandleMonitorMessage(ref Message m)
        {
            if (_rememberTimer == null)
                return;

            if (m.Msg == WmDisplayChange)
            {
                _home.MarkChanged(WindowHomeMemory.Now());
                _rememberTimer.Stop();
                _restoreRuns = 0;
                _restoreTimer.Interval = Math.Max(1, MonitorRestoreDelay);
                _restoreTimer.Stop();

                if (RestorePlaceAfterMonitorChange)
                    _restoreTimer.Start();
            }
            else if (m.Msg == WmEnterSizeMove)
            {
                _userMoving = true;
                _rememberTimer.Stop();
            }
            else if (m.Msg == WmExitSizeMove)
            {
                _userMoving = false;

                // What the user did is learned at once, also in the moments after a change of the monitors.
                BeginInvoke(new Action(() => LearnPlace(true, WindowHomeMemory.KeyOf(WindowHomeMemory.GetMonitors()))));
            }
        }

        // Learns the place of the window for the monitors as they are - when they are still as they were when the window moved.
        internal void LearnPlace(bool ignoreSettleTime, string keyWhenMoved)
        {
            // (The size of a view is not the window's place.)
            if (_viewName != null || !CanLearnPlace(ignoreSettleTime))
                return;

            MonitorInfo[] monitors = WindowHomeMemory.GetMonitors();

            if (keyWhenMoved != null && keyWhenMoved != WindowHomeMemory.KeyOf(monitors))
                return;

            bool maximized = WindowState == FormWindowState.Maximized;
            Rectangle bounds = maximized ? RestoreBounds : Bounds;

            if (!WindowPlacementStore.IsReachable(bounds, System.Linq.Enumerable.ToArray(System.Linq.Enumerable.Select(monitors, monitor => monitor.WorkingArea))))
                return;

            _home.Remember(monitors, new WindowHomeMemory.Place { Bounds = bounds, Maximized = maximized });

            if (!string.IsNullOrEmpty(RememberBoundsKey))
                WindowPlacementStore.SavePlaces(RememberBoundsKey, _home.Serialize());
        }

        // Goes back to the place that belongs to the monitors as they are now, unless the window is there already.
        internal void RestorePlace()
        {
            if (_viewName != null || IsDisposed || !RestorePlaceAfterMonitorChange || !IsHandleCreated || !Visible || FullScreen || _userMoving
                || WindowState == FormWindowState.Minimized)
                return;

            MonitorInfo[] monitors = WindowHomeMemory.GetMonitors();
            WindowHomeMemory.Place place;

            if (!_home.TryGet(monitors, out place))
                return;

            bool maximized = WindowState == FormWindowState.Maximized;
            Rectangle current = maximized ? RestoreBounds : Bounds;
            bool there = current == place.Bounds && maximized == place.Maximized
                && (!maximized || WindowHomeMemory.MonitorOf(Bounds, monitors).Bounds == WindowHomeMemory.MonitorOf(place.Bounds, monitors).Bounds);

            if (there)
                return;

            // (The window is put back for the system, not by the user: nothing learned from it.)
            _home.MarkChanged(WindowHomeMemory.Now());

            ApplyPlace(place.Bounds, place.Maximized);
        }

        // Sets the bounds, then maximizes again: a maximized window lands on the monitor its normal bounds are on.
        private void ApplyPlace(Rectangle bounds, bool maximized)
        {
            WindowState = FormWindowState.Normal;

            if (_isFixedSize)
                Location = bounds.Location;
            else
                Bounds = bounds;

            if (maximized && _canMaximize && !_isFixedSize)
                WindowState = FormWindowState.Maximized;
        }

        /// <inheritdoc/>
        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            EnableSnapping();

            if (RestorePlaceAfterMonitorChange)
                StartMonitorMemory();
        }

        /// <inheritdoc/>
        protected override void OnHandleDestroyed(EventArgs e)
        {
            StopMonitorMemory();
            base.OnHandleDestroyed(e);
        }
    }
}
