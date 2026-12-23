using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using ErikwnkWFUI.Helpers;
using ErikwnkWFUI.Native;
using ErikwnkWFUI.Styles;
using static ErikwnkWFUI.Native.NativeMethods;

namespace ErikwnkWFUI.Controls
{
    /// <summary>
    /// What the three input fields of the library (text box, combo box, numeric up/down) have in common: the one
    /// background color, the dimmed one when disabled, and the color of the frame around the field. The frame of a field
    /// whose border is part of its window (the text box and the numeric up/down with a border) is painted over the
    /// system's in <see cref="AttachFrame"/>; a text box also gets its line moved to the middle there (the system puts it at
    /// the top edge), by making the client area start lower and painting that strip in the color of the field.
    /// The combo box draws its own frame and only takes the background from here.
    /// </summary>
    internal static class InputField
    {
        /// <summary>The background of an input field in the current theme - one role for all of them.</summary>
        public static Color Background
        {
            get { return UIColors.BackgroundLight; }
        }

        /// <summary>
        /// The background of a disabled field: a recessed one, a little darker than the enabled field (less on a light
        /// theme, where a dark field would be a heavy block). Dark enough on a dark theme that the text Windows draws in
        /// a disabled field (its gray, 109) keeps a contrast of 3:1.
        /// </summary>
        public static Color GetDisabledBackground(Color enabled)
        {
            return UIColors.DarkenByShare(enabled, UIColors.IsLight(enabled) ? 0.06 : 0.30);
        }

        /// <summary>
        /// The background of a text box that is read-only: set apart from an editable one, but less than a disabled one (half as far): the text
        /// can be read, selected and copied, only not changed.
        /// </summary>
        public static Color GetReadOnlyBackground(Color enabled)
        {
            return UIColors.DarkenByShare(enabled, UIColors.IsLight(enabled) ? 0.03 : 0.15);
        }

        /// <summary>
        /// Keeps the background of the field the one of its state: the field background when enabled, the dimmed one
        /// when disabled (a text box that is read-only has a slightly dimmed one), taken anew on a change of the theme. A color set by
        /// hand stays.
        /// </summary>
        public static void FollowBackground(Control control)
        {
            FollowBackground(control, () => Background);
        }

        /// <summary>
        /// The same for a field that has no fill of its own: the background is the page it stands on (the first opaque background of its
        /// parents), taken anew when the page, its parents or the theme change. A text box cannot be transparent (the system paints it), so it
        /// is given the color of what is behind it.
        /// </summary>
        public static void FollowPage(Control control)
        {
            Func<Color> page = () => GetPageColor(control);
            FollowBackground(control, page, TrackPage(control));
        }

        private static void FollowBackground(Control control, Func<Color> background, Action<Action> onPageChanged = null)
        {
            Color applied = Resolve(control, background);
            control.BackColor = applied;

            Action refresh = () =>
            {
                if (control.BackColor != applied)
                    return; // set by hand

                applied = Resolve(control, background);
                control.BackColor = applied;
            };

            onPageChanged?.Invoke(refresh);

            control.EnabledChanged += (sender, e) => refresh();

            TextBoxBase textBox = control as TextBoxBase;

            if (textBox != null)
                textBox.ReadOnlyChanged += (sender, e) => refresh();

            ThemeWatcher.Attach(control, refresh);
        }

        private static Color Resolve(Control control, Func<Color> background)
        {
            Color enabled = background();

            if (!control.Enabled)
                return GetDisabledBackground(enabled);

            TextBoxBase textBox = control as TextBoxBase;

            return textBox != null && textBox.ReadOnly ? GetReadOnlyBackground(enabled) : enabled;
        }

