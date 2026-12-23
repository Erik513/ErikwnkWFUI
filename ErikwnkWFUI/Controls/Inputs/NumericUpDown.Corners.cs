using System;
using System.Drawing;
using System.Windows.Forms;
using ErikwnkWFUI.Helpers;

namespace ErikwnkWFUI.Controls
{
    // The rounded corners: the text field is a window of its own that lies over the frame's arc with larger corners.
    public partial class NumericUpDown
    {
        private int _shapedRadius;

        // Cuts the text field where it would cover the corners of the frame.
        private void ShapeTextField()
        {
            if (_edit == null || !IsHandleCreated)
                return;

            int radius = BorderStyle == BorderStyle.FixedSingle ? FieldCorners.Radius(this) : 0;
            _shapedRadius = radius;
            Region old = _edit.Region;

            if (radius <= 0)
            {
                if (old != null)
                {
                    _edit.Region = null;
                    old.Dispose();
                }

                return;
            }

            Point offset = FieldCorners.OffsetIn(this, _edit);
            var shape = new Region(new Rectangle(Point.Empty, _edit.Size));

            using (Region band = FieldCorners.GetBand(Size, radius))
            {
                band.Translate(-offset.X, -offset.Y);
                shape.Exclude(band);
            }

            _edit.Region = shape;
            old?.Dispose();
        }

        /// <inheritdoc/>
        protected override void OnInvalidated(InvalidateEventArgs e)
        {
            base.OnInvalidated(e);

            // (A change of the corners shows as a repaint.)
            if (IsHandleCreated && _shapedRadius != FieldCorners.Radius(this))
                ShapeTextField();
        }
    }
}
