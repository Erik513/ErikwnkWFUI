using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using ErikwnkWFUI.Styles;

namespace ErikwnkWFUI.Controls
{
    /// <summary>
    /// A <see cref="System.Windows.Forms.ContextMenuStrip"/> themed to match the rest of
    /// ErikwnkWFUI instead of the plain system popup menu: the same clicks, keyboard and items
    /// as the standard control, only the look changes. Get one through
    /// <see cref="UIStyles.ContextMenuStrips"/>.
    /// </summary>
    /// <remarks>
    /// Themed: the menu items (text, icon, check mark, shortcut text, disabled look, submenu
    /// arrow), separators, the frame and every submenu, which gets the look when the menu
    /// opens (so items can still be added to a menu that is built already). The image and
    /// check margins follow the menu into its submenus.
    ///
    /// Not themed, and left as the standard control has them: controls hosted in the menu
    /// (<c>ToolStripComboBox</c>, <c>ToolStripTextBox</c>, <c>ToolStripProgressBar</c>) and a
    /// <c>ToolStripButton</c>; they keep the system's look. An application that sets
    /// <c>Renderer</c> or <c>RenderMode</c> itself gets its own look and the library's is gone.
    /// <c>RightToLeft</c> is not supported.
    /// </remarks>
    public partial class ContextMenuStrip : System.Windows.Forms.ContextMenuStrip
    {
        private readonly ThemeColor _selectionBackColor;
        private readonly ThemeColor _borderColor = new ThemeColor(() => UIColors.GetOutlineColor(UIColors.BackgroundMediumElevated));
        private readonly ColorSetHolder _colorSet = new ColorSetHolder();

        /// <summary>Makes a menu in the library's look, in the neutral gray; <c>UIStyles.ContextMenuStrips</c> makes the usual ones.</summary>
        public ContextMenuStrip()
        {
            // The highlighted item: the set's hover color (brought to where its text reads), or
            // the neutral gray without a set.
            _selectionBackColor = new ThemeColor(() => ResolvedColors != null
                ? UIColors.GetReadableFill(ResolvedColors.Hover, ResolvedColors.HoverText)
                : UIColors.BorderLight);

            Renderer = new ThemedRenderer(this);

            // The renderer reads every color while painting: a change of the theme only needs a repaint.
            ThemeWatcher.Attach(this, Invalidate);
        }

        /// <summary>
        /// The colors of the menu: the hovered item takes the set's hover color and text, an item
        /// whose submenu is open the pressed ones; the frame is not part of it (see
        /// <see cref="BorderColor"/>). Left null, the neutral gray;
        /// <c>UIStyles.ContextMenuStrips.CreatePrimary</c> makes one in the accent color. A
        /// <see cref="SelectionBackColor"/> set explicitly wins over the set's hover color.
        /// </summary>
        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public UIColorSet Colors
        {
            get { return ResolvedColors; }
            set
            {
                _colorSet.Value = value;
                Invalidate();
            }
        }

        private UIColorSet ResolvedColors
        {
            get { return _colorSet.Value; }
        }

        // A set that is asked for again each time (the primary set, which follows the accent).
        internal void FollowColors(Func<UIColorSet> source)
        {
            _colorSet.Follow(source);
            Invalidate();
        }

        /// <summary>
        /// Background of a hovered/selected menu item. Defaults to the hover color of
        /// <see cref="Colors"/>, or without a set to a fixed, neutral gray
        /// (<see cref="UIColors.BorderLight"/>); set this explicitly to use any color. The
        /// menus of the grids, the list view and the tab control set it to follow their own
        /// highlight color.
        /// </summary>
        public Color SelectionBackColor
        {
            get => _selectionBackColor.Value;
            set
            {
                _selectionBackColor.Set(value);
                Invalidate();
            }
        }

        // The designer writes a color only where it was set (the defaults follow the theme, they are not stored).
        private bool ShouldSerializeSelectionBackColor()
        {
            return _selectionBackColor.IsSet;
        }

        private void ResetSelectionBackColor()
        {
            _selectionBackColor.Reset();
            Invalidate();
        }

        private bool ShouldSerializeBorderColor()
        {
            return _borderColor.IsSet;
        }

        private void ResetBorderColor()
        {
            _borderColor.Reset();
            Invalidate();
        }

        // The highlight follows a color that is asked for again each time (the owner control's own, which follows its set
        // and the theme): a menu that is built into a list view, a grid or a tab control takes it from there instead of
        // being handed a color at every change.
        internal void FollowSelectionBackColor(Func<Color> source)
        {
            _selectionBackColor.SetDefault(source);
            Invalidate();
        }

