using System;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using ErikwnkWFUI.Controls;

namespace ErikwnkWFUI
{
    /// <summary>Shorter ways to lay out a row or column of controls (any <see cref="System.Windows.Forms.FlowLayoutPanel"/>).</summary>
    public static class FlowLayoutExtensions
    {
        private static readonly ConditionalWeakTable<System.Windows.Forms.FlowLayoutPanel, FlowSpacing> Spacings =
            new ConditionalWeakTable<System.Windows.Forms.FlowLayoutPanel, FlowSpacing>();

        /// <summary>
        /// Keeps the same room between the controls of the panel, those added later too, and none around them: the panel sets their
        /// <see cref="Control.Margin"/>. <paramref name="pixels"/> are taken as they are (scale them for the screen where that matters).
        /// A panel that wraps also keeps the room between its lines; the last control of each of its lines has it behind it as well.
        /// </summary>
        public static void SetSpacing(this System.Windows.Forms.FlowLayoutPanel panel, int pixels)
        {
            if (panel == null)
                throw new ArgumentNullException(nameof(panel));

            if (pixels < 0)
                throw new ArgumentOutOfRangeException(nameof(pixels));

            FlowSpacing spacing = Spacings.GetValue(panel, key => new FlowSpacing(key));
            spacing.Pixels = pixels;
            spacing.Apply();
        }
    }
}
