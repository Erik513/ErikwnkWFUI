using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using ErikwnkWFUI.Controls;
using ErikwnkWFUI.Forms;
using ErikwnkWFUI.Styles;
using MessageBox = ErikwnkWFUI.Forms.MessageBox;
using MessageBoxButtons = ErikwnkWFUI.Forms.MessageBoxButtons;
using MessageBoxIcon = ErikwnkWFUI.Forms.MessageBoxIcon;

namespace ErikwnkWFUI.Showcase
{
    // List box, list view and data grid.
    public partial class ShowcaseForm
    {
        // The same sample items in every list box of the two tabs.
        private static void FillListBoxDemo(ErikwnkWFUI.Controls.ListBox listBox)
        {
            listBox.Items.Add("First item");
            listBox.Items.Add("Second item");
            listBox.Items.Add("Third item (drag to reorder)");
            listBox.Items.Add("A much longer item whose text wraps onto a second line instead of getting cut off");
            listBox.Items.Add("An even longer item whose text keeps going well past what even two full lines could ever hold, so the second line itself ends up ellipsized instead of overflowing into a third");
        }

        // The list box and the one with a title above it share a tab: the titled one is the same list box.
        private void AddListBoxSection(PropertyTable table)
        {
            table.AddSection("List boxes");

            ErikwnkWFUI.Controls.ListBox standard = UIStyles.ListBoxes.CreateStandard(allowReorder: true, showEnumeration: true);
            FillListBoxDemo(standard);
            table.AddRow("CreateStandard", 200, standard);

            ErikwnkWFUI.Controls.ListBox primary = UIStyles.ListBoxes.CreatePrimary(allowReorder: true, showEnumeration: true);
            FillListBoxDemo(primary);
            table.AddRow("CreatePrimary", 200, primary);

            ErikwnkWFUI.Controls.ListBox yellow = UIStyles.ListBoxes.CreateStandard(allowReorder: true, showEnumeration: true, colors: UIStyles.Colors.Sets.Yellow);
            FillListBoxDemo(yellow);
            table.AddRow("CreateStandard(colors: Yellow)", 200, yellow);

            table.AddSection("Check boxes, popups, empty list");

            ErikwnkWFUI.Controls.ListBox checks = UIStyles.ListBoxes.CreatePrimary();
            checks.ShowCheckBoxes = true;
            checks.Items.AddRange(new object[] { "Milk", "Bread", "Coffee", "Apples (not available)" });
            checks.IsItemDisabled = item => ((string)item).EndsWith("(not available)", StringComparison.Ordinal);
            checks.SetChecked(0, true);
            checks.ItemPopup = item => new[] { new InfoPopupSection((string)item, "A popup about the item under the mouse.") };
            checks.ItemPopupColors = UIStyles.Colors.Sets.Primary;
            table.AddRow("ShowCheckBoxes, ItemPopup in the accent (hover)", 150, checks);

            ErikwnkWFUI.Controls.ListBox empty = UIStyles.ListBoxes.CreateStandard();
            empty.EmptyText = "No entries";
            table.AddRow("EmptyText", 90, empty);

            table.AddSection("List boxes with a title");

            TitledListBox titled = UIStyles.TitledListBoxes.CreateStandard("Sample list", allowReorder: true, showEnumeration: true);
            FillListBoxDemo(titled.InnerListBox);
            table.AddRow("CreateStandard", 240, titled);

            TitledListBox titledPrimary = UIStyles.TitledListBoxes.CreatePrimary("Sample list", allowReorder: true, showEnumeration: true);
            FillListBoxDemo(titledPrimary.InnerListBox);
            table.AddRow("CreatePrimary", 240, titledPrimary);

            TitledListBox titledYellow = UIStyles.TitledListBoxes.CreateStandard("Sample list", allowReorder: true, showEnumeration: true, colors: UIStyles.Colors.Sets.Yellow);
            FillListBoxDemo(titledYellow.InnerListBox);
            table.AddRow("CreateStandard(colors: Yellow)", 240, titledYellow);

            // The number of the items behind the title, and buttons at the right of the title bar.
            TitledListBox withButtons = UIStyles.TitledListBoxes.CreateStandard("Files");
            withButtons.ShowItemCount = true;
            withButtons.ShowCheckBoxes = true;
            withButtons.Items.AddRange(new object[] { "Report.docx", "Photo.png" });
            withButtons.AddHeaderButton(UIStyles.Symbols.Add, "Add", () => withButtons.Items.Add("New file " + (withButtons.Items.Count + 1)));
            withButtons.AddHeaderButton(UIStyles.Symbols.Delete, "Remove the selected one", () =>
            {
                if (withButtons.SelectedIndex >= 0)
                    withButtons.Items.RemoveAt(withButtons.SelectedIndex);
            });
            table.AddRow("ShowItemCount, AddHeaderButton, ShowCheckBoxes", 160, withButtons);
        }

