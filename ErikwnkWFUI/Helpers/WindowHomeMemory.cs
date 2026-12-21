using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace ErikwnkWFUI.Helpers
{
    /// <summary>One monitor as the window memory sees it.</summary>
    internal struct MonitorInfo
    {
        public Rectangle Bounds;
        public Rectangle WorkingArea;
        public string DeviceName;
    }

    /// <summary>
    /// The place of a window for each constellation of monitors (the "home" it goes back to when a monitor that went away - overheating, a
    /// cable - is there again), and the rules for when a place may be learned. No UI in here, so the rules can be tested.
    /// </summary>
    internal sealed class WindowHomeMemory
    {
        internal struct Place
        {
            public Rectangle Bounds;
            public bool Maximized;
        }

        // Where the monitors come from; the seam of the tests (null: the screens of the system).
        internal static Func<MonitorInfo[]> MonitorSource;

        private readonly Dictionary<string, Place> _places = new Dictionary<string, Place>();
        private long _changedAt = long.MinValue / 2;

        /// <summary>A clock in milliseconds that does not wrap (Environment.TickCount does after 25 days).</summary>
        internal static long Now()
        {
            return System.Diagnostics.Stopwatch.GetTimestamp() * 1000 / System.Diagnostics.Stopwatch.Frequency;
        }

        internal static MonitorInfo[] GetMonitors()
        {
            if (MonitorSource != null)
                return MonitorSource();

            return Screen.AllScreens.Select(screen => new MonitorInfo
            {
                Bounds = screen.Bounds,
                WorkingArea = screen.WorkingArea,
                DeviceName = screen.DeviceName
            }).ToArray();
        }

        /// <summary>The constellation by the bounds of the monitors, whatever their order: "x,y,w,h" each, joined by "|".</summary>
        internal static string KeyOf(IEnumerable<MonitorInfo> monitors)
        {
            return "B:" + string.Join("|", monitors
                .Select(monitor => monitor.Bounds)
                .OrderBy(bounds => bounds.X).ThenBy(bounds => bounds.Y)
                .Select(bounds => string.Format(CultureInfo.InvariantCulture, "{0},{1},{2},{3}", bounds.X, bounds.Y, bounds.Width, bounds.Height)));
        }

        /// <summary>The weaker constellation by the names of the devices, for a monitor that comes back in another resolution or scale.</summary>
        internal static string DeviceKeyOf(IEnumerable<MonitorInfo> monitors)
        {
            return "D:" + string.Join("|", monitors.Select(monitor => monitor.DeviceName ?? "").OrderBy(name => name, StringComparer.Ordinal));
        }

        internal void Remember(IEnumerable<MonitorInfo> monitors, Place place)
        {
            MonitorInfo[] list = monitors.ToArray();

            _places[KeyOf(list)] = place;
            _places[DeviceKeyOf(list)] = place;
        }

        /// <summary>The place for this constellation, when there is one and it can still be reached; the exact constellation first, then the one by device names.</summary>
        internal bool TryGet(IEnumerable<MonitorInfo> monitors, out Place place)
        {
            MonitorInfo[] list = monitors.ToArray();
            Rectangle[] areas = list.Select(monitor => monitor.WorkingArea).ToArray();

            foreach (string key in new[] { KeyOf(list), DeviceKeyOf(list) })
            {
                if (_places.TryGetValue(key, out place) && WindowPlacementStore.IsReachable(place.Bounds, areas))
                    return true;
            }

            place = new Place();

            return false;
        }

        /// <summary>The monitor that has most of the rectangle (the nearest when none has any).</summary>
        internal static MonitorInfo MonitorOf(Rectangle bounds, IEnumerable<MonitorInfo> monitors)
        {
            MonitorInfo best = new MonitorInfo();
            long bestArea = -1;
            long bestDistance = long.MaxValue;
            Point center = new Point(bounds.X + bounds.Width / 2, bounds.Y + bounds.Height / 2);

            foreach (MonitorInfo monitor in monitors)
            {
                Rectangle common = Rectangle.Intersect(bounds, monitor.Bounds);
                long area = (long)common.Width * common.Height;
                long dx = center.X - Math.Max(monitor.Bounds.Left, Math.Min(center.X, monitor.Bounds.Right));
                long dy = center.Y - Math.Max(monitor.Bounds.Top, Math.Min(center.Y, monitor.Bounds.Bottom));
                long distance = dx * dx + dy * dy;

                if (area > bestArea || (area == bestArea && area <= 0 && distance < bestDistance))
                {
                    best = monitor;
                    bestArea = area;
                    bestDistance = distance;
                }
            }

            return best;
        }

        /// <summary>The monitors changed at this time (milliseconds): what moves in the next while is the system's doing, not the user's.</summary>
        internal void MarkChanged(long now)
        {
            _changedAt = now;
        }

        /// <summary>Whether a place may be learned now: the monitors have been as they are for <paramref name="settleMs"/> milliseconds.</summary>
        internal bool IsSettled(long now, int settleMs)
        {
            return now - _changedAt >= settleMs;
        }

        // The places as text, a line each ("key", a tab, "x;y;w;h;maximized"), to keep them in a file.
        internal string Serialize()
        {
            StringBuilder text = new StringBuilder();

            foreach (KeyValuePair<string, Place> entry in _places)
            {
                Place place = entry.Value;
                text.Append(entry.Key).Append('\t').Append(string.Format(CultureInfo.InvariantCulture, "{0};{1};{2};{3};{4}",
                    place.Bounds.X, place.Bounds.Y, place.Bounds.Width, place.Bounds.Height, place.Maximized ? 1 : 0)).Append('\n');
            }

            return text.ToString();
        }

        internal void Load(string text)
        {
            if (string.IsNullOrEmpty(text))
                return;

            foreach (string line in text.Split('\n'))
            {
                try
                {
                    string[] halves = line.TrimEnd('\r').Split('\t');

                    if (halves.Length != 2)
                        continue;

                    int[] numbers = halves[1].Split(';').Select(part => int.Parse(part, CultureInfo.InvariantCulture)).ToArray();

                    if (numbers.Length == 5 && numbers[2] > 0 && numbers[3] > 0)
                        _places[halves[0]] = new Place { Bounds = new Rectangle(numbers[0], numbers[1], numbers[2], numbers[3]), Maximized = numbers[4] == 1 };
                }
                catch (FormatException)
                {
                }
            }
        }
    }
}
