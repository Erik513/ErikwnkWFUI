using System;
using System.Drawing;
using System.Windows.Forms;
using ErikwnkWFUI.Helpers;
using ErikwnkWFUI.Factories;
using ErikwnkWFUI.Styles;
using ErikwnkWFUI.Localization;

namespace ErikwnkWFUI.Controls
{
    /// <summary>
    /// A custom-drawn window title bar: logo, title text, minimize/maximize/
    /// close buttons, and window dragging (including drag-to-maximize and
    /// double-click-to-maximize) - all reimplemented in managed code since it
    /// replaces the native one. <see cref="ErikwnkWFUI.Forms.AppForm"/> already creates and
    /// docks one of these for you; construct it directly only if you're
    /// building a custom top-level window from scratch instead of deriving
    /// from AppForm.
    /// </summary>
    public partial class TitleBarControl : System.Windows.Forms.Panel
    {
        private const int TitleBarHeight96 = 30;

        private int TitleBarHeight => Dpi.Scale(this, TitleBarHeight96);
        private const double TitleTextContrast = 4.5;

        // The logo is a small icon, centered in the bar with room around it, as in a native title bar - not as high as the whole bar.
        private const int IconSize96 = 26;
        private const int IconLeftMargin96 = 8;
        private const int IconTitleGap96 = 6;
        private int IconSize => Dpi.Scale(this, IconSize96);
        private int IconLeftMargin => Dpi.Scale(this, IconLeftMargin96);
        private const int TitleHorizontalPadding = 10;

        private Size ButtonSize => new Size(Dpi.Scale(this, 42), TitleBarHeight);

        private readonly bool _allowWindowSnapAndMaximize;

        private Label _titleLabel;
        private PictureBox _iconPictureBox;
        private Button _minimizeButton;
        private Button _maximizeButton;
        private Button _closeButton;

        // What a button of the bar is made with, the own ones as well.
        private readonly Func<Color> _barColor;
        private readonly Func<UIColorSet> _colors;

        // Which buttons the bar has - kept here: Control.Visible is false for every control of a window that is not shown (yet or for the
        // moment), and the layout must not depend on that.
        private bool _showMinimize;
        private bool _showMaximize;
        private bool _showClose;
        private bool _isMaximized;

        private FormDragHandle _titleBarDragHandle;
        private FormDragHandle _titleLabelDragHandle;
        private FormDragHandle _iconDragHandle;

        private Form _parentForm;

        /// <summary>Whether the close button can be used; false shows it greyed out.</summary>
        // The first of two clicks on the close button was made: it stays red (AppForm.CloseConfirmation).
        internal bool CloseButtonArmed
        {
            set
            {
                ((ErikwnkWFUI.Factories.CaptionButton)_closeButton).Armed = value;
                _closeButton.Invalidate();
            }
        }

        internal bool IsCloseButton(IntPtr window)
        {
            return _closeButton.IsHandleCreated && _closeButton.Handle == window;
        }

        internal bool CloseButtonEnabled
        {
            get { return _closeButton.Enabled; }
            set { _closeButton.Enabled = value; }
        }

        /// <summary>Raised with the position on the screen when the bar (its title, its logo) is right-clicked: the window shows its system menu.</summary>
        internal event EventHandler<Point> SystemMenuRequested;

        private void RaiseSystemMenuOnRightClick(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right)
                SystemMenuRequested?.Invoke(this, Cursor.Position);
        }

        /// <summary>The window title text.</summary>
        public string Title
        {
            get { return _titleLabel.Text; }
            set
            {
                _titleLabel.Text = value ?? "";
                UpdateLayout();
            }
        }

        /// <summary>The small logo at the top-left, or null to hide it entirely (default). See ErikwnkWFUI/README.md for how to load this from your own embedded resources.</summary>
        public Image IconImage
        {
            get { return _iconPictureBox.Image; }
            set
            {
                _iconPictureBox.Image = value;
                _iconPictureBox.Visible = value != null;
                UpdateLayout();
            }
        }

