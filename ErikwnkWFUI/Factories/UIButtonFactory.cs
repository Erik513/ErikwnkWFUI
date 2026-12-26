using System;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using ErikwnkWFUI.Controls;
using ErikwnkWFUI.Helpers;
using ErikwnkWFUI.Localization;
using ErikwnkWFUI.Styles;

namespace ErikwnkWFUI.Factories
{
    internal static class UIButtonFactory
    {
        private static readonly Size DefaultButtonSize = new Size(30, 30);

        // 13 pt symbols on a 30 px button (UIFonts.Icon), scaled with the height.
        private const float SymbolPointsPerPixel = 13f / 30f;

        // The outline of every button except Standard. A fixed color, so
        // they look the same on both themes (only Standard follows the theme).
        private static readonly Color FixedBorderColor = Color.FromArgb(50, 50, 50);

        // The tooltip each button got, so UpdateTooltip can change its text
        // later (after a language switch, say).
        private static readonly ConditionalWeakTable<Button, ToolTip> ToolTipsByButton =
            new ConditionalWeakTable<Button, ToolTip>();

        public static Button CreateStandard(string text = "", string tooltip = "", Size? size = null, bool isIcon = false)
        {
            return CreateButton<Button>(text, tooltip, size, isIcon, GetStandardLook);
        }

        // A button of the title bar of a window, as in a modern window: flat, in the color of the bar (no fill and no outline of its own), with the
        // symbol in the color of the title, and a quiet lighter or darker fill only under the mouse; the close button turns red then. The symbol is the
        // text of a plain button, drawn as on every standard button (not by the SymbolButton). Like the buttons of a native title bar it is never
        // given the focus (a click would leave it with the thick focus border) and not reached by the Tab key. The bar is asked again each time, so a
        // change of the theme or of the accent is followed.
        public static Button CreateCaptionButton(string text, string tooltip, Size size, Func<Color> bar, Func<UIColorSet> colors, bool isClose)
        {
            Button button = CreateButton<CaptionButton>(text, tooltip, size, false, GetCaptionLook(bar, colors, isClose));
            button.TabStop = false;
            button.Padding = new Padding(0);

            // The symbols are drawn in the symbol font (the same for all three, whatever the text font can show: the minimize and maximize
            // symbols are not in it, and a plain button would show a box).
            Font font = new Font(UIStyles.Symbols.GetFontName(text), CaptionSymbolPoints);
            button.Font = font;
            button.Disposed += delegate { font.Dispose(); };

            return button;
        }

        private const float CaptionSymbolPoints = 10f;
        private const double CaptionHoverBlend = 0.16;
        private const double CaptionPressedBlend = 0.30;
        private const double CaptionTextContrast = 4.5;

        private static readonly Color CaptionCloseHover = Color.FromArgb(196, 43, 28);
        private static readonly Color CaptionClosePressed = Color.FromArgb(160, 34, 22);

        private static Func<ButtonLook> GetCaptionLook(Func<Color> bar, Func<UIColorSet> getColors, bool isClose)
        {
            return () =>
            {
                Color back = bar();
                Color text = UIColors.EnsureContrast(getColors != null ? getColors().BasicText : UIColors.TextPrimary, back, CaptionTextContrast);

                if (isClose)
                    return new ButtonLook(back, text, back, 0, CaptionCloseHover, CaptionClosePressed, hoverForeColor: Color.White, pressedForeColor: Color.White);

                return new ButtonLook(
                    back, text, back, 0,
                    UIColors.BlendToward(back, text, CaptionHoverBlend), UIColors.BlendToward(back, text, CaptionPressedBlend),
                    hoverForeColor: text, pressedForeColor: text);
            };
        }

        // The neutral look: it follows the theme, so it is read again whenever the theme changes.
        private static ButtonLook GetStandardLook()
        {
            return new ButtonLook(
                UIColors.BackgroundMedium, UIColors.TextPrimary, GetStandardBorderColor(), 1,
                UIColors.BackgroundLighter, GetStandardPressedFill());
        }

        // How far a symbol that says something by its color has to stand out from the button.
        private const double ToggleSymbolContrast = 3.0;

