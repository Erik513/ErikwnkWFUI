using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace ErikwnkWFUI.Controls
{
    /// <summary>
    /// A panel that keeps its controls as one block in its middle, one under the other or side by side, whatever size it has; made by
    /// <c>UIStyles.Panels.CreateCentered</c> and <c>CreateCenteredRow</c>. The controls keep their own size; their <see cref="Control.Margin"/>
    /// is the room between them. A hidden control takes no room. Where the panel is too small for the block, it scrolls.
    /// </summary>
    public sealed class CenteredPanel : Panel
    {
        private readonly bool _sideBySide;
        private bool _placing;

        internal CenteredPanel(bool sideBySide)
        {
            _sideBySide = sideBySide;
            AutoScroll = true;
            DoubleBuffered = true;
        }

        /// <inheritdoc/>
        protected override void OnLayout(LayoutEventArgs levent)
        {
            base.OnLayout(levent);
            Place();
        }

        private void Place()
        {
            if (_placing)
                return;

            _placing = true;

            try
            {
                // (In the order they were added: the first one added is the last one in the z-order only when it was brought forward.)
                Control[] controls = Controls.Cast<Control>().Where(IsShown).ToArray();

                Size block = Size.Empty;

                foreach (Control control in controls)
                {
                    Size size = Outer(control);
                    block = _sideBySide
                        ? new Size(block.Width + size.Width, Math.Max(block.Height, size.Height))
                        : new Size(Math.Max(block.Width, size.Width), block.Height + size.Height);
                }

                AutoScrollMinSize = block;

                Size room = ClientSize;
                Point corner = new Point(Math.Max(0, (room.Width - block.Width) / 2), Math.Max(0, (room.Height - block.Height) / 2));
                corner.Offset(AutoScrollPosition);
                int along = _sideBySide ? corner.X : corner.Y;

                foreach (Control control in controls)
                {
                    Size size = Outer(control);
                    Point place = _sideBySide
                        ? new Point(along, corner.Y + (block.Height - size.Height) / 2)
                        : new Point(corner.X + (block.Width - size.Width) / 2, along);

                    control.Location = new Point(place.X + control.Margin.Left, place.Y + control.Margin.Top);
                    along += _sideBySide ? size.Width : size.Height;
                }
            }
            finally
            {
                _placing = false;
            }
        }

        // Not Control.Visible: that is false for every control of a window that is not shown yet.
        private static bool IsShown(Control control)
        {
            return (bool)GetStateMethod.Invoke(control, new object[] { StateVisible });
        }

        private const int StateVisible = 2;

        private static readonly System.Reflection.MethodInfo GetStateMethod = typeof(Control).GetMethod(
            "GetState", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic);

        private static Size Outer(Control control)
        {
            return new Size(control.Width + control.Margin.Horizontal, control.Height + control.Margin.Vertical);
        }
    }
}