        /// <summary>
        /// The frame of the menu and the border of a check mark's box. Defaults to the neutral
        /// outline (3:1 against the menu, as on the other controls), whatever <see cref="Colors"/>
        /// is; set it to frame the menu in the accent or any other color.
        /// </summary>
        public Color BorderColor
        {
            get => _borderColor.Value;
            set
            {
                _borderColor.Set(value);
                Invalidate();
            }
        }

        // A submenu is a drop-down of its own that takes the renderer of its owner but not the
        // image and check margins of this menu. They are set on the whole tree at every opening,
        // not once when an item is added, because items can still come until the menu shows. After the Opening event,
        // not before: that is where applications fill a menu on demand.
        /// <inheritdoc/>
        protected override void OnOpening(CancelEventArgs e)
        {
            base.OnOpening(e);

            if (!e.Cancel)
                ApplyThemeToSubmenus(Items);
        }

        private void ApplyThemeToSubmenus(ToolStripItemCollection items)
        {
            foreach (ToolStripItem item in items)
            {
                // Every menu item, not just those with children now: an application can fill a
                // submenu when it is about to drop down (DropDownOpening), after this ran.
                if (item is ToolStripMenuItem menuItem
                    && menuItem.DropDown is ToolStripDropDownMenu dropDown)
                {
                    dropDown.ShowImageMargin = ShowImageMargin;
                    dropDown.ShowCheckMargin = ShowCheckMargin;

                    ApplyThemeToSubmenus(menuItem.DropDownItems);
                }
            }
        }

        private sealed class ThemedRenderer : ToolStripProfessionalRenderer
        {
            private readonly ContextMenuStrip _menu;

            public ThemedRenderer(ContextMenuStrip menu) : base(new ThemedColorTable(menu))
            {
                _menu = menu;
                RoundedEdges = false;
            }

            protected override void OnRenderItemText(ToolStripItemTextRenderEventArgs e)
            {
                e.TextColor = GetForeColor(e.Item);
                base.OnRenderItemText(e);
            }

            // The box of a checked item. Drawn here as a whole: the standard renderer fills it with the light blue of the system,
            // which no color of the table changes.
            protected override void OnRenderItemCheck(ToolStripItemImageRenderEventArgs e)
            {
                DrawCheckBox(e);

                // (The picture of an item is drawn with OnRenderItemImage.)
                if (e.Item.Image == null || e.Item.Owner is ToolStripDropDownMenu dropDown && dropDown.ShowCheckMargin)
                    DrawMark(e.Graphics, e.ImageRectangle, GetForeColor(e.Item), (e.Item as ToolStripMenuItem)?.CheckState == CheckState.Indeterminate);
            }

            // For a checked item the standard renderer puts its light blue box behind the picture, too.
            protected override void OnRenderItemImage(ToolStripItemImageRenderEventArgs e)
            {
                SymbolMenuItem symbol = e.Item as SymbolMenuItem;

                if (!(e.Item is ToolStripMenuItem item) || item.CheckState == CheckState.Unchecked || e.Image == null)
                {
                    // (A symbol takes the color of the text of its entry.)
                    if (symbol != null && !e.ImageRectangle.IsEmpty)
                    {
                        e.Graphics.DrawImage(symbol.GetPainted(e.ImageRectangle.Size, GetForeColor(e.Item)), e.ImageRectangle);
                        return;
                    }

                    base.OnRenderItemImage(e);
                    return;
                }

                // Without a margin of its own for the mark, the picture stands in the box: the frame says that the item is checked.
                if (!(item.Owner is ToolStripDropDownMenu dropDown && dropDown.ShowCheckMargin))
                    DrawCheckBox(e);

                if (symbol != null)
                    e.Graphics.DrawImage(symbol.GetPainted(e.ImageRectangle.Size, GetForeColor(e.Item)), e.ImageRectangle);
                else if (item.Enabled)
                    e.Graphics.DrawImage(e.Image, e.ImageRectangle);
                else
                    ControlPaint.DrawImageDisabled(e.Graphics, e.Image, e.ImageRectangle.X, e.ImageRectangle.Y, Color.Transparent);
            }

            private void DrawCheckBox(ToolStripItemImageRenderEventArgs e)
            {
                Rectangle box = Rectangle.Inflate(e.ImageRectangle, 2, 2);
                Color fill = e.Item.Selected && e.Item.Enabled ? ColorTable.CheckSelectedBackground : ColorTable.CheckBackground;

                using (var brush = new SolidBrush(fill))
                    e.Graphics.FillRectangle(brush, box);

                using (var border = new Pen(ColorTable.ButtonSelectedBorder))
                    e.Graphics.DrawRectangle(border, box.X, box.Y, box.Width - 1, box.Height - 1);
            }