        // A toggle button that shows its state by the symbol alone: in the color while on, muted while off (no colors). Fill and outline are
        // those of the neutral look and the same in both states, and pressing does not fill it with the accent.
        private static ButtonLook GetQuietToggleLook(Func<UIColorSet> colorsWhileOn)
        {
            Color rest = UIColors.BackgroundMedium;
            Color wanted = colorsWhileOn == null ? UIColors.TextMuted : colorsWhileOn().Basic;
            Color symbol = UIColors.EnsureContrast(wanted, rest, ToggleSymbolContrast);
            Color pressed = UIColors.BlendToward(rest, rest.GetBrightness() > 0.5f ? Color.Black : Color.White, NeutralPressedShare);

            return new ButtonLook(
                rest, symbol, GetStandardBorderColor(), 1,
                UIColors.BackgroundLighter, pressed,
                hoverForeColor: symbol, pressedForeColor: symbol);
        }

        // A pressed standard button is filled with the accent. A black, white or gray accent has no color to show: it would turn the button
        // fully black on the light theme (white on the dark one), so there the fill is a little darker (light theme) or lighter (dark theme)
        // than the resting fill. A bright accent is darkened as far as the white text on it needs, or the text all but vanishes while pressed.
        private const double PressedFillTextRatio = 2.4;
        private const double NeutralAccentSaturation = 0.12;
        private const double NeutralPressedShare = 0.18;

        internal static Color GetStandardPressedFill()
        {
            Color accent = UIColors.Primary;

            if (accent.GetSaturation() >= NeutralAccentSaturation)
            {
                // (Only where the text on it is the light one; a pale accent takes dark text and stays as it is.)
                return UIColors.GetContrastingForeColor(accent) == UIColors.LightForeColor
                    ? UIColors.GetReadableFill(accent, UIColors.LightForeColor, PressedFillTextRatio)
                    : accent;
            }

            Color rest = UIColors.BackgroundMedium;

            return UIColors.BlendToward(rest, rest.GetBrightness() > 0.5f ? Color.Black : Color.White, NeutralPressedShare);
        }

        // The one place a symbol button is made - UIStyles.Buttons.CreateSymbol
        // (with a preset or with a symbol and colors) ends up here.
        //
        // - Look: the colors of the set, or the neutral look when there is none.
        // - Symbol: drawn by SymbolButton, centered on what is actually visible of
        //   the glyph. The font grows with the button: 13 pt at the standard 30 px
        //   height, the size of UIFonts.Icon, proportionally larger or smaller
        //   otherwise - and a bit smaller for the symbols that fill their whole cell
        //   (UIStyles.Symbols.GetSizeFactor). Symbols from the Windows icon font get
        //   that font instead of the usual one (UIStyles.Symbols.GetFontName decides).
        public static Button CreateSymbol(string symbol, string tooltip, Size? size, UIColorSet colors, bool flat = false)
        {
            return CreateSymbol(symbol, tooltip, size, colors == null ? (Func<UIColorSet>)null : () => colors, flat);
        }

        // The same with a color set that is asked for again each time (the primary set follows the accent).
        public static Button CreateSymbol(string symbol, string tooltip, Size? size, Func<UIColorSet> colors, bool flat = false)
        {
            // The colors are read from a holder, so that the program can exchange them later (SetSymbolColors); none is the neutral look.
            SymbolState state = new SymbolState { Colors = colors, Height = (size ?? DefaultButtonSize).Height, Flat = flat };

            // Its own kind of button: it draws the symbol itself, centered on
            // what is actually visible of it (see SymbolButton).
            Button button = CreateButton<SymbolButton>(symbol, tooltip, size, true, () =>
                state.Flat ? GetFlatLook(state) : state.Colors == null ? GetStandardLook() : GetColoredLook(state.Colors, 1)());

            TrackSymbolState(button, state, symbol);

            return button;
        }

        // Several symbols side by side; without a size the button is as wide as they need.
        public static Button CreateSymbols(string[] symbols, string tooltip, Size? size, Func<UIColorSet> colors, bool flat)
        {
            SymbolButton button = (SymbolButton)CreateSymbol(symbols[0], tooltip, size, colors, flat);
            button.ShowSymbols(symbols);

            if (size == null)
                button.Width = Math.Max(button.Height, button.GetSymbolsWidth());

            return button;
        }

