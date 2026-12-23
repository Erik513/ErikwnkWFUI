using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace ErikwnkWFUI.Controls
{
    // Moving a tab by dragging it, and closing one with the middle button.
    public partial class TabControl : ReadOnlyTabControl
    {
        private bool _allowUserToReorderTabs = true;
        private bool _closeTabOnMiddleClick = true;

        private TabPage _pressedPage;
        private Point _pressedAt;
        private int _pressedIndex = -1;
        private bool _isDraggingTab;
        private TabPage _middlePressedPage;
        private bool _isMovingPage;

        /// <summary>Raised after the user dragged a tab to another place (once, when the button is let go).</summary>
        public event EventHandler<TabMovedEventArgs> TabMoved;

        /// <summary>
        /// Lets the user drag a tab to another place among the others. On by default. Not with more than one row of tabs, where the
        /// native control moves the rows about by itself.
        /// </summary>
        [DefaultValue(true)]
        public bool AllowUserToReorderTabs
        {
            get => _allowUserToReorderTabs;
            set => _allowUserToReorderTabs = value;
        }

        /// <summary>
        /// Whether a click with the middle button closes the tab, as in a browser. On by default; only where the user may close
        /// it (<see cref="AllowUserToCloseTabs"/>, <see cref="SetTabClosable"/>, never the last one), and <see cref="TabClosing"/> is asked.
        /// </summary>
        [DefaultValue(true)]
        public bool CloseTabOnMiddleClick
        {
            get => _closeTabOnMiddleClick;
            set => _closeTabOnMiddleClick = value;
        }

        /// <summary>
        /// Puts a page at another index, to restore a saved order for example. The selection stays on its page; no event is raised.
        /// </summary>
        public void MoveTab(TabPage tabPage, int newIndex)
        {
            if (tabPage == null)
                throw new ArgumentNullException(nameof(tabPage));

            int index = TabPages.IndexOf(tabPage);

            if (index < 0)
                throw new ArgumentException("The page is not one of this control.", nameof(tabPage));

            if (newIndex < 0 || newIndex >= TabCount)
                throw new ArgumentOutOfRangeException(nameof(newIndex));

            if (index == newIndex)
                return;

            EndRename(commit: true);

            // (Without a window the native control has no say, and Insert does nothing there.)
            _ = Handle;
            _isMovingPage = true;

            try
            {
                // Taking the shown page out would show another one for a moment: its neighbors go past it instead.
                if (tabPage == SelectedTab)
                {
                    int step = newIndex > index ? 1 : -1;

                    for (; index != newIndex; index += step)
                    {
                        TabPage neighbor = TabPages[index + step];
                        TabPages.Remove(neighbor);
                        TabPages.Insert(index, neighbor);
                    }
                }
                else
                {
                    TabPages.Remove(tabPage);
                    TabPages.Insert(newIndex, tabPage);
                }
            }
            finally
            {
                _isMovingPage = false;
                SyncLockSlots();
                Repaint();
            }
        }

        private void RememberPress(MouseEventArgs e)
        {
            int index = GetTabIndexAt(e.Location);
            TabPage page = index >= 0 ? TabPages[index] : null;

            if (e.Button == MouseButtons.Left && e.Clicks == 1)
            {
                _pressedPage = page;
                _pressedIndex = index;
                _pressedAt = e.Location;
                _isDraggingTab = false;
            }
            else if (e.Button == MouseButtons.Middle)
            {
                _middlePressedPage = page;
            }
        }

        /// <inheritdoc/>
        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);

            if (_pressedPage == null || (e.Button & MouseButtons.Left) == 0 || !_allowUserToReorderTabs || RowCount > 1)
                return;

            if (!_isDraggingTab)
            {
                Size slack = SystemInformation.DragSize;
                _isDraggingTab = Math.Abs(e.X - _pressedAt.X) > slack.Width / 2 || Math.Abs(e.Y - _pressedAt.Y) > slack.Height / 2;
            }

            if (_isDraggingTab)
                DragTabTo(e.Location);
        }

        private void DragTabTo(Point location)
        {
            int index = TabPages.IndexOf(_pressedPage);
            bool vertical = Alignment == TabAlignment.Left || Alignment == TabAlignment.Right;

            // (Only the place along the strip counts: the mouse may stray from it.)
            int along = vertical ? location.Y : location.X;
            int target = -1;

            for (int i = 0; i < TabCount && index >= 0; i++)
            {
                Rectangle rect = GetTabRect(i);

                if (i != index && along >= (vertical ? rect.Top : rect.Left) && along < (vertical ? rect.Bottom : rect.Right))
                    target = i;
            }

            if (target < 0)
                return;

            // Not before the mouse is where the dragged tab will be afterwards, or tabs of different widths would swap back and forth.
            Rectangle dragged = GetTabRect(index);
            Rectangle over = GetTabRect(target);
            int length = vertical ? dragged.Height : dragged.Width;
            bool there = target > index
                ? along >= (vertical ? over.Bottom : over.Right) - length
                : along < (vertical ? over.Top : over.Left) + length;

            if (there)
                MoveTab(_pressedPage, target);
        }

        /// <inheritdoc/>
        protected override void OnMouseUp(MouseEventArgs e)
        {
            base.OnMouseUp(e);

            if (e.Button == MouseButtons.Left)
            {
                TabPage page = _pressedPage;
                int from = _pressedIndex;
                bool dragged = _isDraggingTab;
                _pressedPage = null;
                _isDraggingTab = false;

                int to = page == null ? -1 : TabPages.IndexOf(page);

                if (dragged && to >= 0 && to != from)
                    TabMoved?.Invoke(this, new TabMovedEventArgs(page, from, to));
            }
            else if (e.Button == MouseButtons.Middle)
            {
                TabPage page = _middlePressedPage;
                _middlePressedPage = null;

                int index = GetTabIndexAt(e.Location);

                if (_closeTabOnMiddleClick && _allowUserToCloseTabs && index >= 0 && page != null && TabPages[index] == page)
                    CloseTabByUser(index);
            }
        }
    }
}
