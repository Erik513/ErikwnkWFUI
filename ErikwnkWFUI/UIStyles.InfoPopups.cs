using System.Drawing;
using ErikwnkWFUI.Factories;
using ErikwnkWFUI.Styles;

namespace ErikwnkWFUI
{
    public static partial class UIStyles
    {
        /// <summary>A small, borderless popup with extra info next to a control or the mouse: blocks of an optional header and an optional text. Set its content, then show it. Reuse one popup for many show calls.</summary>
        public static class InfoPopups
        {
            /// <summary>
            /// With true every tooltip the library shows (symbol buttons, switches, text fields, tabs, the title bar, <c>UIStyles.ToolTips</c>)
            /// is an info popup instead. Off by default; set it at the start of the program. A tooltip the program made itself is taken over
            /// with <see cref="TakeOver"/>. The tooltips of cut-off cells in lists and tables stay as they are.
            /// </summary>
            public static bool ReplaceToolTips
            {
                get { return Helpers.InfoToolTips.Everywhere; }
                set { Helpers.InfoToolTips.Everywhere = value; }
            }

            /// <summary>Shows the texts of this tooltip as info popups from now on, whatever <see cref="ReplaceToolTips"/> says.</summary>
            public static void TakeOver(System.Windows.Forms.ToolTip toolTip)
            {
                if (toolTip == null)
                    throw new System.ArgumentNullException(nameof(toolTip));

                Helpers.InfoToolTips.TakeOver(toolTip);
            }

            /// <summary>A popup in the neutral gray.</summary>
            /// <param name="colors">
            /// A color set for the background and the text instead of the neutral gray: one of
            /// <c>UIStyles.Colors.Sets</c>, <c>UIStyles.Colors.CreateSet(color)</c> or simply a
            /// <see cref="Color"/>.
            /// </param>
            /// <param name="fixedSize">A client size the popup keeps whatever its content, with the content centered (a short value that changes while shown, like a percentage over a slider); none sizes it to the content.</param>
            /// <param name="transparency">How see-through the popup is; medium by default.</param>
            /// <param name="duration">How long the popup stays before it hides itself (3, 5 or 8 seconds); medium by default. Every show call starts the time again.</param>
            /// <param name="delay">How long a delayed show (hover) waits before the popup appears: not at all, 0.2, 0.4 (the default) or 0.8 seconds.</param>
            /// <param name="stayWhileHovered">Whether a popup attached with <c>AttachTo</c> stays as long as the mouse rests on the control, past <paramref name="duration"/> (<see cref="ErikwnkWFUI.Forms.InfoPopupForm.StayWhileHovered"/>). Off by default.</param>
            public static ErikwnkWFUI.Forms.InfoPopupForm CreateStandard(UIColorSet colors = null, Size? fixedSize = null, ErikwnkWFUI.Forms.PopupTransparency transparency = ErikwnkWFUI.Forms.PopupTransparency.Medium, ErikwnkWFUI.Forms.PopupDuration duration = ErikwnkWFUI.Forms.PopupDuration.Medium, ErikwnkWFUI.Forms.PopupDelay delay = ErikwnkWFUI.Forms.PopupDelay.Medium, bool stayWhileHovered = false)
            {
                return UIInfoPopupFactory.CreateStandard(colors, fixedSize, transparency, duration, delay, stayWhileHovered);
            }

            /// <summary>Like <see cref="CreateStandard"/> but in the current accent color instead of the neutral gray - mirrors <see cref="Buttons.CreatePrimary"/>.</summary>
            public static ErikwnkWFUI.Forms.InfoPopupForm CreatePrimary(Size? fixedSize = null, ErikwnkWFUI.Forms.PopupTransparency transparency = ErikwnkWFUI.Forms.PopupTransparency.Medium, ErikwnkWFUI.Forms.PopupDuration duration = ErikwnkWFUI.Forms.PopupDuration.Medium, ErikwnkWFUI.Forms.PopupDelay delay = ErikwnkWFUI.Forms.PopupDelay.Medium, bool stayWhileHovered = false)
            {
                return UIInfoPopupFactory.CreatePrimary(fixedSize, transparency, duration, delay, stayWhileHovered);
            }
        }
    }
}