        private void AddListViewSection(PropertyTable table)
        {
            const int demoWidth = 300;

            var emptyView = (ErikwnkWFUI.Controls.ListView)UIStyles.ListViews.CreateStandard();
            emptyView.Columns.Add("Name", 180);
            emptyView.EmptyText = "No entries";
            table.AddRow("EmptyText", 90, PropertyColumn.Absolute(emptyView, demoWidth));

            // The files of the program's own folder, to be dragged into the Explorer.
            var files = UIStyles.ListViews.CreateStandard();
            files.Columns.Add("File (drag it into the Explorer)", demoWidth - 25);

            foreach (string path in System.IO.Directory.GetFiles(AppDomain.CurrentDomain.BaseDirectory, "*.dll"))
                files.Items.Add(new ListViewItem(System.IO.Path.GetFileName(path)) { Tag = path });

            UIStyles.FileDrag.Enable(files, item => (string)item.Tag, item => "Copy of " + item.Text);
            table.AddRow("UIStyles.FileDrag.Enable", 120, PropertyColumn.Absolute(files, demoWidth));

            var standardListView = UIStyles.ListViews.CreateStandard();
            PopulateListViewDemo(standardListView);
            table.AddRow("CreateStandard", 260, PropertyColumn.Absolute(standardListView, demoWidth));
            PinToDemoWidth(standardListView, demoWidth);

            var stretched = (ErikwnkWFUI.Controls.ListView)UIStyles.ListViews.CreateStandard();
            PopulateListViewDemo(stretched);
            stretched.StretchLastColumn = true;
            table.AddRow("StretchLastColumn = true", 260, PropertyColumn.Absolute(stretched, demoWidth + 120));
            PinToDemoWidth(stretched, demoWidth + 120);

            var primaryListView = UIStyles.ListViews.CreatePrimary();
            PopulateListViewDemo(primaryListView);
            table.AddRow("CreatePrimary", 260, PropertyColumn.Absolute(primaryListView, demoWidth));
            PinToDemoWidth(primaryListView, demoWidth);

            // Any other color: pass a color set.
            var yellowListView = UIStyles.ListViews.CreateStandard(UIStyles.Colors.Sets.Yellow);
            PopulateListViewDemo(yellowListView);
            table.AddRow("CreateStandard(colors: Yellow)", 260, PropertyColumn.Absolute(yellowListView, demoWidth));
            PinToDemoWidth(yellowListView, demoWidth);

            // Enabled = false: the whole list is out - no input, gray text, and darker rows, header and background (as the field of a text box is).
            var disabledListView = UIStyles.ListViews.CreateStandard();
            PopulateListViewDemo(disabledListView);
            disabledListView.Enabled = false;
            table.AddRow("Enabled = false", 260, PropertyColumn.Absolute(disabledListView, demoWidth));
            PinToDemoWidth(disabledListView, demoWidth);

            // What the standard list has, in the library's look: a picture per row, a column on the right, colors of a single
            // cell and grid lines.
            var richListView = UIStyles.ListViews.CreateStandard();
            PopulateRichListViewDemo(richListView);
            table.AddRow("Pictures, TextAlign, cell color, GridLines", 170, PropertyColumn.Absolute(richListView, demoWidth));
            PinToDemoWidth(richListView, demoWidth);

            table.AddSection("Size");

            // A list as big as its columns and its rows (here 5), no scroll bars.
            var displayListView = (ErikwnkWFUI.Controls.ListView)UIStyles.ListViews.CreateStandard();
            displayListView.FixedRowCount = 5;
            displayListView.AllowColumnResizing = false;
            displayListView.Columns.Add("Item", 180);
            displayListView.Columns.Add("Status", 100);

            foreach (string[] row in new[] { new[] { "First", "Done" }, new[] { "Second", "Done" }, new[] { "Third", "Open" }, new[] { "Fourth", "Open" }, new[] { "Fifth", "Open" } })
                displayListView.Items.Add(new ListViewItem(row));

            table.AddRow("FixedRowCount = 5", 200, PropertyColumn.Absolute(displayListView, demoWidth));
            displayListView.Dock = DockStyle.None;
            displayListView.Anchor = AnchorStyles.Top | AnchorStyles.Left;

            // As big as its items, up to a maximum height (150): beyond it the list scrolls, and its scroll bar
            // gets room of its own next to the columns instead of covering them.
            var autoListView = UIStyles.ListViews.CreateStandard();
            autoListView.AutoSizeToContent = true;
            autoListView.MaximumSize = new Size(0, 150);
            autoListView.Columns.Add("Item", 180);
            autoListView.Columns.Add("Status", 100);

            for (int i = 1; i <= 12; i++)
                autoListView.Items.Add(new ListViewItem(new[] { "Item " + i, i % 2 == 0 ? "Done" : "Open" }));

            table.AddRow("AutoSizeToContent (max 150)", 190, PropertyColumn.Absolute(autoListView, demoWidth));
            autoListView.Dock = DockStyle.None;
            autoListView.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        }

