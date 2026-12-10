using System.Drawing;
using ErikwnkWFUI.Forms;
using ErikwnkWFUI.Styles;

namespace ErikwnkWFUI.Factories
{
    internal static class UIInfoPopupFactory
    {
        public static InfoPopupForm CreateStandard(
            UIColorSet colors = null,
            Size? fixedSize = null,
            PopupTransparency transparency = PopupTransparency.Medium,
            PopupDuration duration = PopupDuration.Medium,
            PopupDelay delay = PopupDelay.Medium,
            bool stayWhileHovered = false)
        {
            InfoPopupForm popup = new InfoPopupForm { Colors = colors, Transparency = transparency, Duration = duration, Delay = delay, StayWhileHovered = stayWhileHovered };

            if (fixedSize.HasValue)
                popup.FixedSize = fixedSize.Value;

            return popup;
        }

        // The Standard one in the current accent - the primary color set.
        public static InfoPopupForm CreatePrimary(
            Size? fixedSize = null,
            PopupTransparency transparency = PopupTransparency.Medium,
            PopupDuration duration = PopupDuration.Medium,
            PopupDelay delay = PopupDelay.Medium,
            bool stayWhileHovered = false)
        {
            InfoPopupForm popup = CreateStandard(null, fixedSize, transparency, duration, delay, stayWhileHovered);
            popup.FollowColors(() => UIColors.PrimarySet);

            return popup;
        }
    }
}
