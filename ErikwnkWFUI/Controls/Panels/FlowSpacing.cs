using System.Windows.Forms;

namespace ErikwnkWFUI.Controls
{
    // Keeps the margins of the controls of one flow panel (see FlowLayoutExtensions.SetSpacing): again with every layout, so that
    // controls that are added, removed or hidden, and another direction, are taken into account.
    internal sealed class FlowSpacing
    {
        private readonly System.Windows.Forms.FlowLayoutPanel _panel;
        private bool _applying;

        public FlowSpacing(System.Windows.Forms.FlowLayoutPanel panel)
        {
            _panel = panel;
            panel.Layout += (sender, e) => Apply();
            panel.ControlAdded += (sender, e) => Apply();
            panel.ControlRemoved += (sender, e) => Apply();
            panel.VisibleChanged += (sender, e) => Apply();
        }

        public int Pixels { get; set; }

        public void Apply()
        {
            if (_applying || _panel.IsDisposed)
                return;

            _applying = true;

            try
            {
                Control last = _panel.WrapContents ? null : FindLast();

                foreach (Control child in _panel.Controls)
                {
                    Padding margin = GetMargin(child == last ? 0 : Pixels);

                    if (child.Margin != margin)
                        child.Margin = margin;
                }
            }
            finally
            {
                _applying = false;
            }
        }

        // The last one that takes room. (In a window that is not shown yet no control is Visible: then the last one of all.)
        private Control FindLast()
        {
            bool shown = _panel.Visible;

            for (int i = _panel.Controls.Count - 1; i >= 0; i--)
            {
                if (!shown || _panel.Controls[i].Visible)
                    return _panel.Controls[i];
            }

            return null;
        }

        // The room is behind the control, in the direction of the flow; a panel that wraps has it between its lines too.
        private Padding GetMargin(int behind)
        {
            int line = _panel.WrapContents ? Pixels : 0;

            switch (_panel.FlowDirection)
            {
                case FlowDirection.RightToLeft:
                    return new Padding(behind, 0, 0, line);
                case FlowDirection.TopDown:
                    return new Padding(0, 0, line, behind);
                case FlowDirection.BottomUp:
                    return new Padding(0, behind, line, 0);
                default:
                    return new Padding(0, 0, behind, line);
            }
        }
    }
}
