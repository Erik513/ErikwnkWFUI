using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using ErikwnkWFUI.Helpers;
using ErikwnkWFUI.Styles;

namespace ErikwnkWFUI.Controls
{
    /// <summary>
    /// A spinner over a control while it is busy, made by <c>UIStyles.Spinners.ShowOverlay</c>: the control is seen dimmed behind it
    /// and cannot be used; disposing takes it away and gives back what was there (<c>Enabled</c> and the focus). Shown again for a
    /// control that is covered already, it stays one overlay, which goes when every one that was asked for is disposed.
    /// </summary>
    public sealed class LoadingOverlay : IDisposable
    {
        private static readonly ConditionalWeakTable<Control, Cover> Covers = new ConditionalWeakTable<Control, Cover>();

        private Cover _cover;

        private LoadingOverlay(Cover cover)
        {
            _cover = cover;
        }

        /// <summary>The text under the spinner, to say how far it is, say.</summary>
        public string Text
        {
            get { return _cover == null ? "" : _cover.Caption; }
            set
            {
                if (_cover != null)
                    _cover.SetText(value);
            }
        }

        internal static LoadingOverlay Show(Control target, string text, UIColorSet colors)
        {
            if (target == null)
                throw new ArgumentNullException(nameof(target));

            if (target.IsDisposed)
                throw new ObjectDisposedException(nameof(target));

            Cover cover;

            if (!Covers.TryGetValue(target, out cover))
            {
                cover = new Cover(target, colors);
                Covers.Add(target, cover);
            }

            cover.Count++;

            if (!string.IsNullOrEmpty(text) || cover.Count == 1)
                cover.SetText(text);

            return new LoadingOverlay(cover);
        }

        /// <summary>Takes the overlay away (when no other one asked for it); it can be called from any thread, and more than once.</summary>
        public void Dispose()
        {
            Cover cover = _cover;

            if (cover == null)
                return;

            _cover = null;

            if (cover.InvokeRequired)
                cover.BeginInvoke(new Action(cover.Release));
            else
                cover.Release();
        }

        // The overlay itself. It lies on the window, not in the covered control: a table or flow layout would give it a place of
        // its own, and a list has no room for children.
        internal sealed class Cover : Panel
        {
            private const int SpinnerSize96 = 40;
            private const int TextRoom96 = 260;
            private const int DimAlpha = 170;

            private readonly Control _target;
            private readonly Control _host;
            private readonly List<Control> _watched = new List<Control>();
            private readonly List<Control> _locked = new List<Control>();
            private readonly Control _focused;
            private Bitmap _picture;
            private Point _shift;
            private bool _released;

            public readonly Spinner Spinner;
            public int Count;
            public string Caption = "";

            public Cover(Control target, UIColorSet colors)
            {
                _target = target;
                _host = (Control)target.FindForm() ?? TopOf(target);
                DoubleBuffered = true;
                SetStyle(ControlStyles.ResizeRedraw | ControlStyles.Selectable, true);
                BackColor = SurfaceColor.Of(target);
                Cursor = Cursors.WaitCursor;

                Spinner = colors == null ? UIStyles.Spinners.CreatePrimary(SpinnerSize96) : UIStyles.Spinners.CreateStandard(SpinnerSize96, 0, colors);
                Spinner.TextPosition = SpinnerTextPosition.Below;
                Controls.Add(Spinner);

                IContainerControl container = _host as IContainerControl;
                Control active = container == null ? null : Deepest(container);
                _focused = active != null && (active == target || target.Contains(active)) ? active : null;

                // The picture is taken before the control is locked, so that it does not look disabled.
                _host.Controls.Add(this);
                Visible = false;
                Place();

                Lock();

                // (The focus must not stay on the window, where Enter would press a button.)
                if (_focused != null)
                    Select();

                for (Control control = target; control != null && control != _host; control = control.Parent)
                    Watch(control);

                _host.SizeChanged += OnMoved;
                _host.ControlAdded += OnControlAdded;
                target.Disposed += OnTargetDisposed;
            }

            private static Control TopOf(Control control)
            {
                while (control.Parent != null)
                    control = control.Parent;

                return control;
            }

            private static Control Deepest(IContainerControl container)
            {
                Control active = container.ActiveControl;

                while (active is IContainerControl inner && inner.ActiveControl != null)
                    active = inner.ActiveControl;

                return active;
            }

            public void SetText(string text)
            {
                Caption = text ?? "";
                PlaceSpinner();
            }

            // A window cannot be disabled without the overlay on it: its controls are, but not the title bar (it can still be closed).
            private void Lock()
            {
                IEnumerable<Control> controls = _target == _host
                    ? _host.Controls.Cast<Control>().Where(control => control != this && !(control is TitleBarControl))
                    : new[] { _target };

                foreach (Control control in controls.Where(control => control.Enabled).ToList())
                {
                    control.Enabled = false;
                    _locked.Add(control);
                }
            }