        // AddRow's PropertyColumn.Absolute only bounds the WRAPPER cell to
        // demoWidth - PropertyTable.ConfigureEditorControl (run as part of
        // AddRow, no special case for ListView) still sets Dock = Fill on
        // the control itself afterward, which stretches it right back out
        // to fill that cell/wrapper rather than actually sizing it to
        // demoWidth. Overriding Dock/Width here, after AddRow has already
        // run, is what actually keeps the control narrow.
        private static void PinToDemoWidth(System.Windows.Forms.Control control, int width)
        {
            control.Dock = DockStyle.None;
            control.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            control.Width = width;

            // Widening a column past this fixed width makes a horizontal
            // scrollbar appear, which shrinks ClientSize.Height - and
            // ListView's own whole-rows-only height snapping (SnapHeight-
            // ToWholeRows) then reacts to THAT by shrinking the control's
            // actual Height too, even though nothing about the demo's own
            // requested size changed. Locking both dimensions here, not
            // just Width, keeps the whole footprint constant regardless of
            // column widths.
            //
            // Deferred one more tick than the fix above needs strictly for
            // Width, so this runs AFTER ListView's own initial whole-rows
            // snap (itself deferred via BeginInvoke from OnHandleCreated)
            // has already settled - capturing Height any earlier would
            // lock in the raw, pre-snap value and immediately fight that
            // snap the moment it actually ran. BeginInvoke needs a real
            // handle to post to - this control may not have one yet at
            // this point in the Showcase's own construction, so that case
            // waits for HandleCreated first.
            void LockCurrentSize()
            {
                var lockedSize = control.Size;
                control.Resize += (sender, e) =>
                {
                    if (control.Size != lockedSize)
                    {
                        control.Size = lockedSize;
                    }
                };
            }

            if (control.IsHandleCreated)
            {
                control.BeginInvoke(new MethodInvoker(LockCurrentSize));
            }
            else
            {
                control.HandleCreated += (sender, e) => control.BeginInvoke(new MethodInvoker(LockCurrentSize));
            }
        }

