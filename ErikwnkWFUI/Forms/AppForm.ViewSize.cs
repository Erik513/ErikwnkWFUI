using System;
using System.Drawing;
using System.Windows.Forms;
using ErikwnkWFUI.Helpers;

namespace ErikwnkWFUI.Forms
{
    // A size of its own for each view the window shows (a web page step, a preview), next to the window's own size.
    public partial class AppForm
    {
        private string _viewName;
        private Size? _viewFirstSize;

        // Whether the window has the size of _viewName (of its own, while that is null) - false while it still has to be applied.
        private bool _viewApplied = true;
        private bool _viewWaitsForRestore;
        private bool _viewLoaded;
        private Size _ownViewSize;
        private bool _ownViewMaximized;
        private Size _shownViewSize;
        private bool _shownViewMaximized;

        /// <summary>
        /// Gives the window the size kept under <paramref name="name"/> (for a view with its own needs: a web page, a preview), and with null the
        /// window's own size again. The window stays around the same middle and on the screen; "maximized" counts as part of the size. A view whose
        /// size was never changed has the window's own size (or <paramref name="firstSize"/>); a size is kept, between runs too, only when it was
        /// changed. <see cref="RememberBoundsKey"/> still keeps the window's own size, also when it is closed while showing a view. In full screen and
        /// while minimized the size follows when the window is back.
        /// </summary>
        /// <param name="name">The name the size is kept under; one per view. Null for the window's own size.</param>
        /// <param name="firstSize">The size of a view that has none kept yet; left out, it starts with the window's own.</param>
        public void UseSizeFor(string name, Size? firstSize = null)
        {
            if (string.IsNullOrEmpty(name))
                name = null;

            if (name == _viewName)
                return;

            LeaveViewSize();

            _viewName = name;
            _viewFirstSize = firstSize;
            _viewApplied = false;

            if (_viewLoaded)
                ApplyViewSize();
        }

        private Size NormalSize
        {
            get { return WindowState == FormWindowState.Normal && !FullScreen ? Size : RestoreBounds.Size; }
        }

        private bool ShownMaximized
        {
            get { return FullScreen ? _stateBeforeFullScreen == FormWindowState.Maximized : WindowState == FormWindowState.Maximized; }
        }

        // Keeps what the user made of the view that is left - or, when the window's own size is left, remembers it to come back to.
        private void LeaveViewSize()
        {
            // (A size that was never applied, or a window not yet there: nothing to keep.)
            if (!_viewApplied || !_viewLoaded)
                return;

            if (_viewName == null)
            {
                _ownViewSize = NormalSize;
                _ownViewMaximized = ShownMaximized;

                return;
            }

            Size size = NormalSize;
            bool maximized = ShownMaximized;

            if (size == _shownViewSize && maximized == _shownViewMaximized)
                return;

            // (The place is of no interest: one that is on a screen for certain, so that it is read again.)
            WindowPlacementStore.Save(ViewKey(_viewName), new Rectangle(Screen.PrimaryScreen.WorkingArea.Location, size), maximized);
            _shownViewSize = size;
            _shownViewMaximized = maximized;
        }

        private static string ViewKey(string name)
        {
            return "view." + name;
        }

        private void ApplyViewSize()
        {
            if (_viewApplied || FullScreen)
                return;

            if (WindowState == FormWindowState.Minimized)
            {
                _viewWaitsForRestore = true;

                return;
            }

            _viewApplied = true;
            _viewWaitsForRestore = false;

            Size size = _ownViewSize;
            bool maximized = _ownViewMaximized;

            if (_viewName != null)
            {
                if (WindowPlacementStore.TryLoad(ViewKey(_viewName), WindowPlacementStore.GetWorkingAreas(), out WindowPlacementStore.Placement kept))
                {
                    size = kept.Bounds.Size;
                    maximized = kept.Maximized;
                }
                else if (_viewFirstSize.HasValue)
                {
                    size = _viewFirstSize.Value;
                    maximized = false;
                }
            }

            if (maximized && _canMaximize && !_isFixedSize)
            {
                WindowState = FormWindowState.Maximized;
            }
            else
            {
                if (WindowState != FormWindowState.Normal)
                    WindowState = FormWindowState.Normal;

                if (size != Size)
                    Bounds = AroundTheSameMiddle(size);
            }

            _shownViewSize = NormalSize;
            _shownViewMaximized = ShownMaximized;
        }

        private Rectangle AroundTheSameMiddle(Size size)
        {
            Rectangle current = WindowState == FormWindowState.Normal ? Bounds : RestoreBounds;
            Rectangle area = Screen.FromRectangle(current).WorkingArea;
            int width = Math.Min(size.Width, area.Width);
            int height = Math.Min(size.Height, area.Height);
            int x = current.X + (current.Width - width) / 2;
            int y = current.Y + (current.Height - height) / 2;

            return new Rectangle(
                Math.Max(area.Left, Math.Min(x, area.Right - width)),
                Math.Max(area.Top, Math.Min(y, area.Bottom - height)),
                width,
                height);
        }

        // The window is there with the place it was restored to: a view that was asked for before takes its size now.
        private void StartViewSize()
        {
            _viewLoaded = true;

            if (_viewName == null)
                return;

            _ownViewSize = NormalSize;
            _ownViewMaximized = ShownMaximized;
            ApplyViewSize();
        }

        /// <inheritdoc/>
        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);

            // (After the restore is through: the system still sets the old size while it runs - .NET Framework.)
            if (_viewWaitsForRestore && WindowState != FormWindowState.Minimized && IsHandleCreated)
            {
                _viewWaitsForRestore = false;
                BeginInvoke(new Action(ApplyViewSize));
            }
        }

        // What the window's own place is - while it shows a view, its own size around the middle it has now.
        private void GetOwnPlace(out Rectangle bounds, out bool maximized)
        {
            bounds = WindowState == FormWindowState.Normal ? Bounds : RestoreBounds;
            maximized = WindowState == FormWindowState.Maximized;

            if (_viewName == null || !_viewLoaded)
                return;

            bounds = AroundTheSameMiddle(_ownViewSize);
            maximized = _ownViewMaximized;
        }
    }
}