        /// <summary>The title text's color.</summary>
        public Color TitleForeColor
        {
            get { return _titleLabel.ForeColor; }
            set
            {
                _titleForeColorWasSet = true;
                _titleLabel.ForeColor = value;
            }
        }

        /// <summary>Where the title stands in the room that the logo and the buttons leave: left, centered (the default) or right.</summary>
        public ContentAlignment TitleTextAlign
        {
            get { return _titleLabel.TextAlign; }
            set
            {
                _titleLabel.TextAlign = value;
                UpdateLayout();
            }
        }

        /// <summary>Whether the minimize button is there (true by default).</summary>
        public bool ShowMinimizeButton
        {
            get { return _showMinimize; }
            set
            {
                _showMinimize = value;
                _minimizeButton.Visible = value;
                UpdateLayout();
            }
        }

        /// <summary>Whether the maximize / restore button is there (true by default).</summary>
        public bool ShowMaximizeButton
        {
            get { return _showMaximize; }
            set
            {
                _showMaximize = value;
                _maximizeButton.Visible = value;
                UpdateLayout();
            }
        }

        /// <summary>Whether the close button is there (true by default).</summary>
        public bool ShowCloseButton
        {
            get { return _showClose; }
            set
            {
                _showClose = value;
                _closeButton.Visible = value;
                UpdateLayout();
            }
        }

        /// <summary>allowWindowSnapAndMaximize controls both double-click-to-maximize and drag-to-top-of-screen-to-maximize.</summary>
        /// <summary>Makes the bar, 30 pixels high and docked at the top, with logo, title and the three window buttons.</summary>
        /// <param name="icon">The logo at the left; null for none.</param>
        /// <param name="title">The title.</param>
        /// <param name="titleTextAlign">Where the title stands.</param>
        /// <param name="showMinimizeButton">Whether the minimize button is there.</param>
        /// <param name="showMaximizeButton">Whether the maximize button is there.</param>
        /// <param name="showCloseButton">Whether the close button is there.</param>
        /// <param name="allowWindowSnapAndMaximize">Whether a double click and dragging to the top of the screen maximize the window.</param>
        /// <param name="backColor">The color of the bar; the one of the theme when left out (it follows the theme then).</param>
        public TitleBarControl(
            Image icon = null,
            string title = "",
            ContentAlignment titleTextAlign = ContentAlignment.MiddleCenter,
            bool showMinimizeButton = true,
            bool showMaximizeButton = true,
            bool showCloseButton = true,
            bool allowWindowSnapAndMaximize = true,
            Color? backColor = null)
            : this(icon, title, titleTextAlign, showMinimizeButton, showMaximizeButton, showCloseButton, allowWindowSnapAndMaximize, backColor, null, null)
        {
        }

        // The form hands over what its color set (or the primary look) makes of the bar: the background (asked again each time, so a change of the
        // theme or of the accent is followed - unless a color was given by hand), and the set the title and the buttons take their colors from.
        internal TitleBarControl(
            Image icon,
            string title,
            ContentAlignment titleTextAlign,
            bool showMinimizeButton,
            bool showMaximizeButton,
            bool showCloseButton,
            bool allowWindowSnapAndMaximize,
            Color? backColor,
            Func<Color> backSource,
            Func<UIColorSet> colors)
        {
            Color resolvedBackColor = backColor ?? (backSource != null ? backSource() : UIColors.BackgroundBlack);
            _backColorWasGiven = backColor.HasValue || backSource != null;
            _allowWindowSnapAndMaximize = allowWindowSnapAndMaximize;

            ConfigureControl(resolvedBackColor);

            // What the buttons are read against: the bar's color, worked out apart from the bar so that a change of the theme cannot show them
            // the old one.
            Func<Color> barColor = backColor.HasValue
                ? (Func<Color>)(() => backColor.Value)
                : (backSource ?? (() => UIColors.BackgroundBlack));

            _titleLabel = CreateTitleLabel(
                title,
                titleTextAlign,
                resolvedBackColor);
            _iconPictureBox = CreateIconPictureBox(icon);
            _showMinimize = showMinimizeButton;
            _showMaximize = showMaximizeButton;
            _showClose = showCloseButton;

            _barColor = barColor;
            _colors = colors;

            _minimizeButton = CreateTitleBarButton(UIStyles.Symbols.Minimize, UIStrings.Get("TitleBar.Minimize"), showMinimizeButton, barColor, colors, false);
            _maximizeButton = CreateTitleBarButton(UIStyles.Symbols.Maximize, UIStrings.Get("TitleBar.Maximize"), showMaximizeButton, barColor, colors, false);
            _closeButton = CreateTitleBarButton(UIStyles.Symbols.Close, UIStrings.Get("TitleBar.Close"), showCloseButton, barColor, colors, true);

            if (backSource != null && !backColor.HasValue)
            {
                ThemeWatcher.FollowBackColor(this, backSource);
                ThemeWatcher.FollowBackColor(_titleLabel, backSource);
            }

            // The text of the set, brought to where it reads on the bar (the bar's color is looked at each time).
            if (colors != null)
            {
                _titleForeColorWasSet = true;
                ThemeWatcher.FollowForeColor(_titleLabel, () => UIColors.EnsureContrast(colors().BasicText, BackColor, TitleTextContrast));
            }

            AddControls();
            CreateDragHandles();
            WireControlEvents();

            UpdateLayout();
            RunWhenHandleReady(UpdateLayout);

            ThemeWatcher.Attach(this, OnThemeChanged);
        }