        // Tells what to do when the page of the control changes: another parent, or a color of one of its parents. The events of the parents
        // are taken on again each time (the chain changes) and let go when the control is disposed, so that a parent does not keep it alive.
        private static Action<Action> TrackPage(Control control)
        {
            return refresh =>
            {
                List<Control> hooked = new List<Control>();
                EventHandler changed = null;

                Action unhook = () =>
                {
                    foreach (Control parent in hooked)
                    {
                        parent.BackColorChanged -= changed;
                        parent.ParentChanged -= changed;
                    }

                    hooked.Clear();
                };

                Action hook = () =>
                {
                    for (Control parent = control.Parent; parent != null; parent = parent.Parent)
                    {
                        parent.BackColorChanged += changed;
                        parent.ParentChanged += changed;
                        hooked.Add(parent);
                    }
                };

                changed = (sender, e) =>
                {
                    unhook();
                    hook();
                    refresh();
                };

                control.ParentChanged += changed;
                control.Disposed += (sender, e) => unhook();
                hook();
            };
        }

        /// <summary>The color of the page a control stands on: the first opaque background of its parents.</summary>
        public static Color GetPageColor(Control control)
        {
            return SurfaceColor.Of(control.Parent);
        }

        /// <summary>
        /// The frame around a field: a quiet outline seen against the page (in the tint of the color set, if the field has one), and with the
        /// focus a stronger one - for a field without a set a lighter gray (not the color of the text), with a set the color of the set (brought
        /// to where it is seen against the field).
        /// </summary>
        public static Color GetFrameColor(Control control, UIColorSet colors, bool focused)
        {
            return GetFrameColor(control, colors, focused, Color.Empty, Color.Empty);
        }

        /// <summary>
        /// The same, where <paramref name="borderColor"/> (at rest) and <paramref name="focusBorderColor"/> (with the focus) replace the colors the
        /// library works out when they are set (not empty).
        /// </summary>
        public static Color GetFrameColor(Control control, UIColorSet colors, bool focused, Color borderColor, Color focusBorderColor)
        {
            if (!focused || !control.Enabled)
            {
                if (!borderColor.IsEmpty)
                    return borderColor;

                Color page = GetPageColor(control);

                return colors == null ? UIColors.GetOutlineColor(page) : UIColors.GetTintedOutline(UIColors.EnsureContrast(colors.Hover, control.BackColor, 3.0), page);
            }

            if (!focusBorderColor.IsEmpty)
                return focusBorderColor;

            if (colors != null)
                return UIColors.EnsureContrast(colors.Hover, control.BackColor, 3.0);

            // (Not the color of the text - white in the dark theme: the outline moved most of the way to it.)
            Color outline = UIColors.GetOutlineColor(GetPageColor(control));

            return UIColors.EnsureContrast(UIColors.BlendToward(outline, control.ForeColor, FocusFrameShare), control.BackColor, 3.0);
        }

        // How far the frame of a field with the focus is from its quiet outline toward the color of the text (without a color set).
        private const double FocusFrameShare = 0.6;

        /// <summary>
        /// How far the single line of a text box is moved down to stand in the middle of the box. The system puts the line
        /// at the top edge, so with the usual small fonts it sits two pixels too high (measured for 8 to 24 points: 2 up to
        /// a line height of 16, 1 up to 22, then none; with very large fonts the line is slightly too low, which an inset
        /// cannot correct).
        /// </summary>
        public static int GetTextTopInset(System.Windows.Forms.TextBox textBox)
        {
            // (Without a border the box is as high as its line: nothing to center in.)
            if (textBox.Multiline || textBox.BorderStyle == BorderStyle.None)
                return 0;

            int lineHeight = textBox.Font.Height;

            return lineHeight <= 16 ? 2 : lineHeight <= 22 ? 1 : 0;
        }

