using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using ErikwnkWFUI.Factories;
using ErikwnkWFUI.Helpers;
using ErikwnkWFUI.Styles;

namespace ErikwnkWFUI.Controls
{
    public partial class TitleBarControl
    {
        // Room for the line between the own buttons at the right and the window buttons.
        private const int SeparatorRoom96 = 9;
        private const int SeparatorHeight96 = 16;

        // Larger than the window symbols (10): a gear or a pin is a picture, not a few lines, and is hard to make out at their size.
        private const float OwnSymbolPoints = 12f;

        private readonly List<Button> _leftButtons = new List<Button>();
        private readonly List<Button> _rightButtons = new List<Button>();
        private int _separatorX = -1;

        /// <summary>
        /// Puts an own button into the title bar, as big and as flat as the window buttons and following the theme like them. The buttons at the
        /// left stand next to the logo, those at the right before the minimize button, each side in the order of the calls; a thin line parts the
        /// right ones from the window buttons. A click on it does not drag the window. The title takes the room that is left.
        /// </summary>
        /// <param name="symbol">The symbol it shows, one of <see cref="UIStyles.Symbols"/>.</param>
        /// <param name="tooltip">The tooltip, also its name for a screen reader; null for none.</param>
        /// <param name="click">What a click does; null when the handler is wired up later.</param>
        /// <param name="atLeft">Whether it stands next to the logo rather than before the minimize button.</param>
        /// <returns>The button: its text, <c>Enabled</c> and <c>Visible</c> can be changed; disposing it takes it out of the bar.</returns>
        public Button AddButton(string symbol, string tooltip, EventHandler click, bool atLeft = false)
        {
            if (string.IsNullOrEmpty(symbol))
                throw new ArgumentException("A title bar button needs a symbol.", nameof(symbol));

            Button button = CreateTitleBarButton(symbol, tooltip, true, _barColor, _colors, false);

            // The symbols come from different fonts: the font follows a text that is set later.
            Font ownFont = new Font(UIStyles.Symbols.GetFontName(symbol), OwnSymbolPoints);
            button.Font = ownFont;
            button.TextChanged += delegate
            {
                string family = UIStyles.Symbols.GetFontName(button.Text);

                if (string.Equals(family, ownFont.Name, StringComparison.OrdinalIgnoreCase))
                    return;

                Font old = ownFont;
                ownFont = new Font(family, OwnSymbolPoints);
                button.Font = ownFont;
                old.Dispose();
            };

            if (click != null)
                button.Click += click;

            List<Button> side = atLeft ? _leftButtons : _rightButtons;
            side.Add(button);

            button.VisibleChanged += delegate { UpdateLayout(); };
            button.Disposed += delegate
            {
                ownFont.Dispose();
                side.Remove(button);

                if (!Disposing && !IsDisposed)
                    UpdateLayout();
            };

            Controls.Add(button);
            UpdateLayout();

            return button;
        }

        /// <summary>The same with a tooltip that follows the language: <paramref name="tooltip"/> is asked now and after each change of the language.</summary>
        /// <param name="symbol">The symbol it shows.</param>
        /// <param name="tooltip">Gives the tooltip in the current language.</param>
        /// <param name="click">What a click does; null when the handler is wired up later.</param>
        /// <param name="atLeft">Whether it stands next to the logo rather than before the minimize button.</param>
        public Button AddButton(string symbol, Func<string> tooltip, EventHandler click, bool atLeft = false)
        {
            if (tooltip == null)
                throw new ArgumentNullException(nameof(tooltip));

            return UIStyles.LocalizeTooltip(AddButton(symbol, tooltip(), click, atLeft), tooltip);
        }

        // Control.Visible is false for every control of a window that is not shown: then a button counts as there.
        private bool IsThere(Button button)
        {
            return !Visible || button.Visible;
        }

        private int LayoutOwnButtonsAtRight(int right)
        {
            _separatorX = -1;
            bool any = _rightButtons.Exists(IsThere);

            if (!any)
                return right;

            if (_showClose || _showMaximize || _showMinimize)
            {
                right -= Dpi.Scale(this, SeparatorRoom96);
                _separatorX = right + Dpi.Scale(this, SeparatorRoom96) / 2;
            }

            for (int i = _rightButtons.Count - 1; i >= 0; i--)
                right = PositionButtonFromRight(_rightButtons[i], IsThere(_rightButtons[i]), right);

            return right;
        }

        private int LayoutOwnButtonsAtLeft(int left)
        {
            foreach (Button button in _leftButtons)
            {
                if (!IsThere(button))
                    continue;

                button.Location = new Point(left, 0);
                button.BringToFront();
                left += ButtonSize.Width;
            }

            return left;
        }

        /// <inheritdoc/>
        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            if (_separatorX < 0)
                return;

            int height = Dpi.Scale(this, SeparatorHeight96);
            int top = (Height - height) / 2;

            using (Pen pen = new Pen(UIColors.BlendToward(BackColor, _titleLabel.ForeColor, 0.3)))
                e.Graphics.DrawLine(pen, _separatorX, top, _separatorX, top + height - 1);
        }
    }
}