        private bool _backColorWasGiven;
        private bool _titleForeColorWasSet;

        // The theme changed while the bar is shown: the colors that were not given by hand follow (the buttons
        // follow by themselves, they are made by the button factory).
        private void OnThemeChanged()
        {
            if (!_backColorWasGiven)
            {
                BackColor = UIColors.BackgroundBlack;
                _titleLabel.BackColor = UIColors.BackgroundBlack;
            }

            if (!_titleForeColorWasSet)
                _titleLabel.ForeColor = UIColors.TextPrimary;

            Invalidate(true);
        }

        // While maximized the button restores the window, and says so.
        /// <summary>Makes the maximize button show what it does now: restore while the window is maximized, maximize otherwise (the bar does it by itself; for a window that has no bar of this kind).</summary>
        /// <param name="isMaximized">Whether the window is maximized.</param>
        public void UpdateMaximizeButton(bool isMaximized)
        {
            if (_maximizeButton == null)
                return;

            _isMaximized = isMaximized;
            _maximizeButton.Text = isMaximized ? UIStyles.Symbols.Restore : UIStyles.Symbols.Maximize;
            UIButtonFactory.UpdateTooltip(_maximizeButton, GetMaximizeTooltip());
        }

        private string GetMaximizeTooltip()
        {
            return UIStrings.Get(_isMaximized ? "TitleBar.Restore" : "TitleBar.Maximize");
        }

        /// <summary>Lets go of the handles that drag the window by the bar (also done when the bar is disposed).</summary>
        public void DisposeDragHandle()
        {
            if (_titleBarDragHandle != null)
            {
                _titleBarDragHandle.Dispose();
                _titleBarDragHandle = null;
            }

            if (_titleLabelDragHandle != null)
            {
                _titleLabelDragHandle.Dispose();
                _titleLabelDragHandle = null;
            }

            if (_iconDragHandle != null)
            {
                _iconDragHandle.Dispose();
                _iconDragHandle = null;
            }
        }

        /// <inheritdoc/>
        protected override void OnVisibleChanged(EventArgs e)
        {
            base.OnVisibleChanged(e);

            if (!Visible)
                return;

            AttachToParentFormWhenReady();
            RunWhenHandleReady(UpdateLayout);
        }

