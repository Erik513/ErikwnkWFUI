using System.Drawing;
using System.Windows.Forms;
using ErikwnkWFUI.Controls;
using ErikwnkWFUI.Tests.Infrastructure;
using Label = System.Windows.Forms.Label;
using Panel = System.Windows.Forms.Panel;
using WfuiListBox = ErikwnkWFUI.Controls.ListBox;
using WfuiReadOnlyDataGridView = ErikwnkWFUI.Controls.ReadOnlyDataGridView;

namespace ErikwnkWFUI.Tests.Controls.ListBox;

/// <summary>A click on a control that takes input (a seek bar, a switch, a box) does not take the selection of a list or grid away; a click on the background, a label or a panel does.</summary>
public class ListBoxOutsideClickInputTests : IDisposable
{
    private readonly List<Form> _forms = new List<Form>();

    public void Dispose()
    {
        foreach (Form form in _forms)
            form.Dispose();
    }

    private Form Host(params Control[] controls)
    {
        Form form = new Form
        {
            FormBorderStyle = FormBorderStyle.None,
            StartPosition = FormStartPosition.Manual,
            Location = new Point(-3000, 0),
            ShowInTaskbar = false,
            ClientSize = new Size(400, 600)
        };
        form.Controls.AddRange(controls);
        form.Show();
        Application.DoEvents();
        _forms.Add(form);

        return form;
    }

    private static Control[] InputControls()
    {
        return new Control[]
        {
            new ErikwnkWFUI.Controls.TrackBar { Dock = DockStyle.Bottom },
            new ToggleSwitch { Dock = DockStyle.Bottom },
            new VolumeControl { Dock = DockStyle.Bottom },
            new System.Windows.Forms.TextBox { Dock = DockStyle.Bottom },
            new System.Windows.Forms.ComboBox { Dock = DockStyle.Bottom },
            new System.Windows.Forms.NumericUpDown { Dock = DockStyle.Bottom },
            new System.Windows.Forms.CheckBox { Dock = DockStyle.Bottom }
        };
    }

    [Fact]
    public void AListBox_KeepsItsSelection_WhenAnInputControlIsClicked_AndLosesItOnALabelOrPanel()
    {
        WfuiListBox list = new WfuiListBox { Dock = DockStyle.Top, Height = 100 };
        list.Items.AddRange(new object[] { "one", "two" });
        Control[] inputs = InputControls();
        Label label = new Label { Dock = DockStyle.Bottom };
        Panel panel = new Panel { Dock = DockStyle.Bottom };
        Form form = Host(inputs.Concat(new Control[] { label, panel, list }).ToArray());
        list.SelectedIndex = 1;

        bool Deselects(Control control) => list.InvokePrivate<bool>("IsOutsideClickThatDeselects", control.Handle);

        foreach (Control input in inputs)
            Assert.False(Deselects(input), input.GetType().Name + " takes input, it must not deselect");

        Assert.True(Deselects(label));
        Assert.True(Deselects(panel));
        Assert.True(Deselects(form));
    }

    [Fact]
    public void AGrid_KeepsItsSelection_WhenAnInputControlIsClicked_TheTrackOfAPlayerStaysSelected()
    {
        WfuiReadOnlyDataGridView grid = new WfuiReadOnlyDataGridView
        {
            BindingContext = new BindingContext(),
            DataSource = GridTestHelpersAccess.Items(),
            Dock = DockStyle.Top,
            Height = 120
        };
        Control[] inputs = InputControls();
        Panel panel = new Panel { Dock = DockStyle.Bottom };
        Host(inputs.Concat(new Control[] { panel, grid }).ToArray());
        grid.Rows[0].Selected = true;
        grid.CurrentCell = grid.Rows[0].Cells[0];

        bool Deselects(Control control) => grid.InvokePrivate<bool>("IsOutsideClickThatDeselects", control.Handle);

        foreach (Control input in inputs)
            Assert.False(Deselects(input), input.GetType().Name + " takes input, it must not deselect");

        Assert.True(Deselects(panel));
    }
}

internal static class GridTestHelpersAccess
{
    public static System.ComponentModel.BindingList<ErikwnkWFUI.Tests.Controls.DataGridView.TestItem> Items()
    {
        System.ComponentModel.BindingList<ErikwnkWFUI.Tests.Controls.DataGridView.TestItem> items = new System.ComponentModel.BindingList<ErikwnkWFUI.Tests.Controls.DataGridView.TestItem>();
        items.Add(new ErikwnkWFUI.Tests.Controls.DataGridView.TestItem { Name = "A", Value = 1 });
        items.Add(new ErikwnkWFUI.Tests.Controls.DataGridView.TestItem { Name = "B", Value = 2 });

        return items;
    }
}