        /// <summary>
        /// The same for any control whose border is part of its window: <paramref name="hasBorder"/> says whether it has
        /// one now, <paramref name="color"/> gives the color of the frame in the current state. The border is part of the window outside its
        /// client area, so it is painted over after the system has drawn it. Returns what paints the frame again (after the color has changed).
        /// </summary>
        public static Action AttachFrame(Control control, Func<bool> hasBorder, Func<Color> color, Func<int> topInset = null)
        {
            FrameWindow frame = new FrameWindow(control, hasBorder, color, topInset ?? (() => 0));

            control.HandleCreated += (sender, e) => frame.AssignHandle(control.Handle);
            control.HandleDestroyed += (sender, e) => frame.ReleaseHandle();
            control.Enter += (sender, e) => frame.Redraw();
            control.Leave += (sender, e) => frame.Redraw();
            control.GotFocus += (sender, e) => frame.Redraw();
            control.LostFocus += (sender, e) => frame.Redraw();
            control.EnabledChanged += (sender, e) => frame.Redraw();
            control.BackColorChanged += (sender, e) => frame.Redraw();
            control.ParentChanged += (sender, e) => frame.Redraw();
            control.FontChanged += (sender, e) => frame.Recalculate();
            ThemeWatcher.Attach(control, frame.Redraw);

            if (control.IsHandleCreated)
                frame.AssignHandle(control.Handle);

            return frame.Redraw;
        }

        private sealed class FrameWindow : NativeWindow
        {

            private readonly Control _control;
            private readonly Func<bool> _hasBorder;
            private readonly Func<Color> _color;
            private readonly Func<int> _topInset;

            public FrameWindow(Control control, Func<bool> hasBorder, Func<Color> color, Func<int> topInset)
            {
                _control = control;
                _hasBorder = hasBorder;
                _color = color;
                _topInset = topInset;
            }

            protected override void OnHandleChange()
            {
                base.OnHandleChange();

                // The window was made before this took it over: its client area is measured again with the inset.
                if (Handle != IntPtr.Zero)
                    Recalculate();
            }

            public void Redraw()
            {
                if (Handle != IntPtr.Zero)
                    RedrawWindow(Handle, IntPtr.Zero, IntPtr.Zero, RDW_FRAME | RDW_INVALIDATE);
            }

            // The client area is measured anew (the inset depends on the font).
            public void Recalculate()
            {
                if (Handle != IntPtr.Zero)
                    SetWindowPos(Handle, IntPtr.Zero, 0, 0, 0, 0, SWP_NOMOVE | SWP_NOSIZE | SWP_NOZORDER | SWP_NOACTIVATE | SWP_FRAMECHANGED);
            }

            protected override void WndProc(ref Message m)
            {
                // (The top of the window the system is about to measure: the first rectangle of the parameters, or the only one.)
                int proposedTop = 0;

                if (m.Msg == WM_NCCALCSIZE && m.LParam != IntPtr.Zero)
                    proposedTop = ((NativeRect)System.Runtime.InteropServices.Marshal.PtrToStructure(m.LParam, typeof(NativeRect))).Top;

                // The system paints the border of the window in its own colors (a white edge) whenever it paints the non-client area, as the
                // mouse crosses the frame, say - and the frame was painted over again after that: a flash. The paint is asked to leave the line of
                // the frame alone, which is painted here and nowhere else.
                if (m.Msg == WM_NCPAINT && _hasBorder())
                {
                    PaintNonClientWithoutTheFrame(ref m);

                    return;
                }

                base.WndProc(ref m);

                if (m.Msg == WM_NCCALCSIZE)
                {
                    Inset(m, proposedTop);
                }
                else if (m.Msg == WM_NCPAINT || m.Msg == WM_PAINT)
                {
                    // Also after the paint of the client area: the system draws a line of its own in the strip that the inset makes, and not
                    // only with the paint of the frame - on the screen it was there again after the client area had been painted.
                    IntPtr hdc = GetWindowDC(Handle);

                    if (hdc == IntPtr.Zero)
                        return;

                    try
                    {
                        PaintNonClient(hdc);
                    }
                    finally
                    {
                        ReleaseDC(Handle, hdc);
                    }
                }
                else if (m.Msg == WM_PRINT && ((long)m.LParam & PRF_NONCLIENT) != 0)
                {
                    PaintNonClient(m.WParam);
                }
            }

