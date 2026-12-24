using System.Drawing;
using System.Drawing.Drawing2D;
using ErikwnkWFUI.Helpers;

namespace ErikwnkWFUI.Controls
{
    // The shape of the track and the knob, by the corners of the program or of this switch (UIStyles.Corners, SetCorners): square,
    // slightly rounded, or - Round - the pill with the round knob.
    public partial class ToggleSwitch
    {
        private const int SlightTrackRadius = 4;

        private int GetTrackRadius(Rectangle track)
        {
            switch (this.GetCorners())
            {
                case UICorners.Square:
                    return 0;
                case UICorners.Slight:
                    return Px(SlightTrackRadius);
                default:
                    return track.Height / 2;
            }
        }

        private GraphicsPath CreateKnobPath(Rectangle knob)
        {
            UICorners corners = this.GetCorners();

            if (corners == UICorners.Round)
            {
                var circle = new GraphicsPath();
                circle.AddEllipse(knob);

                return circle;
            }

            // (Inside the track by its margin, so that both corners run alongside each other.)
            return RoundedRectangle.CreatePath(knob, corners == UICorners.Square ? 0 : Px(SlightTrackRadius - KnobMargin));
        }
    }
}
