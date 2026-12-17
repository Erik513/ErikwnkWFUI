using ErikwnkWFUI.Styles;
using ErikwnkWFUI.Tests.Infrastructure;
using static ErikwnkWFUI.Tests.Infrastructure.NativeCalls;

namespace ErikwnkWFUI.Tests.Controls;

/// <summary>
/// Nothing stays stale when a control is resized: what its windows show right after a resize is what a full repaint shows. (Read from the
/// windows themselves - a print with DrawToBitmap paints everything once and sees none of it.)
/// </summary>
public class ResizeRepaintTests
{
    private sealed class Stale : Control
    {
        protected override void OnPaint(PaintEventArgs e) => TextRenderer.DrawText(e.Graphics, "centered", Font, ClientRectangle, Color.Red);
    }

    [Fact]
    public void AfterAResize_EveryControlShows_WhatAFullRepaintShows()
    {
        var cases = new List<(string Name, Func<Control> Make)>
        {
            ("POSITIVE CONTROL", () => new Stale()),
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
            ("ListBox", () => { var c = UIStyles.ListBoxes.CreateStandard(); c.Items.Add("Alpha"); c.Items.Add("Beta"); return c; }),
            ("TitledListBox", () => UIStyles.TitledListBoxes.CreateStandard("Title")),
            ("ListView", () => { var c = UIStyles.ListViews.CreateStandard(); c.Columns.Add("Name", 80); c.Items.Add("Alpha"); return c; }),
            ("DataGridView", () => { var c = UIStyles.DataGridViews.CreateStandard(); c.Columns.Add("a", "Name"); c.Rows.Add("Alpha"); return c; }),
            ("TabControl", () => { var c = UIStyles.TabControls.CreateStandard(); c.TabPages.Add("One"); c.TabPages.Add("Two"); return c; }),
            ("PropertyTable", () => { var c = UIStyles.PropertyTables.CreateStandard(); c.AddSection("Section"); c.AddRow("Name", new TextBox()); return c; }),
            ("Panel", () => UIStyles.Panels.CreateStandard()),
            ("CardPanel", () => UIStyles.Panels.CreateCardStandard()),
            ("GroupBox", () => UIStyles.GroupBoxes.CreateStandard("Group")),
            ("MultiPanel", () => UIStyles.MultiPanels.CreateStandard()),
            ("VersionPanel", () => UIStyles.VersionPanels.CreateStandard()),
        };

        var report = new List<string>();

        foreach (var (name, make) in cases)
        {
            try
            {
                report.Add(name + ": " + Check(make()));
            }
            catch (Exception exception)
            {
                report.Add(name + ": ERROR " + exception.Message);
            }
        }

        // (The first one does not redraw on a resize, on purpose: it shows that this way of looking finds it.)
        Assert.False(report[0].Contains(": ok"), "The check sees nothing: " + report[0]);
        List<string> wrong = report.Skip(1).Where(line => !line.Contains(": ok")).ToList();
        Assert.True(wrong.Count == 0, string.Join(Environment.NewLine, wrong));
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