        private static void PopulateRichListViewDemo(System.Windows.Forms.ListView listView)
        {
            var images = new ImageList { ImageSize = new Size(16, 16), ColorDepth = ColorDepth.Depth32Bit };

            foreach (Color color in new[] { Color.MediumSeaGreen, Color.Orange })
            {
                var dot = new Bitmap(16, 16);

                using (Graphics g = Graphics.FromImage(dot))
                using (var brush = new SolidBrush(color))
                    g.FillEllipse(brush, 3, 3, 10, 10);

                images.Images.Add(dot);
            }

            listView.SmallImageList = images;
            listView.Disposed += (sender, e) => images.Dispose();
            listView.GridLines = true;
            listView.Height = 140;
            listView.Columns.Add("File", 180);
            listView.Columns.Add("Size", 90, HorizontalAlignment.Right);

            listView.Items.Add(new ListViewItem(new[] { "notes.txt", "4 KB" }, 0));
            listView.Items.Add(new ListViewItem(new[] { "video.mp4", "1,250 KB" }, 1));

            var large = new ListViewItem(new[] { "backup.zip", "98,000 KB" }, 1) { UseItemStyleForSubItems = false };
            large.SubItems[1].ForeColor = Color.Tomato;
            listView.Items.Add(large);
        }

        private static void PopulateListViewDemo(System.Windows.Forms.ListView listView)
        {
            listView.Columns.Add("Item", 180);
            listView.Columns.Add("Status", 100);

            // PropertyTable centers a row's editor control inside an
            // AutoSize middle row rather than stretching it (see
            // PropertyTable.AddControlToCell) - so the row height passed to
            // AddRow above only changes how much padding surrounds the
            // control, not the control's own size. The control's actual
            // rendered height comes from this Height instead.
            listView.Height = 220;

            // Enough rows to force a vertical scrollbar - only ~7 fit in
            // that height at once, so this doubles as a way to actually
            // exercise drag-select + scroll behavior here instead of only
            // in a consuming app.
            for (int i = 1; i <= 40; i++)
            {
                listView.Items.Add(new ListViewItem(new[] { "Row " + i, i % 2 == 0 ? "OK" : "Pending" }));
            }
        }

