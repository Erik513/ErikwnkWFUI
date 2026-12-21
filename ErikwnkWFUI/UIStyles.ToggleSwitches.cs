using System;
using System.Drawing;
using ErikwnkWFUI.Controls;
using ErikwnkWFUI.Factories;
using ErikwnkWFUI.Styles;

namespace ErikwnkWFUI
{
    public static partial class UIStyles
    {
        /// <summary>iOS-style on/off <see cref="Controls.ToggleSwitch"/>es: <c>CreateStandard</c> is gray while it is on, <c>CreatePrimary</c> follows the accent, and <c>colors:</c> takes the colors of a set.</summary>
        public static class ToggleSwitches
        {
            /// <summary>A switch that is gray while it is on, or in the colors of a color set.</summary>
            /// <param name="isChecked">Whether it starts on.</param>
            /// <param name="tooltipChecked">The tooltip while it is on (none when left out).</param>
            /// <param name="tooltipUnchecked">The tooltip while it is off (none when left out).</param>
            /// <param name="colors">A color set for the switch while it is on: one of <c>UIStyles.Colors.Sets</c>, <c>UIStyles.Colors.CreateSet(color)</c> or simply a <see cref="Color"/>; its <c>Hover</c> color is the main color. Null (the default) is gray.</param>
            /// <param name="size">The size of the switch; 45 x 25 when left out (35 x 20 is small, 55 x 30 large).</param>
            public static ToggleSwitch CreateStandard(
                bool isChecked = true,
                string tooltipChecked = null,
                string tooltipUnchecked = null,
                UIColorSet colors = null,
                Size? size = null)
            {
                return UIToggleSwitchFactory.CreateStandard(
                    isChecked,
                    tooltipChecked,
                    tooltipUnchecked,
                    colors,
                    size);
            }

            /// <summary>A switch with tooltips that are asked again whenever the language changes (<see cref="UIStyles.LocalizeTooltip(ToggleSwitch, Func{string}, Func{string})"/>), gray while on or in the colors of a set.</summary>
            public static ToggleSwitch CreateStandard(
                bool isChecked,
                Func<string> tooltipChecked,
                Func<string> tooltipUnchecked,
                UIColorSet colors = null,
                Size? size = null)
            {
                if (tooltipChecked == null)
                    throw new ArgumentNullException(nameof(tooltipChecked));

                if (tooltipUnchecked == null)
                    throw new ArgumentNullException(nameof(tooltipUnchecked));

                return UIStyles.LocalizeTooltip(CreateStandard(isChecked, tooltipChecked(), tooltipUnchecked(), colors, size), tooltipChecked, tooltipUnchecked);
            }

            /// <summary>Same, in the accent while on, with tooltips that follow the language.</summary>
            public static ToggleSwitch CreatePrimary(
                bool isChecked,
                Func<string> tooltipChecked,
                Func<string> tooltipUnchecked,
                Size? size = null)
            {
                if (tooltipChecked == null)
                    throw new ArgumentNullException(nameof(tooltipChecked));

                if (tooltipUnchecked == null)
                    throw new ArgumentNullException(nameof(tooltipUnchecked));

                return UIStyles.LocalizeTooltip(CreatePrimary(isChecked, tooltipChecked(), tooltipUnchecked(), size), tooltipChecked, tooltipUnchecked);
            }

            /// <summary>Same, but the switch follows the theme accent while it is on (the other parameters as there).</summary>
            public static ToggleSwitch CreatePrimary(
                bool isChecked = true,
                string tooltipChecked = null,
                string tooltipUnchecked = null,
                Size? size = null)
            {
                return UIToggleSwitchFactory.CreatePrimary(
                    isChecked,
                    tooltipChecked,
                    tooltipUnchecked,
                    size);
            }
        }
    }
}
