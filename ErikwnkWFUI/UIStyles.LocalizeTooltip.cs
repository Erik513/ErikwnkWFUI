using System;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using ErikwnkWFUI.Controls;
using ErikwnkWFUI.Factories;

namespace ErikwnkWFUI
{
    public static partial class UIStyles
    {
        private sealed class LocalizedTooltip
        {
            public Func<string> Text;
            public Func<string> UncheckedText;
            public ToolTip ToolTip;
        }

        private static readonly ConditionalWeakTable<Control, LocalizedTooltip> LocalizedTooltips =
            new ConditionalWeakTable<Control, LocalizedTooltip>();

        /// <summary>
        /// Gives a control a tooltip that follows the language: <paramref name="text"/> is asked now and again each time the language changes,
        /// as <see cref="Localize{T}(T, Func{string})"/> does for a caption. A button of <see cref="Buttons"/> keeps its one tooltip (and a symbol button its
        /// name for the screen reader follows), any other control gets one of its own, for its parts as well. A second call for the same control
        /// replaces the text. Returns the control, to use it in a line:
        /// <c>UIStyles.LocalizeTooltip(UIStyles.Buttons.CreateSymbol(UIStyles.Buttons.Presets.Add), () =&gt; Loc.S("add"))</c>.
        /// </summary>
        public static T LocalizeTooltip<T>(T control, Func<string> text) where T : Control
        {
            if (control == null)
                throw new ArgumentNullException(nameof(control));

            if (text == null)
                throw new ArgumentNullException(nameof(text));

            return BindTooltip(control, text, null);
        }

        /// <summary>The same for a toggle switch with a text for each of its two states.</summary>
        public static ToggleSwitch LocalizeTooltip(ToggleSwitch toggle, Func<string> whenChecked, Func<string> whenUnchecked)
        {
            if (toggle == null)
                throw new ArgumentNullException(nameof(toggle));

            if (whenChecked == null)
                throw new ArgumentNullException(nameof(whenChecked));

            if (whenUnchecked == null)
                throw new ArgumentNullException(nameof(whenUnchecked));

            return BindTooltip(toggle, whenChecked, whenUnchecked);
        }

        private static T BindTooltip<T>(T control, Func<string> text, Func<string> uncheckedText) where T : Control
        {
            if (LocalizedTooltips.TryGetValue(control, out LocalizedTooltip known))
            {
                known.Text = text;
                known.UncheckedText = uncheckedText;
                ApplyTooltip(control, known);

                return control;
            }

            LocalizedTooltip state = new LocalizedTooltip { Text = text, UncheckedText = uncheckedText };
            LocalizedTooltips.Add(control, state);
            control.Disposed += (sender, e) => state.ToolTip?.Dispose();

            return Localize(control, c => ApplyTooltip(c, state));
        }

        private static void ApplyTooltip(Control control, LocalizedTooltip state)
        {
            string text = state.Text() ?? "";

            if (control is Button button)
            {
                UIButtonFactory.UpdateTooltip(button, text);
            }
            else if (control is ToggleSwitch toggle)
            {
                toggle.ToolTipTextChecked = text;
                toggle.ToolTipTextUnchecked = state.UncheckedText == null ? text : state.UncheckedText() ?? "";
            }
            else
            {
                if (state.ToolTip == null)
                    state.ToolTip = UIToolTipFactory.CreateToolTip();

                SetOnAllParts(state.ToolTip, control, text);
            }
        }

        // A control made of others (a text field, a volume control) shows its tooltip over each of them.
        private static void SetOnAllParts(ToolTip toolTip, Control control, string text)
        {
            toolTip.SetToolTip(control, text);

            foreach (Control part in control.Controls)
                SetOnAllParts(toolTip, part, text);
        }
    }
}