        /// <inheritdoc/>
        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                UnwireControlEvents();
                UnwireParentFormEvents();
                DisposeDragHandle();
            }

            base.Dispose(disposing);
        }

        private void ConfigureControl(Color backColor)
        {
            Height = TitleBarHeight;
            Dock = DockStyle.Top;
            BackColor = backColor;
            Visible = true;
            Margin = new Padding(0);
            Padding = new Padding(0);

            SetStyle(
                ControlStyles.OptimizedDoubleBuffer |
                ControlStyles.AllPaintingInWmPaint |
                ControlStyles.ResizeRedraw,
                true);

            UpdateStyles();
        }

        private Label CreateTitleLabel(
            string title,
            ContentAlignment textAlign,
            Color backColor)
        {
            return new TitleLabel
            {
                Text = title ?? "",
                AutoSize = false,
                BackColor = backColor,
                ForeColor = UIColors.TextPrimary,
                Font = UIFonts.Title,
                TextAlign = textAlign,
                Padding = new Padding(TitleHorizontalPadding, 0, TitleHorizontalPadding, 0),
                AutoEllipsis = true,
                UseMnemonic = false
            };
        }

        // The label of the title. The plain label lays its text out again when the text has to be cut with dots: it is a line higher or lower
        // than the whole text was, and the title jumps at the width where that starts. This one draws the text itself, as one line and always in
        // the same way.
        private sealed class TitleLabel : Label
        {
            protected override void OnPaint(PaintEventArgs e)
            {
                Rectangle area = new Rectangle(Padding.Left, Padding.Top, Math.Max(0, ClientSize.Width - Padding.Horizontal), Math.Max(0, ClientSize.Height - Padding.Vertical));

                TextRenderer.DrawText(e.Graphics, Text, Font, area, ForeColor, GetFlags());
            }

            private TextFormatFlags GetFlags()
            {
                TextFormatFlags flags = TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix | TextFormatFlags.VerticalCenter;

                switch (TextAlign)
                {
                    case ContentAlignment.TopLeft:
                    case ContentAlignment.MiddleLeft:
                    case ContentAlignment.BottomLeft:
                        return flags | TextFormatFlags.Left;
                    case ContentAlignment.TopRight:
                    case ContentAlignment.MiddleRight:
                    case ContentAlignment.BottomRight:
                        return flags | TextFormatFlags.Right;
                    default:
                        return flags | TextFormatFlags.HorizontalCenter;
                }
            }
        }

        private PictureBox CreateIconPictureBox(Image icon)
        {
            return new PictureBox
            {
                Image = icon,
                Size = new Size(IconSize, IconSize),
                SizeMode = PictureBoxSizeMode.Zoom,
                BackColor = Color.Transparent,
                Visible = icon != null
            };
        }

        private Button CreateTitleBarButton(string text, string tooltip, bool visible, Func<Color> barColor, Func<UIColorSet> colors, bool isClose)
        {
            // Flat and in the color of the bar; the same symbols in every window.
            Button button = UIButtonFactory.CreateCaptionButton(text, tooltip, ButtonSize, barColor, colors, isClose);
            button.Visible = visible;

            // Shows only a symbol: named by its tooltip for a screen reader.
            button.AccessibleName = tooltip;

            return button;
        }

        private void AddControls()
        {
            Controls.Add(_titleLabel);
            Controls.Add(_iconPictureBox);
            Controls.Add(_minimizeButton);
            Controls.Add(_maximizeButton);
            Controls.Add(_closeButton);

            _titleLabel.SendToBack();
            _iconPictureBox.BringToFront();
            _minimizeButton.BringToFront();
            _maximizeButton.BringToFront();
            _closeButton.BringToFront();
        }

        private void WireControlEvents()
        {
            Resize += OnTitleBarResize;
            ParentChanged += OnTitleBarParentChanged;
            HandleCreated += OnTitleBarHandleCreated;

            _minimizeButton.Click += OnMinimizeButtonClick;
            _maximizeButton.Click += OnMaximizeButtonClick;
            _closeButton.Click += OnCloseButtonClick;

            UIStrings.LanguageChanged += OnUIStringsLanguageChanged;
        }

        private void UnwireControlEvents()
        {
            Resize -= OnTitleBarResize;
            ParentChanged -= OnTitleBarParentChanged;
            HandleCreated -= OnTitleBarHandleCreated;

            if (_minimizeButton != null)
                _minimizeButton.Click -= OnMinimizeButtonClick;

            if (_maximizeButton != null)
                _maximizeButton.Click -= OnMaximizeButtonClick;

            if (_closeButton != null)
                _closeButton.Click -= OnCloseButtonClick;

            UIStrings.LanguageChanged -= OnUIStringsLanguageChanged;
        }

        private void OnUIStringsLanguageChanged(object sender, EventArgs e)
        {
            UIButtonFactory.UpdateTooltip(_minimizeButton, UIStrings.Get("TitleBar.Minimize"));
            UIButtonFactory.UpdateTooltip(_maximizeButton, GetMaximizeTooltip());
            UIButtonFactory.UpdateTooltip(_closeButton, UIStrings.Get("TitleBar.Close"));
        }

        private void CreateDragHandles()
        {
            DisposeDragHandle();

            MouseUp -= RaiseSystemMenuOnRightClick;
            MouseUp += RaiseSystemMenuOnRightClick;
            _titleLabel.MouseUp -= RaiseSystemMenuOnRightClick;
            _titleLabel.MouseUp += RaiseSystemMenuOnRightClick;
            _iconPictureBox.MouseUp -= RaiseSystemMenuOnRightClick;
            _iconPictureBox.MouseUp += RaiseSystemMenuOnRightClick;

            _titleBarDragHandle = new FormDragHandle(this, _allowWindowSnapAndMaximize);
            _titleLabelDragHandle = new FormDragHandle(_titleLabel, _allowWindowSnapAndMaximize);

            if (_iconPictureBox != null)
                _iconDragHandle = new FormDragHandle(_iconPictureBox, _allowWindowSnapAndMaximize);
        }

        private void UpdateLayout()
        {
            if (_closeButton == null || _maximizeButton == null || _minimizeButton == null || _iconPictureBox == null || _titleLabel == null)
                return;

            int right = Width;

            right = PositionButtonFromRight(_closeButton, _showClose, right);
            right = PositionButtonFromRight(_maximizeButton, _showMaximize, right);
            right = PositionButtonFromRight(_minimizeButton, _showMinimize, right);
            right = LayoutOwnButtonsAtRight(right);

            int left = 0;

            if (_iconPictureBox.Image != null)
            {
                _iconPictureBox.Size = new Size(IconSize, IconSize);
                _iconPictureBox.Location = new Point(IconLeftMargin, Math.Max(0, (TitleBarHeight - IconSize) / 2));
                _iconPictureBox.BringToFront();

                left = IconLeftMargin + IconSize + Dpi.Scale(this, IconTitleGap96);
            }

            left = LayoutOwnButtonsAtLeft(left);

            UpdateTitleLabelBounds(left, right);
            Invalidate();

            _titleLabel.SendToBack();
        }

        private void UpdateTitleLabelBounds(int leftLimit, int rightLimit)
        {
            int labelLeft;
            int labelWidth;

            if (IsTitleAlignedLeft(_titleLabel.TextAlign))
            {
                labelLeft = leftLimit;
                labelWidth = Math.Max(0, rightLimit - leftLimit);
            }
            else if (IsTitleAlignedRight(_titleLabel.TextAlign))
            {
                labelLeft = 0;
                labelWidth = Math.Max(0, rightLimit);
            }
            else
            {
                // Centred in the room the buttons and the logo leave, as far as the bar allows: the same margin on both sides, the larger of
                // the two, so that the title stays in the middle of the bar - and never goes under a button when the window is narrow.
                int margin = Math.Max(leftLimit, Width - rightLimit);
                int needed = TextRenderer.MeasureText(_titleLabel.Text, _titleLabel.Font, Size.Empty, TextFormatFlags.SingleLine | TextFormatFlags.NoPrefix).Width
                    + _titleLabel.Padding.Horizontal;

                if (Width - 2 * margin >= needed)
                {
                    labelLeft = margin;
                    labelWidth = Width - 2 * margin;
                }
                else
                {
                    // The title would be cut with dots in the middle of the bar, while there is room left of the buttons: it takes all the
                    // room the logo and the buttons leave (and moves a little off the middle) and is cut only when that is not enough.
                    labelLeft = leftLimit;
                    labelWidth = Math.Max(0, rightLimit - leftLimit);
                }
            }

            _titleLabel.Bounds = new Rectangle(
                labelLeft,
                0,
                labelWidth,
                Height);
        }

        private bool IsTitleAlignedLeft(ContentAlignment alignment)
        {
            return alignment == ContentAlignment.TopLeft ||
                   alignment == ContentAlignment.MiddleLeft ||
                   alignment == ContentAlignment.BottomLeft;
        }

        private bool IsTitleAlignedRight(ContentAlignment alignment)
        {
            return alignment == ContentAlignment.TopRight ||
                   alignment == ContentAlignment.MiddleRight ||
                   alignment == ContentAlignment.BottomRight;
        }

        private int PositionButtonFromRight(Button button, bool shown, int right)
        {
            if (!shown)
                return right;

            button.Location = new Point(right - ButtonSize.Width, 0);
            button.BringToFront();

            return right - ButtonSize.Width;
        }

        private void AttachToParentFormWhenReady()
        {
            Form form = FindForm();

            // Not in a window yet: nothing is asked again here (a bar with a window but no form would ask for ever). It is looked for again when the bar
            // gets a parent, a window of its own, or is shown.
            if (form == null)
                return;


            if (_parentForm == form)
            {
                UpdateMaximizeButton(form.WindowState == FormWindowState.Maximized);
                return;
            }

            UnwireParentFormEvents();

            _parentForm = form;
            _parentForm.Resize += OnParentFormResize;

            UpdateMaximizeButton(_parentForm.WindowState == FormWindowState.Maximized);
        }

        private void UnwireParentFormEvents()
        {
            if (_parentForm == null)
                return;

            _parentForm.Resize -= OnParentFormResize;
            _parentForm = null;
        }

        private void RunWhenHandleReady(Action action)
        {
            if (action == null)
                return;

            if (IsDisposed)
                return;

            if (IsHandleCreated)
            {
                BeginInvoke(action);
                return;
            }

            EventHandler handler = null;

            handler = delegate
            {
                HandleCreated -= handler;

                if (!IsDisposed && IsHandleCreated)
                    BeginInvoke(action);
            };

            HandleCreated += handler;
        }

        private void ToggleMaximize()
        {
            if (_parentForm == null || !_allowWindowSnapAndMaximize)
                return;

            _parentForm.WindowState = _parentForm.WindowState == FormWindowState.Maximized
                ? FormWindowState.Normal
                : FormWindowState.Maximized;
        }

        private void OnTitleBarResize(object sender, EventArgs e)
        {
            // (Here, not only when the window says it was resized: that comes after its content has been laid out, and the symbol would change a
            // moment after the rest of the bar.)
            if (_parentForm != null)
                UpdateMaximizeButton(_parentForm.WindowState == FormWindowState.Maximized);

            UpdateLayout();
            PaintNow();
        }

        // Maximizing a window with much in it takes a moment to lay out: the bar does not wait for it, or the old picture stands in it meanwhile.
        private void PaintNow()
        {
            if (!IsHandleCreated || !Visible)
                return;

            Invalidate(true);
            Update();

            foreach (Control child in Controls)
                child.Update();
        }

        private void OnTitleBarParentChanged(object sender, EventArgs e)
        {
            AttachToParentFormWhenReady();
        }

        private void OnTitleBarHandleCreated(object sender, EventArgs e)
        {
            AttachToParentFormWhenReady();
        }

        private void OnParentFormResize(object sender, EventArgs e)
        {
            Form form = _parentForm ?? FindForm();

            if (form == null)
                return;

            _parentForm = form;
            UpdateMaximizeButton(form.WindowState == FormWindowState.Maximized);
        }

        private void OnMinimizeButtonClick(object sender, EventArgs e)
        {
            if (_parentForm != null)
                _parentForm.WindowState = FormWindowState.Minimized;
        }

        private void OnMaximizeButtonClick(object sender, EventArgs e)
        {
            ToggleMaximize();
        }

        private void OnCloseButtonClick(object sender, EventArgs e)
        {
            if (_parentForm is ErikwnkWFUI.Forms.AppForm window)
                window.CloseByUser();
            else if (_parentForm != null)
                _parentForm.Close();
        }
    }
}
