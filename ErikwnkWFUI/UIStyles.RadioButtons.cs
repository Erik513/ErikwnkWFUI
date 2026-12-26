using System;
using System.Linq;
using System.Windows.Forms;
using ErikwnkWFUI.Controls;
using ErikwnkWFUI.Factories;
using ErikwnkWFUI.Styles;

namespace ErikwnkWFUI
{
    public static partial class UIStyles
    {
        /// <summary>
        /// Themed <see cref="RadioButton"/>s, drawn by the library: <see cref="CreateStandard"/> (neutral gray when selected) and
        /// <see cref="CreatePrimary"/> (the accent color), each also as a label-less <see cref="CreateStandardCompact"/> /
        /// <see cref="CreatePrimaryCompact"/>. A color set can be given to any of the standard ones. Hover, pressed, keyboard
        /// focus and disabled are built in. Radio buttons with the same parent form one group: put each group in its own panel.
        /// </summary>
        public static class RadioButtons
        {
            /// <param name="text">The label next to the button.</param>
            /// <param name="isChecked">Whether the button starts selected (the others of its group are cleared).</param>
            /// <param name="colors">
            /// The colors of the selected button (rest, hovered, pressed), for example one of <c>UIStyles.Colors.Sets</c>; left out,
            /// the neutral gray. The dot and the hover and pressed looks follow from the set.
            /// </param>
            public static ErikwnkWFUI.Controls.RadioButton CreateStandard(
                string text = "",
                bool isChecked = false,
                UIColorSet colors = null)
            {
                return UIRadioButtonFactory.CreateStandard(text, isChecked, colors);
            }

            /// <summary>Like <see cref="CreateStandard"/> but with the button filled in the current accent instead of the neutral gray - mirrors <see cref="CheckBoxes.CreatePrimary"/>.</summary>
            public static ErikwnkWFUI.Controls.RadioButton CreatePrimary(
                string text = "",
                bool isChecked = false)
            {
                return UIRadioButtonFactory.CreatePrimary(text, isChecked);
            }

            /// <summary>
            /// A whole group from its texts: the buttons one under the other (or side by side), with the group that knows the choice.
            /// </summary>
            /// <param name="texts">One text per button.</param>
            /// <param name="selectedIndex">The button that is chosen at the start; -1 for none.</param>
            /// <param name="orientation">Vertical (the default): one under the other; Horizontal: side by side.</param>
            /// <param name="colors">A color set for the chosen button; left out, the neutral gray.</param>
            public static Controls.RadioPanel CreateGroupStandard(
                string[] texts,
                int selectedIndex = 0,
                Orientation orientation = Orientation.Vertical,
                UIColorSet colors = null)
            {
                return Panel(texts, selectedIndex, orientation, text => CreateStandard(text, false, colors));
            }

            /// <summary>Like <see cref="CreateGroupStandard(string[],int,Orientation,UIColorSet)"/> in the current accent.</summary>
            public static Controls.RadioPanel CreateGroupPrimary(
                string[] texts,
                int selectedIndex = 0,
                Orientation orientation = Orientation.Vertical)
            {
                return Panel(texts, selectedIndex, orientation, text => CreatePrimary(text));
            }

            /// <summary>
            /// A group with a button for every value of an enum; <c>SelectedValue</c> reads and sets the value itself.
            /// </summary>
            /// <typeparam name="T">The enum.</typeparam>
            /// <param name="text">The text of a value (asked again when the language changes); left out, the name of the value.</param>
            /// <param name="selected">The value that is chosen at the start; left out, the first one.</param>
            /// <param name="orientation">Vertical (the default): one under the other; Horizontal: side by side.</param>
            /// <param name="colors">A color set for the chosen button; left out, the neutral gray.</param>
            public static Controls.EnumRadioPanel<T> CreateGroupStandard<T>(
                Func<T, string> text = null,
                T? selected = null,
                Orientation orientation = Orientation.Vertical,
                UIColorSet colors = null) where T : struct, Enum
            {
                return EnumPanel(text, selected, orientation, caption => CreateStandard(caption, false, colors));
            }

            /// <summary>Like <c>CreateGroupStandard</c> for an enum in the current accent.</summary>
            /// <typeparam name="T">The enum.</typeparam>
            public static Controls.EnumRadioPanel<T> CreateGroupPrimary<T>(
                Func<T, string> text = null,
                T? selected = null,
                Orientation orientation = Orientation.Vertical) where T : struct, Enum
            {
                return EnumPanel(text, selected, orientation, caption => CreatePrimary(caption));
            }

            private static Controls.RadioPanel Panel(string[] texts, int selectedIndex, Orientation orientation, Func<string, System.Windows.Forms.RadioButton> create)
            {
                if (texts == null)
                    throw new ArgumentNullException(nameof(texts));

                var panel = new Controls.RadioPanel(texts.Select(create), orientation);
                panel.SelectedIndex = selectedIndex;

                return panel;
            }

            private static Controls.EnumRadioPanel<T> EnumPanel<T>(Func<T, string> text, T? selected, Orientation orientation, Func<string, System.Windows.Forms.RadioButton> create)
                where T : struct, Enum
            {
                T[] values = Enum.GetValues(typeof(T)).Cast<T>().Distinct().ToArray();
                var panel = new Controls.EnumRadioPanel<T>(values, text, values.Select(value => create(text == null ? value.ToString() : text(value))), orientation);

                if (values.Length > 0)
                    panel.SelectedValue = selected ?? values[0];

                return panel;
            }

            /// <summary>A button without a label, 25 x 25 (for table cells and the like).</summary>
            /// <inheritdoc cref="CreateStandard"/>
            public static ErikwnkWFUI.Controls.RadioButton CreateStandardCompact(
                bool isChecked = false,
                UIColorSet colors = null)
            {
                return UIRadioButtonFactory.CreateStandardCompact(isChecked, colors);
            }

            /// <summary>Like <see cref="CreateStandardCompact"/> but in the current accent - the compact counterpart to <see cref="CreatePrimary"/>.</summary>
            public static ErikwnkWFUI.Controls.RadioButton CreatePrimaryCompact(
                bool isChecked = false)
            {
                return UIRadioButtonFactory.CreatePrimaryCompact(isChecked);
            }
        }
    }
}