        private static void TrackSymbolState(Button button, SymbolState state, string symbol)
        {
            SymbolStates.Add(button, state);
            state.Button = button;

            // A flat button has the color of what it lies on: it takes the new one when it is put on another surface, or the surface changes.
            if (state.Flat)
                FollowSurface(button, state);

            button.Disposed += delegate
            {
                if (state.OwnedFont != null)
                    state.OwnedFont.Dispose();
            };

            ApplySymbolFont(button, state, symbol);
            button.SizeChanged += delegate { FollowSymbolButtonSize(button, state); };
        }

        public static ToggleSymbolButton CreateToggleSymbol(
            string symbolOn,
            string symbolOff,
            Func<string> tooltipOn,
            Func<string> tooltipOff,
            bool isChecked,
            Size? size,
            Func<UIColorSet> colors,
            bool stateOnSymbolOnly,
            bool flat = false,
            Func<UIColorSet> colorsOff = null)
        {
            string on = symbolOn ?? "";
            string off = string.IsNullOrEmpty(symbolOff) ? on : symbolOff;

            SymbolState state = new SymbolState { Colors = isChecked ? colors : colorsOff, Height = (size ?? DefaultButtonSize).Height, Flat = flat };
            ToggleSymbolButton button = CreateButton<ToggleSymbolButton>(isChecked ? on : off, "", size, true, () =>
            {
                if (state.Flat)
                    return GetFlatLook(state);

                if (stateOnSymbolOnly)
                    return GetQuietToggleLook(state.Colors);

                return state.Colors == null ? GetStandardLook() : GetColoredLook(state.Colors, 1)();
            });

            TrackSymbolState(button, state, isChecked ? on : off);
            button.Setup(on, off, tooltipOn, tooltipOff, colors, isChecked, colorsOff);

            return button;
        }

        private static readonly System.Runtime.CompilerServices.ConditionalWeakTable<Button, string> SymbolsBeforeText =
            new System.Runtime.CompilerServices.ConditionalWeakTable<Button, string>();

        // The button keeps its caption as its Text (for the screen reader and the program); the paint handler draws the symbol and the text.
        public static void ShowSymbolBeforeText(Button button, string symbol)
        {
            SymbolsBeforeText.Add(button, symbol ?? "");
            button.Invalidate();
        }

        private static void DrawSymbolAndText(Button button, Graphics graphics, string symbol)
        {
            int inset = button.FlatAppearance.BorderSize + 1;
            Rectangle inner = Rectangle.Inflate(button.ClientRectangle, -inset, -inset);

            // (Room on the right that is not the same on the left: the arrow of a button with a menu.)
            inner.Width -= Math.Max(0, button.Padding.Right - button.Padding.Left);

            using (SolidBrush brush = new SolidBrush(button.Enabled ? GetShownFill(button) : button.BackColor))
                graphics.FillRectangle(brush, inner);

            const TextFormatFlags flags = TextFormatFlags.NoPadding | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis;

            using (Font font = new Font(UIStyles.Symbols.GetFontName(symbol), button.Font.SizeInPoints + 1f))
            {
                int symbolWidth = TextRenderer.MeasureText(graphics, symbol, font, Size.Empty, TextFormatFlags.NoPadding | TextFormatFlags.SingleLine).Width;
                int textWidth = TextRenderer.MeasureText(graphics, button.Text, button.Font, Size.Empty, TextFormatFlags.NoPadding | TextFormatFlags.SingleLine).Width;
                int gap = Dpi.Scale(button, 6);
                int left = inner.Left + Math.Max(0, (inner.Width - symbolWidth - gap - textWidth) / 2);

                Rectangle symbolArea = new Rectangle(left, 0, symbolWidth, button.ClientSize.Height);

                if (DrawnSymbols.IsDrawn(symbol))
                    DrawnSymbols.Draw(graphics, symbolArea, button.ForeColor, font.SizeInPoints / DrawnSymbols.DesignPoints * button.DeviceDpi / 96f);
                else
                    TextRenderer.DrawText(graphics, symbol, font, symbolArea, button.ForeColor, flags);

                int textLeft = left + symbolWidth + gap;
                TextRenderer.DrawText(graphics, button.Text, button.Font, new Rectangle(textLeft, 0, Math.Max(0, inner.Right - textLeft), button.ClientSize.Height), button.ForeColor, flags);
            }
        }

