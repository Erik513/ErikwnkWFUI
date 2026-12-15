using System.Drawing;
using System.Reflection;
using System.Windows.Forms;
using ErikwnkWFUI.Styles;

namespace ErikwnkWFUI.Tests.Controls.TextBoxes;

/// <summary>An empty box that grows (a layout widens it): the place of its hint grows with it, and the window above the box covers all of it.</summary>
public class TextBoxPlaceholderGrowTests
{
    private static Rectangle PlaceholderArea(Control box)
    {
        return (Rectangle)typeof(ErikwnkWFUI.Controls.TextField).GetMethod("GetPlaceholderArea", BindingFlags.NonPublic | BindingFlags.Instance)!.Invoke(box, null)!;
    }

    private static void AssertReaches(System.Windows.Forms.TextBox box, string how)
    {
        Rectangle area = PlaceholderArea(box);
        Control shield = box.Controls.Cast<Control>().Single(child => child.GetType().Name == "Shield");

        Assert.True(area.Right >= box.ClientSize.Width - 20, how + ": the area reaches the right side: " + area + " in " + box.ClientSize);
        Assert.True(shield.Region!.IsVisible(new Point(area.Right - 5, area.Top + 4)), how + ": the window above the box covers the whole area");
    }

    private static Form NewForm()
    {
        return new Form { StartPosition = FormStartPosition.Manual, Location = new Point(-4000, -4000), ClientSize = new Size(500, 200), ShowInTaskbar = false };
    }

    private static System.Windows.Forms.TextBox NewBox()
    {
        System.Windows.Forms.TextBox box = UIStyles.TextBoxes.CreateStandard("", "A rather long hint that needs the room");
        box.TabStop = false;

        return box;
    }

    [Fact]
    public void WhenTheEmptyBoxIsWidened_TheHintArea_AndTheWindowAboveTheBox_ReachTheNewWidth()
    {
        System.Windows.Forms.TextBox box = NewBox();
        using Form form = NewForm();
        box.Location = new Point(20, 20);
        box.Size = new Size(120, 24);
        form.Controls.Add(box);
        form.Show();
        Application.DoEvents();

        box.Width = 356;

        AssertReaches(box, "widened, right away");
    }

    [Fact]
    public void WhenTheWidthIsSetBeforeTheWindowExists_TheHintReachesIt()
    {
        System.Windows.Forms.TextBox box = NewBox();
        using Form form = NewForm();
        box.Location = new Point(20, 20);
        box.Size = new Size(356, 24);
        form.Controls.Add(box);
        form.Show();
        Application.DoEvents();

        AssertReaches(box, "before the handle");
    }

    [Fact]
    public void InATableLayoutPanel_TheHintReachesTheWidthOfTheColumn()
    {
        System.Windows.Forms.TextBox box = NewBox();
        using Form form = NewForm();
        TableLayoutPanel table = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 1 };
        table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        box.Dock = DockStyle.Fill;
        table.Controls.Add(box, 0, 0);
        form.Controls.Add(table);
        form.Show();
        Application.DoEvents();
        form.ClientSize = new Size(400, 200);
        Application.DoEvents();

        AssertReaches(box, "in a table");
    }

    [Fact]
    public void ABoxOnAPageThatIsShownLater_AndSizedWhileHidden_HasTheHintAtItsWidth()
    {
        System.Windows.Forms.TextBox box = NewBox();
        using Form form = NewForm();
        TableLayoutPanel table = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1, Visible = false };
        table.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 80));
        table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        box.Dock = DockStyle.Fill;
        table.Controls.Add(new Label { Text = "x" }, 0, 0);
        table.Controls.Add(box, 1, 0);
        form.Controls.Add(table);
        form.Show();
        Application.DoEvents();
        form.ClientSize = new Size(480, 200);
        _ = box.Handle;
        table.Visible = true;
        Application.DoEvents();
        form.ClientSize = new Size(440, 200);
        Application.DoEvents();

        AssertReaches(box, "shown later");
    }
}
