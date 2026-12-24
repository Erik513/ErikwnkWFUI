using System;
using System.Windows.Forms;

namespace ErikwnkWFUI
{
    /// <summary>
    /// Runs an action once, a while after the last call of <see cref="Schedule"/>: saving after a number box has settled, searching after the
    /// typing has stopped. On the windows' thread. Made by <c>UIStyles.Debounce</c>; dispose it with the window that uses it.
    /// </summary>
    public sealed class Debouncer : IDisposable
    {
        private readonly Action _action;
        private readonly Timer _timer;

        internal Debouncer(Action action, int milliseconds)
        {
            _action = action ?? throw new ArgumentNullException(nameof(action));
            _timer = new Timer { Interval = Math.Max(1, milliseconds) };
            _timer.Tick += (sender, e) => Flush();
        }

        /// <summary>Whether a run is waiting.</summary>
        public bool IsPending
        {
            get { return _timer.Enabled; }
        }

        /// <summary>Asks for a run; a call before it has happened starts the waiting again.</summary>
        public void Schedule()
        {
            _timer.Stop();
            _timer.Start();
        }

        /// <summary>Runs now what is waiting, say when the window closes. Nothing where nothing waits.</summary>
        public void Flush()
        {
            if (!_timer.Enabled)
                return;

            _timer.Stop();
            _action();
        }

        /// <summary>Drops what is waiting.</summary>
        public void Cancel()
        {
            _timer.Stop();
        }

        /// <summary>Drops what is waiting and gives the timer back.</summary>
        public void Dispose()
        {
            _timer.Dispose();
        }
    }
}
