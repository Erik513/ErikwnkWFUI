using ErikwnkWFUI.Styles;
using ErikwnkWFUI.Tests.Infrastructure;
using static ErikwnkWFUI.Tests.Infrastructure.NativeCalls;

namespace ErikwnkWFUI.Tests.Controls;

/// <summary>
/// Nothing stays stale: what the windows of a control show right after a resize, the mouse, a scroll or disabling is what a full repaint shows. (Read from the
/// windows themselves - a print with DrawToBitmap paints everything once and sees none of it.)
/// </summary>
public class ResizeRepaintTests
{
    private sealed class StaleUnderTheMouse : Control
    {
        private bool _hot;

        protected override void OnMouseEnter(EventArgs e) => _hot = true;

        protected override void OnPaint(PaintEventArgs e) => e.Graphics.Clear(_hot ? Color.Red : Color.Blue);
    }

    private sealed class Stale : Control
    {
        protected override void OnPaint(PaintEventArgs e) => TextRenderer.DrawText(e.Graphics, "centered", Font, ClientRectangle, Color.Red);
    }

    private static List<(string Name, Func<Control> Make)> Controls()
    {
        return new List<(string Name, Func<Control> Make)>
        {
            ("Button", () => UIStyles.Buttons.CreateStandard("Save the file")),
            ("SymbolButton", () => UIStyles.Buttons.CreateSymbol(UIStyles.Symbols.Copy)),
            ("SymbolTextButton", () => UIStyles.Buttons.CreateSymbolTextStandard(UIStyles.Symbols.Copy, "Copy it")),
            ("ToggleSymbolButton", () => UIStyles.Buttons.CreateToggleSymbolStandard(UIStyles.Symbols.Copy)),
            ("CheckBox", () => UIStyles.CheckBoxes.CreateStandard("Check this box")),
            ("RadioButton", () => UIStyles.RadioButtons.CreateStandard("Radio")),
            ("ToggleSwitch", () => UIStyles.ToggleSwitches.CreateStandard()),
            ("ComboBox", () => { var c = UIStyles.ComboBoxes.CreateStandard(); c.Items.Add("First entry"); c.SelectedIndex = 0; return c; }),
            ("NumericUpDown", () => UIStyles.NumericUpDowns.CreateStandard()),
            ("TextBox", () => { var c = UIStyles.TextBoxes.CreateStandard(); c.Text = "Some text"; return c; }),
            ("PathTextBox", () => UIStyles.TextBoxes.CreatePath()),
            ("Label", () => UIStyles.Labels.CreateStandard("A label with text")),
            ("InfoSymbol", () => UIStyles.Labels.CreateInfoSymbolStandard(() => "T", () => "x")),
            ("TrackBar", () => UIStyles.TrackBars.CreateStandard(0.4)),
            ("SeekBar", () => UIStyles.SeekBars.CreateStandard()),
            ("VolumeControl", () => UIStyles.VolumeControls.CreateStandard()),
            ("ProgressBar", () => { var c = UIStyles.ProgressBars.CreateStandard(); c.Value = 40; return c; }),
            ("SlimProgressBar", () => { var c = UIStyles.SlimProgressBars.CreateStandard(); c.Value = 40; return c; }),
            ("ListBox", () => { var c = UIStyles.ListBoxes.CreateStandard(); for (int i = 0; i < 30; i++) c.Items.Add("Entry " + i); return c; }),
            ("TitledListBox", () => UIStyles.TitledListBoxes.CreateStandard("Title")),
            ("ListView", () => { var c = UIStyles.ListViews.CreateStandard(); c.Columns.Add("Name", 80); for (int i = 0; i < 30; i++) c.Items.Add("Entry " + i); return c; }),
            ("DataGridView", () => { var c = UIStyles.DataGridViews.CreateStandard(); c.Columns.Add("a", "Name"); for (int i = 0; i < 30; i++) c.Rows.Add("Entry " + i); return c; }),
            ("TabControl", () => { var c = UIStyles.TabControls.CreateStandard(); c.TabPages.Add("One"); c.TabPages.Add("Two"); return c; }),
            ("PropertyTable", () => { var c = UIStyles.PropertyTables.CreateStandard(); c.AddSection("Section"); c.AddRow("Name", new TextBox()); c.Dock = DockStyle.None; return c; }),
            ("Panel", () => UIStyles.Panels.CreateStandard()),
            ("CardPanel", () => UIStyles.Panels.CreateCardStandard()),
            ("GroupBox", () => UIStyles.GroupBoxes.CreateStandard("Group")),
            ("MultiPanel", () => UIStyles.MultiPanels.CreateStandard()),
            ("VersionPanel", () => UIStyles.VersionPanels.CreateStandard()),
        };
    }

