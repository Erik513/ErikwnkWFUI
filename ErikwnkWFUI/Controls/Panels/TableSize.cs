using System;
using System.Windows.Forms;

namespace ErikwnkWFUI.Controls
{
    /// <summary>
    /// The size of one column or row of a table, for <see cref="TableLayoutExtensions.SetColumns"/> and
    /// <see cref="TableLayoutExtensions.SetRows"/>: a share of the room, a fixed number of pixels, or as large as what is in it.
    /// </summary>
    public struct TableSize
    {
        private TableSize(SizeType type, float value)
        {
            Type = type;
            Value = value;
        }

        /// <summary>How the size is meant.</summary>
        public SizeType Type { get; }

        /// <summary>The percent or the pixels; 0 for <see cref="Auto"/>.</summary>
        public float Value { get; }

        /// <summary>As large as what is in it.</summary>
        public static TableSize Auto
        {
            get { return new TableSize(SizeType.AutoSize, 0); }
        }

        /// <summary>A share of what the fixed and automatic ones leave; the shares of all of them are compared with each other.</summary>
        public static TableSize Percent(float percent)
        {
            if (!(percent > 0))
                throw new ArgumentOutOfRangeException(nameof(percent));

            return new TableSize(SizeType.Percent, percent);
        }

        /// <summary>So many pixels.</summary>
        public static TableSize Pixels(float pixels)
        {
            if (!(pixels >= 0))
                throw new ArgumentOutOfRangeException(nameof(pixels));

            return new TableSize(SizeType.Absolute, pixels);
        }
    }
}
