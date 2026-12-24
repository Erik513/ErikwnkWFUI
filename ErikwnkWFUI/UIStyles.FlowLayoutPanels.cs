using System.Windows.Forms;
using ErikwnkWFUI.Factories;
using ErikwnkWFUI.Styles;

namespace ErikwnkWFUI
{
    public static partial class UIStyles
    {
        /// <summary>
        /// A <see cref="FlowLayoutPanel"/> with no padding/margin, in the elevated background of the theme or transparent. It differs
        /// from the standard one in two settings: it is as big as its content (<c>AutoSize</c>; the transparent one is never smaller than a
        /// standard panel, 200 x 100, as it has always been) and does not wrap (<c>WrapContents</c> is off); both can be set again. <c>FlowDirection</c> and <c>AutoScroll</c> (scroll bars in the style of the theme) work as in the
        /// standard control. There is no frame; set <c>BorderStyle = FixedSingle</c> (a
        /// thin frame in the color of the theme) and cast the result to <c>ErikwnkWFUI.Controls.FlowLayoutPanel</c> for <c>BorderColor</c> (another color). Right-to-left layouts are not supported.
        /// </summary>
        public static class FlowLayoutPanels
        {
            /// <summary>
            /// The row of buttons at the foot of a window, docked at the bottom: <paramref name="right"/> at the right end in the order given (the last one
            /// outermost), <paramref name="left"/> alone at the left. Height, spacing and screen scaling are done; a button that grows with its text stays
            /// whole. Add it to the window after the content that fills it.
            /// </summary>
            /// <param name="right">The buttons at the right end.</param>
            /// <param name="left">A control at the left end (a button); docked to fill it takes all the room left of the buttons (a hint). None by default.</param>
            public static TableLayoutPanel CreateButtonRow(Control[] right, Control left = null)
            {
                return UIFlowLayoutPanelFactory.CreateButtonRow(right, left);
            }

            /// <summary>A flow layout panel in the elevated background of the theme (<c>UIColors.BackgroundMediumElevated</c>, the same as <see cref="Panels.CreateElevated"/>) that is as big as its content and does not wrap, without margin and padding. Follows a change of the theme. For a row of controls on a surface, use <see cref="CreateTransparent"/>.</summary>
            /// <param name="colors">A color set for the background (its basic color) instead of the elevated one: one of <c>UIStyles.Colors.Sets</c>, <c>UIStyles.Colors.CreateSet(color)</c> or simply a <see cref="System.Drawing.Color"/>.</param>
            public static FlowLayoutPanel CreateStandard(UIColorSet colors = null)
            {
                return UIFlowLayoutPanelFactory.CreateStandard(colors);
            }

            /// <summary>A flow layout panel in a very dark shade of the accent (<c>UIColors.PrimaryDarkDark</c>, the same as <see cref="Panels.CreatePrimary"/>), otherwise like <see cref="CreateStandard"/>. Follows a change of the theme and of the accent.</summary>
            public static FlowLayoutPanel CreatePrimary()
            {
                return UIFlowLayoutPanelFactory.CreatePrimary();
            }

            /// <summary>A flow layout panel in the darkest background of the theme (<c>UIColors.BackgroundDark</c>, the same as <see cref="Panels.CreateDark"/>), otherwise like <see cref="CreateStandard"/>. Follows a change of the theme.</summary>
            public static FlowLayoutPanel CreateDark()
            {
                return UIFlowLayoutPanelFactory.CreateDark();
            }

            /// <summary>A flow layout panel without a background of its own (what lies behind it shows through), otherwise like <see cref="CreateStandard"/>.</summary>
            public static FlowLayoutPanel CreateTransparent()
            {
                return UIFlowLayoutPanelFactory.CreateTransparent();
            }
        }
    }
}