    [Fact]
    public void AfterAResize_EveryControlShows_WhatAFullRepaintShows()
    {
        // (The first one does not redraw on a resize, on purpose: it shows that this way of looking finds it.)
        Run(new Stale(), Check);
    }

    [Fact]
    public void AfterTheMouse_AScroll_AndDisabling_EveryControlShows_WhatAFullRepaintShows()
    {
        Run(new StaleUnderTheMouse(), CheckStates);
    }

    private static void Run(Control positive, Func<Control, string> check)
    {
        var cases = Controls();
        cases.Insert(0, ("POSITIVE CONTROL", () => positive));
        var report = new List<string>();

        foreach (var (name, make) in cases)
        {
            try
            {
                string result = check(make());

                // (A difference is looked at a second time with a new control: a picture taken while the machine was busy can be early.
                // What is really not painted again shows again.)
                if (name != "POSITIVE CONTROL" && !result.StartsWith("ok", StringComparison.Ordinal))
                    result = check(make());

                report.Add(name + ": " + result);
            }
            catch (Exception exception)
            {
                report.Add(name + ": ERROR " + exception.Message);
            }
        }

        Assert.False(report[0].Contains(": ok"), "The check sees nothing: " + report[0]);
        List<string> wrong = report.Skip(1).Where(line => !line.Contains(": ok")).ToList();
        Assert.True(wrong.Count == 0, string.Join(Environment.NewLine, wrong));
    }

    private const int WmMouseMove = 0x0200, WmMouseLeave = 0x02A3, WmVScroll = 0x0115, WmMouseWheel = 0x020A;

    // The mouse over every window of the control (several places), away again, a scroll, disabled and enabled.
    private static string CheckStates(Control control)
    {
        using Form form = OffscreenForm.Create(new Size(600, 400), UIColors.BackgroundMedium);
        control.Location = new Point(10, 10);
        control.Size = new Size(220, Math.Max(control.Height, 24));
        form.Location = new Point(20, 20);
        form.Controls.Add(control);
        form.Show();
        Pump();

        var findings = new List<string>();

        void Look(string step)
        {
            Pump();
            Pump();
            var after = Snapshot(control);
            control.Invalidate(true);
            form.Refresh();
            Pump();
            var diff = Compare(after, Snapshot(control));

            if (diff.Count > 0)
                findings.Add(step + " " + string.Join(", ", diff));
        }

        List<Control> windows = new List<Control> { control };

        for (int i = 0; i < windows.Count; i++)
            windows.AddRange(windows[i].Controls.Cast<Control>().Where(c => c.Visible && c.IsHandleCreated));

        foreach (Control window in windows)
        {
            foreach (var (x, y) in new[] { (window.Width / 2, window.Height / 2), (8, 8), (window.Width - 8, window.Height / 2), (40, 30) })
            {
                SendMessage(window.Handle, WmMouseMove, IntPtr.Zero, (IntPtr)((y << 16) | (x & 0xFFFF)));
                Look("hover");
            }

            SendMessage(window.Handle, WmMouseLeave, IntPtr.Zero, IntPtr.Zero);
            Look("leave");
            // (Only what scrolls: sent to a plain panel in between, the messages move nothing the user could move there.)
            if (window != control && !(window is System.Windows.Forms.ListBox || window is System.Windows.Forms.ListView || window is System.Windows.Forms.DataGridView))
                continue;

            SendMessage(window.Handle, WmVScroll, (IntPtr)1, IntPtr.Zero);
            SendMessage(window.Handle, WmMouseWheel, (IntPtr)(-120 << 16), IntPtr.Zero);
            Look("scroll");
        }

        control.Enabled = false;
        Look("disabled");
        control.Enabled = true;

        // (The scroll bars of a grid fade in with visual styles: a picture in the middle of that is no stale paint.)
        if (control is System.Windows.Forms.DataGridView)
        {
            Pump();
            Thread.Sleep(800);
        }

        Look("enabled");

        return findings.Count == 0 ? "ok" : string.Join(" | ", findings.Distinct().Take(6));
    }