            // A check mark, or a small square for "neither".
            private static void DrawMark(Graphics graphics, Rectangle area, Color color, bool indeterminate)
            {
                System.Drawing.Drawing2D.SmoothingMode before = graphics.SmoothingMode;
                graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

                if (indeterminate)
                {
                    using (var brush = new SolidBrush(color))
                        graphics.FillRectangle(brush, Rectangle.Inflate(area, -area.Width / 3, -area.Height / 3));
                }
                else
                {
                    using (var pen = new Pen(color, Math.Max(1.6f, area.Width / 10f)))
                    {
                        graphics.DrawLines(pen, new[]
                        {
                            new PointF(area.X + area.Width * 0.2f, area.Y + area.Height * 0.52f),
                            new PointF(area.X + area.Width * 0.42f, area.Y + area.Height * 0.73f),
                            new PointF(area.X + area.Width * 0.8f, area.Y + area.Height * 0.3f),
                        });
                    }
                }

                graphics.SmoothingMode = before;
            }

            protected override void OnRenderArrow(ToolStripArrowRenderEventArgs e)
            {
                e.ArrowColor = GetForeColor(e.Item);
                base.OnRenderArrow(e);
            }

            private Color GetForeColor(ToolStripItem item)
            {
                if (!item.Enabled)
                    return UIColors.GetDisabledText(UIColors.BackgroundMediumElevated);

                bool highlighted = item.Selected || item.Pressed;

                if (!highlighted)
                    return UIColors.TextPrimary;

                // The set's own text, on its own fill; an explicit selection color gets the best
                // text for that color.
                if (_menu.ResolvedColors != null && !_menu._selectionBackColor.IsSet)
                    return item.Pressed ? _menu.ResolvedColors.PressedText : _menu.ResolvedColors.HoverText;

                return UIColors.GetContrastingForeColor(_menu.SelectionBackColor);
            }
        }

        // Every color is read from UIColors and the menu on each access, not kept from the
        // construction, so a long-lived menu follows a later change of theme or colors.
        private sealed class ThemedColorTable : ProfessionalColorTable
        {
            private readonly ContextMenuStrip _menu;

            public ThemedColorTable(ContextMenuStrip menu)
            {
                _menu = menu;
            }

            private Color Selection => _menu.SelectionBackColor;

            public override Color ToolStripDropDownBackground => UIColors.BackgroundMediumElevated;
            public override Color ImageMarginGradientBegin => UIColors.BackgroundMediumElevated;
            public override Color ImageMarginGradientMiddle => UIColors.BackgroundMediumElevated;
            public override Color ImageMarginGradientEnd => UIColors.BackgroundMediumElevated;

            // The frame and the border of a check mark's box.
            public override Color MenuBorder => _menu.BorderColor;
            public override Color ButtonSelectedBorder => _menu.BorderColor;

            public override Color SeparatorDark => UIColors.BorderLight;
            public override Color SeparatorLight => UIColors.BorderLight;

            // Shifted away from the current fill (darker on a light one, lighter on a dark one),
            // not a fixed color: BorderLight is also the default fill, and a border in the
            // fill's own color is invisible.
            public override Color MenuItemBorder
            {
                get
                {
                    Color fill = Selection;
                    bool fillIsLight = UIColors.IsLight(fill);
                    return fillIsLight ? UIColors.Darken(fill, 40) : UIColors.Lighten(fill, 40);
                }
            }

            public override Color MenuItemSelectedGradientBegin => Selection;
            public override Color MenuItemSelectedGradientEnd => Selection;

            public override Color MenuItemPressedGradientBegin => PressedFill;
            public override Color MenuItemPressedGradientMiddle => PressedFill;
            public override Color MenuItemPressedGradientEnd => PressedFill;

            public override Color CheckBackground => UIColors.BackgroundMediumElevated;
            public override Color CheckSelectedBackground => Selection;
            public override Color CheckPressedBackground => PressedFill;

            // One value backing all four "pressed" roles above: the set's pressed color (readable
            // for its text), else the selection fill darkened.
            private Color PressedFill
            {
                get
                {
                    if (_menu.ResolvedColors != null && !_menu._selectionBackColor.IsSet)
                        return UIColors.GetReadableFill(_menu.ResolvedColors.Pressed, _menu.ResolvedColors.PressedText);

                    return UIColors.Darken(Selection, 30);
                }
            }
        }
    }
}