        // The symbol follows a button that is made smaller or bigger later, as far as it is high (or wide, when that is less). The pixels of the
        // screen are turned back into those of 96 dpi: the font is in points, which the screen scales by itself.
        private static void FollowSymbolButtonSize(Button button, SymbolState state)
        {
            int height = (int)Math.Round(Math.Min(button.Width, button.Height) * 96.0 / button.DeviceDpi);

            if (height <= 0 || height == state.Height)
                return;

            state.Height = height;
            ApplySymbolFont(button, state, button.Text);
        }

        // What a symbol button needs to change its symbol and colors while it lives.
        private sealed class SymbolState
        {
            public Func<UIColorSet> Colors;
            public Font OwnedFont;

            // The height the button was asked for (the symbol grows with it, in points - not the pixels of a scaled screen).
            public int Height;

            // A button without outline and fill of its own (see GetFlatLook); the button, to ask what it lies on.
            public bool Flat;
            public Button Button;
        }

        private const double FlatSymbolContrast = 3.0;
        private const double FlatHoverTextShare = 0.45;
        private const double FlatDisabledShare = 0.4;

        // A symbol button as in a player or a tool bar: no outline, no fill of its own - the color of what it lies on - and a quiet fill only
        // under the mouse and while pressed (the share of the symbol color that the buttons of the title bar use). The symbol is muted, or in the color
        // given; brighter under the mouse, and clearly paler while the button is disabled.
        private static ButtonLook GetFlatLook(SymbolState state)
        {
            Control parent = state.Button?.Parent;
            Color surface = parent == null ? UIColors.BackgroundMedium : ErikwnkWFUI.Helpers.SurfaceColor.Of(parent);
            UIColorSet colors = state.Colors?.Invoke();
            Color wanted = colors == null ? UIColors.TextMuted : colors.Basic;
            Color symbol = UIColors.EnsureContrast(wanted, surface, FlatSymbolContrast);
            Color hoverSymbol = UIColors.EnsureContrast(UIColors.BlendToward(symbol, UIColors.TextPrimary, FlatHoverTextShare), surface, FlatSymbolContrast);

            return new ButtonLook(
                surface, symbol, surface, 0,
                UIColors.BlendToward(surface, hoverSymbol, CaptionHoverBlend), UIColors.BlendToward(surface, hoverSymbol, CaptionPressedBlend),
                hoverForeColor: hoverSymbol, pressedForeColor: hoverSymbol,
                disabledBackColor: surface, disabledForeColor: UIColors.BlendToward(surface, symbol, FlatDisabledShare));
        }

        // The look is asked for again when the button gets another parent and when the color of the parent changes.
        private static void FollowSurface(Button button, SymbolState state)
        {
            Control watched = null;
            EventHandler refresh = (sender, e) => ButtonLookBehavior.Refresh(button);

            Action watch = () =>
            {
                if (watched != null)
                    watched.BackColorChanged -= refresh;

                watched = button.Parent;

                if (watched != null)
                    watched.BackColorChanged += refresh;
            };

            button.ParentChanged += (sender, e) =>
            {
                watch();
                ButtonLookBehavior.Refresh(button);
            };

            button.Disposed += delegate
            {
                if (watched != null)
                    watched.BackColorChanged -= refresh;
            };

            watch();
        }

        private static readonly ConditionalWeakTable<Button, SymbolState> SymbolStates = new ConditionalWeakTable<Button, SymbolState>();

        // The font of the symbol: it grows with the height of the button, and a few symbols are drawn smaller or in another font.
        private static void ApplySymbolFont(Button button, SymbolState state, string symbol)
        {
            float points = state.Height * SymbolPointsPerPixel * UIStyles.Symbols.GetSizeFactor(symbol);
            string family = UIStyles.Symbols.GetFontName(symbol);

            // At the standard size, in the usual symbol font and at full size, it is
            // the shared icon font already (and a font equal to the current one would
            // not be taken over anyway).
            if (family == UIFonts.Icon.FontFamily.Name && Math.Abs(points - UIFonts.Icon.Size) < 0.01f)
            {
                button.Font = UIFonts.Icon;
            }
            else
            {
                Font font = new Font(family, points);
                button.Font = font;

                if (state.OwnedFont != null)
                    state.OwnedFont.Dispose();

                state.OwnedFont = font;

                return;
            }

            if (state.OwnedFont != null)
            {
                state.OwnedFont.Dispose();
                state.OwnedFont = null;
            }
        }