    private static string Check(Control control)
    {
        using Form form = OffscreenForm.Create(new Size(600, 400), UIColors.BackgroundMedium);
        control.Location = new Point(10, 10);
        control.Size = new Size(220, Math.Max(control.Height, 24));
        // (On the screen - of the hidden desktop the tests run on: a window off the screen is not painted, so nothing could be stale there.)
        form.Location = new Point(20, 20);
        form.Controls.Add(control);
        form.Show();
        Pump();

        var findings = new List<string>();

        foreach (var (step, width, height) in new[] { ("wider", 80, 0), ("narrower", -60, 0), ("higher", 0, 50), ("lower", 0, -30) })
        {
            control.Size = new Size(control.Width + width, control.Height + height);
            Pump();
            var after = Snapshot(control);
            control.Invalidate(true);
            form.Refresh();
            Pump();
            var full = Snapshot(control);
            var diff = Compare(after, full);

            if (diff.Count > 0)
                findings.Add(step + " " + string.Join(", ", diff));
        }

        return findings.Count == 0 ? "ok (" + control.Width + "x" + control.Height + ")" : string.Join(" | ", findings);
    }

    private static void Pump()
    {
        for (int i = 0; i < 4; i++)
        {
            Application.DoEvents();
            Thread.Sleep(15);
        }
    }

    private static List<(string, int[])> Snapshot(Control root)
    {
        var shots = new List<(string, int[])>();

        void Visit(Control c, string path)
        {
            if (c.IsHandleCreated && c.Visible && c.Width > 0 && c.Height > 0)
            {
                using Bitmap picture = new Bitmap(c.Width, c.Height);

                using (Graphics g = Graphics.FromImage(picture))
                {
                    IntPtr target = g.GetHdc();
                    IntPtr source = GetWindowDC(c.Handle);
                    BitBlt(target, 0, 0, picture.Width, picture.Height, source, 0, 0, SrcCopy);
                    ReleaseDC(c.Handle, source);
                    g.ReleaseHdc(target);
                }

                var pixels = new int[c.Width * c.Height];
                for (int y = 0; y < c.Height; y++)
                    for (int x = 0; x < c.Width; x++)
                        pixels[y * c.Width + x] = picture.GetPixel(x, y).ToArgb();

                shots.Add((path, pixels));
            }

            for (int i = 0; i < c.Controls.Count; i++)
                Visit(c.Controls[i], path + "/" + c.Controls[i].GetType().Name + i);
        }

        Visit(root, root.GetType().Name);

        return shots;
    }

    private static List<string> Compare(List<(string Path, int[] Pixels)> a, List<(string Path, int[] Pixels)> b)
    {
        var result = new List<string>();

        foreach (var (path, pixels) in b)
        {
            var other = a.FirstOrDefault(s => s.Path == path).Pixels;
            int different = other == null || other.Length != pixels.Length ? -1 : pixels.Where((p, i) => p != other[i]).Count();

            if (different != 0)
                result.Add(path + "=" + different);
        }

        return result;
    }
}
