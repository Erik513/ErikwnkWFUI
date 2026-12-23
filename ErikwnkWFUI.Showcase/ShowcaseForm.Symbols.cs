using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Reflection;
using System.Windows.Forms;
using ErikwnkWFUI.Controls;
using FlowLayoutPanel = System.Windows.Forms.FlowLayoutPanel;
using Panel = System.Windows.Forms.Panel;

namespace ErikwnkWFUI.Showcase
{
    // The symbols of UIStyles.Symbols, grouped, each with its name.
    public partial class ShowcaseForm
    {
        private static readonly (string Title, string[] Names)[] SymbolGroups =
        {
            ("Actions", new[] { "Add", "Remove", "Delete", "Edit", "Save", "Refresh", "Sync", "Update", "Search", "Settings", "Cancel", "Check", "Undo", "Redo", "Cut", "Copy", "Paste", "Print", "Download", "Upload", "Share", "Send", "Filter", "Sort", "ZoomIn", "ZoomOut", "Fullscreen", "ExitFullscreen" }),
            ("Files", new[] { "File", "Document", "Folder", "FolderOpen" }),
            ("Navigation", new[] { "Back", "Forward", "Up", "Down", "Home", "Menu", "ChevronLeft", "ChevronRight", "ChevronUp", "ChevronDown", "TriangleUp", "TriangleDown" }),
            ("Media", new[] { "Play", "Pause", "Stop", "Record", "SkipBack", "SkipForward", "Volume", "VolumeLow", "VolumeMedium", "Mute", "Microphone", "MicrophoneHandheld", "Music", "Shuffle", "Repeat" }),
            ("Status", new[] { "Info", "Warning", "Error", "Help" }),
            ("Window", new[] { "Minimize", "Maximize", "Restore", "Close" }),
            ("People, security", new[] { "User", "Logout", "Lock", "Unlock", "Power" }),
            ("Things", new[] { "Mail", "Calendar", "Clock", "Bell", "Link", "Pin", "Globe", "Eye", "Sun", "Moon", "Lightning", "Heart" })
        };

        private const int SymbolCellWidth = 92;
        private const int SymbolCellHeight = 66;

        private void AddSymbolsSection(PropertyTable table)
        {
            Dictionary<string, string> all = typeof(UIStyles.Symbols)
                .GetFields(BindingFlags.Public | BindingFlags.Static)
                .Where(field => field.IsLiteral)
                .ToDictionary(field => field.Name, field => (string)field.GetRawConstantValue());

            List<string> listed = new List<string>();

            // Symbols as pictures, for where a picture is wanted.
            FlowLayoutPanel pictures = UIStyles.FlowLayoutPanels.CreateTransparent();
            pictures.FlowDirection = FlowDirection.LeftToRight;

            foreach ((string symbol, int size, Color? color) in new (string, int, Color?)[]
            {
                (UIStyles.Symbols.Folder, 16, null),
                (UIStyles.Symbols.Warning, 24, Color.Orange),
                (UIStyles.Symbols.Check, 32, Color.MediumSeaGreen)
            })
            {
                PictureBox picture = new PictureBox { SizeMode = PictureBoxSizeMode.CenterImage, Size = new Size(40, 36) };
                picture.Image = UIStyles.Symbols.ToImage(symbol, size, color);
                picture.Disposed += delegate { picture.Image.Dispose(); };
                pictures.Controls.Add(picture);
            }

            table.AddRow("ToImage(symbol, 16 | 24 | 32, color)", 52, pictures);

            foreach ((string title, string[] names) in SymbolGroups)
            {
                listed.AddRange(names);
                table.AddRow(title, GetSymbolRowHeight(names.Length), CreateSymbolGrid(names, all));
            }

            // Anything added to UIStyles.Symbols later shows up here until it is
            // given a group above.
            string[] others = all.Keys.Where(name => !listed.Contains(name)).ToArray();

            if (others.Length > 0)
                table.AddRow("Others", GetSymbolRowHeight(others.Length), CreateSymbolGrid(others, all));
        }

        // The value column fits at least this many cells (92 px plus margin each) in
        // a narrow window; wider ones fit more and just leave some room below.
        private const int SymbolCellsPerRow = 6;

        private static int GetSymbolRowHeight(int count)
        {
            int rows = (count + SymbolCellsPerRow - 1) / SymbolCellsPerRow;

            return rows * SymbolCellHeight + 14;
        }

        private static Control CreateSymbolGrid(string[] names, Dictionary<string, string> all)
        {
            FlowLayoutPanel flow = UIStyles.FlowLayoutPanels.CreateTransparent();
            flow.FlowDirection = FlowDirection.LeftToRight;
            flow.WrapContents = true;

            foreach (string name in names)
            {
                Panel cell = UIStyles.Panels.CreateMedium();
                cell.Dock = DockStyle.None;
                cell.Size = new Size(SymbolCellWidth, SymbolCellHeight);
                cell.Margin = new Padding(0, 0, 4, 4);

                Label glyph = UIStyles.Labels.CreateStandard(all[name]);
                glyph.AutoEllipsis = false;
                glyph.Font = new Font(UIStyles.Symbols.GetFontName(all[name]), 20f);
                glyph.TextAlign = ContentAlignment.MiddleCenter;
                glyph.SetBounds(0, 4, SymbolCellWidth, 38);
                glyph.Disposed += delegate { glyph.Font.Dispose(); };

                Label caption = UIStyles.Labels.CreateMuted(name);
                caption.TextAlign = ContentAlignment.MiddleCenter;
                caption.SetBounds(0, 44, SymbolCellWidth, 18);

                // (A symbol that no font has is drawn by the button itself.)
                Control shown = glyph;

                if (all[name] == UIStyles.Symbols.MicrophoneHandheld)
                {
                    shown = UIStyles.Buttons.CreateSymbol(all[name], name, new Size(36, 36));
                    shown.Location = new Point((SymbolCellWidth - 36) / 2, 5);
                    glyph.Dispose();
                }

                cell.Controls.Add(shown);
                cell.Controls.Add(caption);
                flow.Controls.Add(cell);
            }

            return flow;
        }
    }
}