        // Another symbol on an existing symbol button (its font follows the symbol), and, when colors is given, other colors.
        public static void SetSymbol(Button button, string symbol, bool changeColors, Func<UIColorSet> colors)
        {
            SymbolState state;

            if (button == null)
                throw new ArgumentNullException(nameof(button));

            if (!SymbolStates.TryGetValue(button, out state))
                throw new ArgumentException("The button is not a symbol button (made by UIStyles.Buttons.CreateSymbol).", nameof(button));

            if (symbol != null)
            {
                button.Text = symbol;
                ApplySymbolFont(button, state, symbol);
            }

            if (changeColors)
                SetSymbolColors(button, colors);
            else
                button.Invalidate();
        }

        // Other colors on an existing symbol button; none is the neutral look.
        public static void SetSymbolColors(Button button, Func<UIColorSet> colors)
        {
            SymbolState state;

            if (button == null)
                throw new ArgumentNullException(nameof(button));

            if (!SymbolStates.TryGetValue(button, out state))
                throw new ArgumentException("The button is not a symbol button (made by UIStyles.Buttons.CreateSymbol).", nameof(button));

            state.Colors = colors;
            ButtonLookBehavior.Refresh(button);
        }

        // A button in the colors of a set: the fill and the text for every
        // state come from the set. The outline is the fixed one, so it looks
        // the same on both themes.
        public static Button CreateColored(string text, string tooltip, Size? size, bool isIcon, UIColorSet colors)
        {
            return CreateButton<Button>(text, tooltip, size, isIcon, GetColoredLook(() => colors, 1));
        }

        // The same for a set that is asked for again each time (the primary set follows the accent).
        public static Button CreateColoredFollowing(string text, string tooltip, Size? size, bool isIcon, Func<UIColorSet> colors)
        {
            return CreateButton<Button>(text, tooltip, size, isIcon, GetColoredLook(colors, 1));
        }

        // A button in the colors of a set that is asked for again each time; none (null) is the standard look.
        public static Button CreateStandardOrColored(string text, Func<UIColorSet> colors, Size? size = null)
        {
            return CreateButton<Button>(text, "", size, false, () =>
            {
                UIColorSet set = colors();

                return set == null ? GetStandardLook() : GetColoredLook(() => set, 1)();
            });
        }

        // After what a CreateStandardOrColored button asks has changed.
        internal static void RefreshLook(Button button)
        {
            ButtonLookBehavior.Refresh(button);
        }

        // The look of a color set. The set is asked for again whenever the theme or the accent changes (the primary set
        // follows the accent).
        private static Func<ButtonLook> GetColoredLook(Func<UIColorSet> getColors, int borderSize)
        {
            return () =>
            {
                UIColorSet colors = getColors();

                return new ButtonLook(
                    colors.Basic, colors.BasicText, FixedBorderColor, borderSize,
                    colors.Hover, colors.Pressed,
                    hoverForeColor: colors.HoverText,
                    pressedForeColor: colors.PressedText,
                    disabledBackColor: colors.Disabled,
                    disabledForeColor: colors.DisabledText);
            };
        }

        // On a dark theme the fill is told apart by a quiet outline. A light
        // theme needs a stronger one, or the button melts into the page.
        private static Color GetStandardBorderColor()
        {
            return UIColors.IsLight(UIColors.BackgroundMedium) ? UIColors.BorderLight : UIColors.BorderDark;
        }

        // Primary, Green and Red are the color sets of the same name, so their
        // text on every state (and the disabled look) is worked out by the set -
        // the same as CreateStandard(colors: ...) - and follows the accent for
        // Primary, even a bright one.
        public static Button CreatePrimary(string text = "", string tooltip = "", Size? size = null, bool isIcon = false)
        {
            return CreateButton<Button>(text, tooltip, size, isIcon, GetColoredLook(() => UIColors.PrimarySet, 0));
        }

