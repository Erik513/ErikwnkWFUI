using System.Drawing;
using ErikwnkCore;
using ErikwnkWFUI.Controls;
using ErikwnkWFUI.Styles;

namespace ErikwnkWFUI.Factories
{
    internal static class UISeekBarFactory
    {
        public static SeekBar CreateStandard(UIColorSet colors = null, Size? size = null, bool showTime = true, IAudioPosition target = null)
        {
            SeekBar bar = new SeekBar { Colors = colors };

            return Configure(bar, size, showTime, target);
        }

        public static SeekBar CreatePrimary(Size? size = null, bool showTime = true, IAudioPosition target = null)
        {
            SeekBar bar = new SeekBar();
            bar.FollowColors(() => UIColors.PrimarySet);

            return Configure(bar, size, showTime, target);
        }

        private static SeekBar Configure(SeekBar bar, Size? size, bool showTime, IAudioPosition target)
        {
            if (size.HasValue)
                bar.Size = size.Value;

            bar.ShowTime = showTime;

            if (target != null)
                bar.Target = target;

            return bar;
        }
    }
}