        private void AddDataGridSection(PropertyTable table)
        {
            // Demonstrates actual DataSource binding - the one thing a
            // plain ListView (and anything built on it, like
            // ListView) simply cannot do at all. A BindingList<T>, not a
            // DataTable - column-header sorting rewrites the bound list
            // itself (see ReadOnlyDataGridView.ReorderDataSource), which
            // needs an IList data source; a DataTable isn't one, so
            // sorting silently did nothing against it here.
            table.AddSection("Editable");

            AddEditableDataGridRow(table, "CreateStandard", data => UIStyles.DataGridViews.CreateStandard(data));
            AddEditableDataGridRow(table, "CreatePrimary", data => UIStyles.DataGridViews.CreatePrimary(data));

            // Any other color: pass a color set (here a ready-made one) - border, selection, drag line and menu follow it.
            AddEditableDataGridRow(table, "CreateStandard(colors: Yellow)", data => UIStyles.DataGridViews.CreateStandard(data, UIStyles.Colors.Sets.Yellow));

            table.AddSection("Read-only");

            // The lighter of the two variants above - column-header sorting
            // still works, but no adding/deleting/cutting/pasting rows, so
            // neither the delete-row column nor the "type here to add a
            // row" placeholder the editable rows above demo has anything
            // to show here.
            var readOnlyGrid = UIStyles.DataGridViews.CreateReadOnlyStandard(CreateSampleTracks());
            readOnlyGrid.Dock = DockStyle.Fill;
            NarrowLengthColumn(readOnlyGrid);

            var disabledReadOnlyGrid = UIStyles.DataGridViews.CreateReadOnlyStandard(CreateSampleTracks());
            disabledReadOnlyGrid.Dock = DockStyle.Fill;
            disabledReadOnlyGrid.Enabled = false;
            NarrowLengthColumn(disabledReadOnlyGrid);

            table.AddRow(
                "CreateReadOnlyStandard",
                180,
                PropertyColumn.Percent(readOnlyGrid, 50),
                PropertyColumn.Percent(disabledReadOnlyGrid, 50));

            var readOnlyPrimaryGrid = UIStyles.DataGridViews.CreateReadOnlyPrimary(CreateSampleTracks());
            readOnlyPrimaryGrid.Dock = DockStyle.Fill;
            NarrowLengthColumn(readOnlyPrimaryGrid);

            var disabledReadOnlyPrimaryGrid = UIStyles.DataGridViews.CreateReadOnlyPrimary(CreateSampleTracks());
            disabledReadOnlyPrimaryGrid.Dock = DockStyle.Fill;
            disabledReadOnlyPrimaryGrid.Enabled = false;
            NarrowLengthColumn(disabledReadOnlyPrimaryGrid);

            table.AddRow(
                "CreateReadOnlyPrimary",
                180,
                PropertyColumn.Percent(readOnlyPrimaryGrid, 50),
                PropertyColumn.Percent(disabledReadOnlyPrimaryGrid, 50));

            var yellowGrid = UIStyles.DataGridViews.CreateReadOnlyStandard(CreateSampleTracks(), UIStyles.Colors.Sets.Yellow);
            yellowGrid.Dock = DockStyle.Fill;
            NarrowLengthColumn(yellowGrid);

            var disabledYellowGrid = UIStyles.DataGridViews.CreateReadOnlyStandard(CreateSampleTracks(), UIStyles.Colors.Sets.Yellow);
            disabledYellowGrid.Dock = DockStyle.Fill;
            disabledYellowGrid.Enabled = false;
            NarrowLengthColumn(disabledYellowGrid);

            var accentGrid = UIStyles.DataGridViews.CreateReadOnlyStandard(CreateSampleTracks(), accentSelection: true);
            accentGrid.Dock = DockStyle.Fill;
            NarrowLengthColumn(accentGrid);
            table.AddRow("accentSelection: true (click a row)", 180, accentGrid);

            // An empty grid with its text, and one whose columns are kept: resize, move or sort them and start the program again.
            var emptyGrid = (ErikwnkWFUI.Controls.ReadOnlyDataGridView)UIStyles.DataGridViews.CreateReadOnlyStandard(new System.ComponentModel.BindingList<DemoTrackNone>());
            emptyGrid.EmptyText = "No entries";
            emptyGrid.Dock = DockStyle.Fill;

            var keptGrid = (ErikwnkWFUI.Controls.ReadOnlyDataGridView)UIStyles.DataGridViews.CreateReadOnlyStandard(CreateSampleTracks());
            keptGrid.RememberColumnsKey = "showcase-grid";
            keptGrid.Dock = DockStyle.Fill;

            table.AddRow("EmptyText; RememberColumnsKey", 180, PropertyColumn.Percent(emptyGrid, 50), PropertyColumn.Percent(keptGrid, 50));

            // A symbol in every row that does something for it, and a column as wide as its longest text.
            var symbolGrid = (ErikwnkWFUI.Controls.ReadOnlyDataGridView)UIStyles.DataGridViews.CreateReadOnlyStandard(CreateSampleTracks());
            symbolGrid.Dock = DockStyle.Fill;
            symbolGrid.AddSymbolColumn(UIStyles.Symbols.Play, "Play", row => UIStyles.Toasts.ShowStandard("Play row " + (row.Index + 1), this));
            symbolGrid.AddSymbolColumn(UIStyles.Symbols.Download, "Download (every second row)",
                row => UIStyles.Toasts.ShowStandard("Download row " + (row.Index + 1), this), row => row.Index % 2 == 0);
            symbolGrid.DataBindingComplete += (s, e) =>
            {
                if (symbolGrid.Columns["Length"] != null)
                    symbolGrid.FitColumn(symbolGrid.Columns["Length"], "00:00");
            };

            table.AddRow("AddSymbolColumn; FitColumn(Length)", 180, symbolGrid);

            table.AddRow(
                "CreateReadOnlyStandard(colors: Yellow)",
                180,
                PropertyColumn.Percent(yellowGrid, 50),
                PropertyColumn.Percent(disabledYellowGrid, 50));
        }