        public static Button CreateGreen(string text = "", string tooltip = "", Size? size = null, bool isIcon = false)
        {
            return CreateButton<Button>(text, tooltip, size, isIcon, GetColoredLook(() => UIStyles.Colors.Sets.Green, 1));
        }

        public static Button CreateRed(string text = "", string tooltip = "", Size? size = null, bool isIcon = false)
        {
            return CreateButton<Button>(text, tooltip, size, isIcon, GetColoredLook(() => UIStyles.Colors.Sets.Red, 1));
        }

        // The one place a button is put together; the type says what kind (a plain button, or the SymbolButton).
        // Never narrower than it is. What is needed is the button's own preferred width: a flat button takes more room beside its text than the text
        // and the padding, and wraps the text without it. A button with one character (a sign such as "⌂") stays square.
        private static void GrowToText(Button button)
        {
            if (button.AutoSize || new System.Globalization.StringInfo(button.Text ?? "").LengthInTextElements <= 1)
                return;

            int needed = button.GetPreferredSize(Size.Empty).Width;

            if (needed > button.Width)
                button.Width = needed;
        }

        private static TButton CreateButton<TButton>(string text, string tooltip, Size? size, bool isIcon, Func<ButtonLook> getLook)
            where TButton : Button, new()
        {
            TButton button = new TButton();
            ButtonLook look = getLook();

            button.Text = text ?? "";
            button.Size = size ?? new Size(Dpi.Scale(button, DefaultButtonSize.Width), Dpi.Scale(button, DefaultButtonSize.Height));
            button.FlatStyle = FlatStyle.Flat;
            button.BackColor = look.BackColor;
            button.ForeColor = look.ForeColor;
            button.Font = isIcon ? UIFonts.Icon : UIFonts.Normal;
            button.TabStop = true;
            button.Cursor = Cursors.Hand;
            button.Margin = new Padding(0);
            button.Padding = isIcon ? new Padding(0) : new Padding(6, 0, 6, 0);
            button.TextAlign = ContentAlignment.MiddleCenter;

            // A button with a text that was given no size (with the icon font too; symbol and caption buttons are of their own types) is as wide as its text needs, and grows with a longer one (a translation).
            if (size == null && typeof(TButton) == typeof(Button))
            {
                GrowToText(button);
                button.TextChanged += (sender, e) => GrowToText((Button)sender);
                button.FontChanged += (sender, e) => GrowToText((Button)sender);
            }

            button.FlatAppearance.BorderSize = look.BorderSize;
            button.FlatAppearance.BorderColor = look.BorderColor;
            button.FlatAppearance.MouseOverBackColor = look.MouseOverBackColor;
            button.FlatAppearance.MouseDownBackColor = look.MouseDownBackColor;

            ButtonLookBehavior.Attach(button, getLook);
            AddToolTip(button, tooltip);

            // A button that shows only a symbol is read out as that character by a
            // screen reader; what it does is in the tooltip.
            if (isIcon && !string.IsNullOrWhiteSpace(tooltip))
                button.AccessibleName = tooltip;

            if (!(button is SymbolButton))
                TrackPointer(button);

            button.Paint += OnButtonPaint;
            ButtonDecorations.Hook(button);

            return button;
        }

        // The framework paints the text of a disabled button in its own embossed
        // colors and ignores ForeColor, which comes out barely readable. So the
        // text is drawn once more on top, in the muted color SetEnabledStyle
        // chose. Enabled buttons draw fine on their own.
        private static void OnButtonPaint(object sender, PaintEventArgs e)
        {
            Button button = (Button)sender;

            if (button is SymbolButton || string.IsNullOrEmpty(button.Text))
                return;

            string symbol;

            if (SymbolsBeforeText.TryGetValue(button, out symbol))
            {
                DrawSymbolAndText(button, e.Graphics, symbol);
                return;
            }

            if (button.Enabled)
            {
                DrawDescenders(button, e.Graphics);
                return;
            }

            DrawDisabled(button, e.Graphics);
            DrawDescenders(button, e.Graphics);
        }

