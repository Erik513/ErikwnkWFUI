using System.Drawing;
using ErikwnkWFUI.Styles;

namespace ErikwnkWFUI.Controls
{
    /// <summary>What a progress bar or ring says about the task, besides how far it is.</summary>
    public enum ProgressFillState
    {
        /// <summary>The task runs as it should; the bar has its own color (the default).</summary>
        Normal,

        /// <summary>Something went wrong: the fill is red.</summary>
        Error,

        /// <summary>The task waits: the fill is yellow.</summary>
        Paused
    }

    internal static class ProgressStateColors
    {
        // The red or yellow of the library, moved just far enough to stand out from the track; Empty for Normal.
        public static Color Of(ProgressFillState state, Color track)
        {
            if (state == ProgressFillState.Normal)
                return Color.Empty;

            UIColorSet set = state == ProgressFillState.Error ? UIStyles.Colors.Sets.Red : UIStyles.Colors.Sets.Yellow;

            return UIColors.EnsureContrast(set.Hover, track, ProgressBarPainting.FillContrast);
        }
    }
}
