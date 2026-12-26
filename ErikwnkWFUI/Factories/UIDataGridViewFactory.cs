using System;
using System.Windows.Forms;
using ErikwnkWFUI.Styles;

namespace ErikwnkWFUI.Factories
{
    // Returns the System.Windows.Forms.DataGridView base type on purpose,
    // not Controls.DataGridView - callers never need to spell out the
    // derived class name (which would otherwise clash with this same
    // "using System.Windows.Forms;" in most consuming files).
    internal static class UIDataGridViewFactory
    {
        public static ErikwnkWFUI.Controls.DataGridView CreateStandard(object dataSource = null, UIColorSet colors = null, bool accentSelection = false)
        {
            Controls.DataGridView grid = new Controls.DataGridView
            {
                DataSource = dataSource
            };

            ApplyColors(grid, ColorSetSource.Of(colors));

            if (accentSelection)
                grid.FollowAccentSelection();

            return grid;
        }

        public static ErikwnkWFUI.Controls.ReadOnlyDataGridView CreateReadOnlyStandard(object dataSource = null, UIColorSet colors = null, bool accentSelection = false)
        {
            Controls.ReadOnlyDataGridView grid = new Controls.ReadOnlyDataGridView
            {
                DataSource = dataSource
            };

            ApplyColors(grid, ColorSetSource.Of(colors));

            if (accentSelection)
                grid.FollowAccentSelection();

            return grid;
        }

        // The editable grid framed (and gridlined - see
        // ReadOnlyDataGridView.BorderColor), selection-highlighted and
        // reorder-line-colored in the current accent instead of the neutral
        // gray - including its own right-click menu. Mirrors
        // UIListViewFactory.CreatePrimary.
        public static ErikwnkWFUI.Controls.DataGridView CreatePrimary(object dataSource = null)
        {
            Controls.DataGridView grid = new Controls.DataGridView
            {
                DataSource = dataSource
            };

            ApplyColors(grid, () => UIColors.PrimarySet);

            return grid;
        }

        // The read-only counterpart to CreatePrimary.
        public static ErikwnkWFUI.Controls.ReadOnlyDataGridView CreateReadOnlyPrimary(object dataSource = null)
        {
            Controls.ReadOnlyDataGridView grid = new Controls.ReadOnlyDataGridView
            {
                DataSource = dataSource
            };

            ApplyColors(grid, () => UIColors.PrimarySet);

            return grid;
        }

        // The set's hover color is the color of the look (it is the accent
        // itself for the primary set). The set is asked for again whenever the
        // theme or the accent changes.
        private static void ApplyColors(Controls.ReadOnlyDataGridView grid, Func<UIColorSet> colors)
        {
            if (colors == null)
                return;

            grid.FollowColors(colors);
        }
    }
}