        // The disabled button as the framework lays it out when enabled, only in the disabled colors: a button that is never shown takes over
        // everything that decides where text and picture go, and its picture is drawn over the framework's own. So nothing moves or gets lost
        // when a button is disabled.
        private static void DrawDisabled(Button button, Graphics graphics)
        {
            if (button.Width <= 0 || button.Height <= 0)
                return;

            using (Button twin = new Button())
            using (Image grayed = button.Image == null ? null : ToolStripRenderer.CreateDisabledImage(button.Image))
            using (Bitmap picture = new Bitmap(button.Width, button.Height))
            {
                twin.FlatStyle = button.FlatStyle;
                twin.FlatAppearance.BorderSize = button.FlatAppearance.BorderSize;
                twin.FlatAppearance.BorderColor = button.FlatAppearance.BorderColor;
                twin.BackColor = button.BackColor;
                twin.ForeColor = button.ForeColor;
                twin.BackgroundImage = button.BackgroundImage;
                twin.BackgroundImageLayout = button.BackgroundImageLayout;
                twin.Font = button.Font;
                twin.Padding = button.Padding;
                twin.Size = button.Size;
                twin.Text = button.Text;
                twin.TextAlign = button.TextAlign;
                twin.Image = grayed;
                twin.ImageAlign = button.ImageAlign;
                twin.TextImageRelation = button.TextImageRelation;
                twin.AutoEllipsis = button.AutoEllipsis;
                twin.UseMnemonic = button.UseMnemonic;
                twin.UseCompatibleTextRendering = button.UseCompatibleTextRendering;
                twin.RightToLeft = button.RightToLeft;

                twin.DrawToBitmap(picture, new Rectangle(0, 0, button.Width, button.Height));
                graphics.DrawImageUnscaled(picture, 0, 0);
            }
        }

        // The flat button lays its text out in an area some pixels inside the button and cuts what does not fit, so on a low button the letters
        // with descenders (g, j, y) lose their tails. The same text once more, centered in the whole height, gives them back.
        private const int LowButtonSpare = 9;

        // What the mouse and the keyboard do with a button, to know which of its fills it shows.
        private sealed class PointerState
        {
            public bool IsOver;
            public bool IsHeld;
        }

        private static readonly System.Runtime.CompilerServices.ConditionalWeakTable<Button, PointerState> PointerStates =
            new System.Runtime.CompilerServices.ConditionalWeakTable<Button, PointerState>();

        private static void TrackPointer(Button button)
        {
            PointerState state = new PointerState();
            PointerStates.Add(button, state);

            button.MouseEnter += (sender, e) => state.IsOver = true;
            button.MouseLeave += (sender, e) => state.IsOver = false;
            button.MouseDown += (sender, e) => state.IsHeld = state.IsHeld || e.Button == MouseButtons.Left;
            button.MouseUp += (sender, e) => state.IsHeld = false;
            button.MouseMove += (sender, e) => state.IsOver = button.ClientRectangle.Contains(e.Location);
            button.KeyDown += (sender, e) => state.IsHeld = state.IsHeld || e.KeyCode == Keys.Space;
            button.KeyUp += (sender, e) => state.IsHeld = false;
            button.LostFocus += (sender, e) => state.IsHeld = false;
        }

        private static Color GetShownFill(Button button)
        {
            PointerState state;

            // (A disabled button gets no MouseLeave: what was noted last would stay.)
            if (!button.Enabled || !PointerStates.TryGetValue(button, out state))
                return button.BackColor;

            Color fill = state.IsHeld && state.IsOver ? button.FlatAppearance.MouseDownBackColor
                : state.IsOver || state.IsHeld ? button.FlatAppearance.MouseOverBackColor
                : button.BackColor;

            // (A program may have cleared a fill of the button: the framework then shows its own, close to the resting one.)
            return fill.IsEmpty ? button.BackColor : fill;
        }