        private sealed class DemoTrackNone
        {
            public string Title { get; set; }
            public string Artist { get; set; }
        }

        // "Length" only ever holds a short "m:ss" string - narrowed so the
        // three grids sharing one row here (each barely a third of the
        // row's own width, unlike the two-up ReadOnly rows below) don't
        // need a horizontal scrollbar just to fit a column whose default
        // auto-generated width is far wider than its content ever needs.
        private static void NarrowLengthColumn(System.Windows.Forms.DataGridView grid)
        {
            if (grid.Columns["Length"] != null)
            {
                grid.Columns["Length"].Width = 55;
            }
        }

        // Two states for both CreateStandard and CreatePrimary - plain
        // (without the "type here to add a row" placeholder) and with the
        // delete-row/enumeration columns (which keeps the placeholder,
        // being the one state actually meant to show off adding as well as
        // deleting rows). No disabled state here - the ReadOnlyStandard/
        // ReadOnlyPrimary rows below already demo one each; a third,
        // editable-but-disabled grid would just be the same thing shown
        // twice. showDeleteColumn/showEnumerationColumn let a caller demo
        // just one of the two pinned columns instead of always both
        // together - CreateStandard's own row only shows the enumeration
        // one, CreatePrimary's shows both coexisting.
        private void AddEditableDataGridRow(
            PropertyTable table,
            string labelText,
            Func<object, System.Windows.Forms.DataGridView> createGrid,
            bool showDeleteColumn = true,
            bool showEnumerationColumn = true)
        {
            var grid = createGrid(CreateSampleTracks());
            grid.Dock = DockStyle.Fill;
            grid.AllowUserToAddRows = false;
            NarrowLengthColumn(grid);

            var gridWithDeleteColumn = (ErikwnkWFUI.Controls.DataGridView)createGrid(CreateSampleTracks());
            gridWithDeleteColumn.Dock = DockStyle.Fill;
            gridWithDeleteColumn.ShowDeleteRowColumn = showDeleteColumn;
            gridWithDeleteColumn.ShowEnumeration = showEnumerationColumn;
            NarrowLengthColumn(gridWithDeleteColumn);

            table.AddRow(
                labelText,
                180,
                PropertyColumn.Percent(grid, 50),
                PropertyColumn.Percent(gridWithDeleteColumn, 50));
        }

        // A fresh list each call - CreateStandard/CreateReadOnly bind
        // their own independent DataSource, and a BindingList<T> (unlike
        // DataTable) has no built-in Copy() to hand out separate
        // instances backed by the same starting values instead.
        private static BindingList<SampleTrack> CreateSampleTracks()
        {
            return new BindingList<SampleTrack>
            {
                new SampleTrack { Track = "Sample Song", Artist = "Sample Artist", Length = "3:42" },
                new SampleTrack { Track = "Another Track", Artist = "Someone Else", Length = "4:15" },
                new SampleTrack { Track = "Third One", Artist = "Someone Else", Length = "2:58" },
            };
        }

        private sealed class SampleTrack
        {
            public string Track { get; set; }
            public string Artist { get; set; }
            public string Length { get; set; }
        }
    }
}