            // WM_NCPAINT for the whole non-client area except the outermost line (the region of the paint: all of the window, or the part the system
            // wants painted, without that line); then the frame is painted over what the system left.
            private void PaintNonClientWithoutTheFrame(ref Message m)
            {
                NativeRect window;

                if (!GetWindowRect(Handle, out window))
                {
                    base.WndProc(ref m);

                    return;
                }

                int width = window.Right - window.Left;
                int height = window.Bottom - window.Top;
                // (The region of WM_NCPAINT is in the coordinates of the screen, not of the window.)
                IntPtr inner = CreateRectRgn(window.Left + 1, window.Top + 1, window.Left + Math.Max(2, width - 1), window.Top + Math.Max(2, height - 1));
                IntPtr clipped = inner;
                IntPtr given = m.WParam;

                if (given != IntPtr.Zero && given != (IntPtr)1)
                {
                    clipped = CreateRectRgn(0, 0, 0, 0);
                    CombineRgn(clipped, given, inner, RGN_AND);
                }

                try
                {
                    m.WParam = clipped;
                    base.WndProc(ref m);
                }
                finally
                {
                    m.WParam = given;

                    if (clipped != inner)
                        DeleteObject(clipped);

                    DeleteObject(inner);
                }

                IntPtr hdc = GetWindowDC(Handle);

                if (hdc == IntPtr.Zero)
                    return;

                try
                {
                    PaintNonClient(hdc);
                }
                finally
                {
                    ReleaseDC(Handle, hdc);
                }
            }

            // The client area the system worked out (the first rectangle of the parameters, or the only one) starts lower.
            private void Inset(Message m, int proposedTop)
            {
                int inset = _topInset();

                if (inset <= 0 || m.LParam == IntPtr.Zero)
                    return;

                NativeRect client = (NativeRect)System.Runtime.InteropServices.Marshal.PtrToStructure(m.LParam, typeof(NativeRect));

                if (client.Bottom - client.Top <= inset + 4)
                    return;

                // (The border of the window the system keeps (one pixel) is part of the room that the line is moved down by.)
                client.Top += Math.Max(0, inset - (client.Top - proposedTop));
                System.Runtime.InteropServices.Marshal.StructureToPtr(client, m.LParam, false);
            }

            // What the system leaves to the window around its client area: the strip made by the inset in the color of the
            // field, and the frame.
            private void PaintNonClient(IntPtr hdc)
            {
                NativeRect window;
                NativeRect client;

                if (!GetWindowRect(Handle, out window) || !GetClientRect(Handle, out client))
                    return;

                int width = window.Right - window.Left;
                int height = window.Bottom - window.Top;
                int inset = _topInset();
                bool hasBorder = _hasBorder();
                int border = hasBorder ? Math.Min(1, Math.Max(0, (width - (client.Right - client.Left)) / 2)) : 0;

                using (Graphics g = Graphics.FromHdc(hdc))
                {
                    if (inset > 0)
                    {
                        // One row more than the inset: the system draws a line of its own at the lower edge of the area it
                        // thinks is its border, which would show as a second line under the frame.
                        using (SolidBrush back = new SolidBrush(_control.BackColor))
                            g.FillRectangle(back, border, border, width - 2 * border, inset + 1);
                    }

                    if (hasBorder)
                    {
                        using (Pen pen = new Pen(_color()))
                            g.DrawRectangle(pen, 0, 0, width - 1, height - 1);

                        FieldCorners.Paint(g, new Size(width, height), FieldCorners.Radius(_control), GetPageColor(_control), _control.BackColor, _color(), 1f);
                    }
                }
            }
        }
    }
}