        private static void DrawDescenders(Button button, Graphics graphics)
        {
            if (button.Image != null || button.BackgroundImage != null || button.TextAlign != ContentAlignment.MiddleCenter)
                return;

            TextFormatFlags flags = TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine;

            if (!button.UseMnemonic)
                flags |= TextFormatFlags.NoPrefix;
            else if (!SystemInformation.MenuAccessKeysUnderlined)
                flags |= TextFormatFlags.HidePrefix;

            // A button that is high enough shows its letters whole.
            if (button.ClientSize.Height >= button.Font.Height + LowButtonSpare || button.Text.IndexOf('\n') >= 0)
                return;

            // One too narrow for its text keeps the look of the framework (wrapped or cut).
            int width = TextRenderer.MeasureText(button.Text, button.Font).Width;

            if (width > button.ClientSize.Width)
                return;

            // The cut text is covered with the fill of the state the button is in first, or the two texts would lie on each other. A ring of
            // one pixel inside the border is left alone.
            int inset = button.FlatAppearance.BorderSize + 1;
            // (Centered between the paddings, as the framework does.)
            Rectangle area = button.ClientRectangle;
            area.X += (button.Padding.Left - button.Padding.Right) / 2;

            Rectangle cover = new Rectangle(area.X + (area.Width - width) / 2, inset, width, area.Height - 2 * inset);

            using (SolidBrush brush = new SolidBrush(GetShownFill(button)))
                graphics.FillRectangle(brush, cover);

            TextRenderer.DrawText(graphics, button.Text, button.Font, area, button.ForeColor, flags);
        }

        private static void AddToolTip(Button button, string tooltip)
        {
            if (button == null || string.IsNullOrWhiteSpace(tooltip))
                return;

            ToolTip toolTip = UIToolTipFactory.CreateToolTip();
            toolTip.SetToolTip(button, tooltip);
            toolTip.ReviveOnFormActivate(button);
            ToolTipsByButton.Add(button, toolTip);

            button.Disposed += delegate
            {
                toolTip.Dispose();
            };
        }

        // A symbol button that switches the theme: it shows the symbol of the theme a click leads to (the sun for the light one, the moon for
        // the dark one), applies that theme itself, takes no focus (like a tool bar button) and follows a change of the theme - made by itself or
        // by anything else - and of the language (its tooltip and its name for the screen reader say what a click does).
        public static Button CreateThemeToggle(Size? size, Func<UIColorSet> colors)
        {
            Button button = CreateSymbol(UIStyles.Symbols.Sun, "", size, colors);
            ((SymbolButton)button).TakeNoFocus();

            Action update = () => ShowThemeToggleState(button);

            button.Click += (sender, e) =>
            {
                UIColors.ApplyTheme(IsLightTheme() ? UIThemes.Dark : UIThemes.Light);
                update();
            };

            ThemeWatcher.Attach(button, update);

            EventHandler languageChanged = (sender, e) => update();
            UIStrings.LanguageChanged += languageChanged;
            button.Disposed += (sender, e) => UIStrings.LanguageChanged -= languageChanged;

            update();

            return button;
        }

        private static bool IsLightTheme()
        {
            return UIColors.IsLight(UIColors.BackgroundMedium);
        }

        // The symbol and the tooltip say what a click does: the sun switches to the light theme, the moon to the dark one.
        private static void ShowThemeToggleState(Button button)
        {
            if (button.IsDisposed)
                return;

            bool toLight = !IsLightTheme();
            string text = UIStrings.Get(toLight ? "OptionsForm.SwitchToLight" : "OptionsForm.SwitchToDark");

            button.Text = toLight ? UIStyles.Symbols.Sun : UIStyles.Symbols.Moon;
            button.AccessibleName = text;
            UpdateTooltip(button, text);
        }

        /// <summary>
        /// Changes an already-created button's tooltip text - e.g. to
        /// re-translate it after a language switch. A button that was made
        /// without a tooltip gets one with the first text that is not empty;
        /// an empty text for a button without one does nothing.
        /// </summary>
        public static void UpdateTooltip(Button button, string tooltip)
        {
            if (button == null)
                return;

            ToolTip toolTip;
            if (!ToolTipsByButton.TryGetValue(button, out toolTip))
            {
                if (string.IsNullOrWhiteSpace(tooltip))
                    return;

                AddToolTip(button, tooltip);

                // A button that shows only a symbol has no other name for a screen reader (see CreateButton).
                if (button is SymbolButton && string.IsNullOrEmpty(button.AccessibleName))
                    button.AccessibleName = tooltip;

                return;
            }

            // The accessible name is the tooltip for a symbol button: it follows.
            if (button.AccessibleName == toolTip.GetToolTip(button))
                button.AccessibleName = tooltip ?? "";

            toolTip.SetToolTip(button, tooltip ?? "");
        }
    }
}
