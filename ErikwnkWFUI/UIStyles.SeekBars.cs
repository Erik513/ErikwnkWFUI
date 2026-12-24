using System;
using System.Drawing;
using ErikwnkCore;
using ErikwnkWFUI.Controls;
using ErikwnkWFUI.Factories;
using ErikwnkWFUI.Styles;

namespace ErikwnkWFUI
{
    public static partial class UIStyles
    {
        /// <summary>
        /// A time as a player writes it: "3:07", "0:05", and "1:03:05" from one hour on; a negative time is "0:00". The same text the
        /// <see cref="Controls.SeekBar"/> uses, for a duration column in a list or an info panel.
        /// </summary>
        public static string FormatTime(TimeSpan time)
        {
            if (time < TimeSpan.Zero)
                time = TimeSpan.Zero;

            int hours = (int)time.TotalHours;

            return hours > 0
                ? string.Format(System.Globalization.CultureInfo.InvariantCulture, "{0}:{1:00}:{2:00}", hours, time.Minutes, time.Seconds)
                : string.Format(System.Globalization.CultureInfo.InvariantCulture, "{0}:{1:00}", time.Minutes, time.Seconds);
        }

        /// <summary>
        /// A <see cref="Controls.SeekBar"/> for audio: the position in a track as a slider with the time beside it ("0:00 / 3:07"). Feed
        /// <see cref="Controls.SeekBar.Duration"/> and <see cref="Controls.SeekBar.Position"/> from the player and react to
        /// <see cref="Controls.SeekBar.PositionChanged"/> (the user seeks), or couple a player that implements <c>IAudioPosition</c> with <c>Target</c>.
        /// </summary>
        public static class SeekBars
        {
            /// <summary>A seek bar with a gray slider, or one in the color of a color set.</summary>
            /// <param name="colors">A color set for the slider and its popup: one of <c>UIStyles.Colors.Sets</c>, <c>UIStyles.Colors.CreateSet(color)</c> or simply a <see cref="System.Drawing.Color"/>; null (the default) is gray.</param>
            /// <param name="size">The size of the control; 300 x 24 when left out.</param>
            /// <param name="showTime">Whether the time is written beside the bar (<see cref="Controls.SeekBar.ShowTime"/>). On by default.</param>
            /// <param name="target">A player to couple at once (<see cref="Controls.SeekBar.Target"/>). Null (the default): not coupled.</param>
            public static SeekBar CreateStandard(UIColorSet colors = null, Size? size = null, bool showTime = true, IAudioPosition target = null)
            {
                return UISeekBarFactory.CreateStandard(colors, size, showTime, target);
            }

            /// <summary>Same, but the slider and its popup follow the theme accent (<paramref name="size"/>, <paramref name="showTime"/> and <paramref name="target"/> as there).</summary>
            public static SeekBar CreatePrimary(Size? size = null, bool showTime = true, IAudioPosition target = null)
            {
                return UISeekBarFactory.CreatePrimary(size, showTime, target);
            }
        }
    }
}