            private void Watch(Control control)
            {
                _watched.Add(control);
                control.SizeChanged += OnMoved;
                control.LocationChanged += OnMoved;
                control.VisibleChanged += OnMoved;
            }

            private void OnMoved(object sender, EventArgs e)
            {
                Place();
            }

            private void OnControlAdded(object sender, ControlEventArgs e)
            {
                if (e.Control != this)
                    BringToFront();
            }

            private void OnTargetDisposed(object sender, EventArgs e)
            {
                Count = 1;
                Release();
            }

            // Where the covered control is seen on the window: cut off by the panels it lies in.
            private Rectangle Area(out Point shift)
            {
                shift = Point.Empty;

                if (_target == _host)
                {
                    Rectangle all = _host.ClientRectangle;
                    int top = _host.Controls.OfType<TitleBarControl>().Where(bar => bar.Dock == DockStyle.Top).Select(bar => bar.Bottom).DefaultIfEmpty(0).Max();

                    return new Rectangle(all.X, top, all.Width, Math.Max(0, all.Height - top));
                }

                Rectangle whole = _host.RectangleToClient(_target.Parent.RectangleToScreen(_target.Bounds));
                Rectangle seen = whole;

                for (Control parent = _target.Parent; parent != null && parent != _host; parent = parent.Parent)
                    seen.Intersect(_host.RectangleToClient(parent.RectangleToScreen(parent.ClientRectangle)));

                shift = new Point(seen.X - whole.X, seen.Y - whole.Y);

                return seen;
            }

            private void Place()
            {
                if (_released || (_target != _host && _target.Parent == null))
                    return;

                Point shift;
                Rectangle area = Area(out shift);

                // (Not Control.Visible before the window is shown: it is false then for every control.)
                bool hidden = _host.Visible && !_target.Visible;

                if (area.Width <= 0 || area.Height <= 0 || hidden)
                {
                    Visible = false;

                    return;
                }

                if (Bounds != area || shift != _shift || _picture == null)
                {
                    _shift = shift;
                    Bounds = area;
                    TakePicture();
                }

                Visible = true;
                BringToFront();
                PlaceSpinner();
            }

            private void TakePicture()
            {
                _picture?.Dispose();
                _picture = null;

                if (_target.Width <= 0 || _target.Height <= 0)
                    return;

                var whole = new Bitmap(_target.Width, _target.Height);
                bool shown = Visible;

                // (A window as the covered control would be in its own picture with the overlay on it.)
                if (_target == _host)
                    Visible = false;

                _target.DrawToBitmap(whole, new Rectangle(Point.Empty, _target.Size));

                if (_target == _host)
                    Visible = shown;

                _picture = whole;

                // (The picture of a window has its frame in it: the part the overlay covers starts inside of it.)
                if (_target == _host)
                {
                    Point client = _host.PointToScreen(Point.Empty);
                    Point frame = _host.Parent == null ? new Point(client.X - _host.Left, client.Y - _host.Top) : Point.Empty;
                    _shift = new Point(frame.X + Left, frame.Y + Top);
                }
            }

            private void PlaceSpinner()
            {
                int size = Dpi.Scale(this, SpinnerSize96);
                size = Math.Max(8, Math.Min(size, Math.Min(Width, Height) - 4));

                // (No room for the text: the ring alone.)
                bool withText = Caption.Length > 0 && Height >= size + Spinner.Font.Height * 2;
                Spinner.Text = withText ? Caption : "";
                Spinner.Size = withText
                    ? new Size(Math.Min(Width, Dpi.Scale(this, TextRoom96)), size + Spinner.Font.Height + Dpi.Scale(this, 10))
                    : new Size(size, size);
                Spinner.Location = new Point((Width - Spinner.Width) / 2, (Height - Spinner.Height) / 2);
            }

            protected override void OnPaintBackground(PaintEventArgs e)
            {
                base.OnPaintBackground(e);

                if (_picture != null)
                    e.Graphics.DrawImageUnscaled(_picture, -_shift.X, -_shift.Y);

                using (var dim = new SolidBrush(Color.FromArgb(DimAlpha, BackColor)))
                    e.Graphics.FillRectangle(dim, ClientRectangle);
            }

            public void Release()
            {
                if (_released || --Count > 0)
                    return;

                _released = true;
                Covers.Remove(_target);

                foreach (Control control in _watched)
                {
                    control.SizeChanged -= OnMoved;
                    control.LocationChanged -= OnMoved;
                    control.VisibleChanged -= OnMoved;
                }

                _host.SizeChanged -= OnMoved;
                _host.ControlAdded -= OnControlAdded;
                _target.Disposed -= OnTargetDisposed;

                bool hadFocus = ContainsFocus;

                foreach (Control control in _locked.Where(control => !control.IsDisposed))
                    control.Enabled = true;

                if (_focused != null && !_focused.IsDisposed && (hadFocus || !_host.ContainsFocus))
                    _focused.Select();

                _picture?.Dispose();
                Dispose();
            }
        }
    }
}
