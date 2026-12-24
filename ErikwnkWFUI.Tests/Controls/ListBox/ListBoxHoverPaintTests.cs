using System.Drawing;
using System.Reflection;
using System.Windows.Forms;
using ErikwnkWFUI.Styles;
using WfuiListBox = ErikwnkWFUI.Controls.ListBox;

namespace ErikwnkWFUI.Tests.Controls.ListBox;

/// <summary>Only an item whose look changes is painted again when the mouse enters or leaves it.</summary>
public class ListBoxHoverPaintTests
{
    private static List<int> PaintedWhileHovering(WfuiListBox list, int hovered)
    {
        List<int> painted = new List<int>();
        list.DrawItem += (s, e) => painted.Add(e.Index);

        list.GetType().GetMethod("UpdateHoverIndex", BindingFlags.NonPublic | BindingFlags.Instance)!
            .Invoke(list, new object[] { new Point(10, list.GetItemRectangle(hovered).Top + 3) });
        Application.DoEvents();
        list.Update();

        return painted;
    }

    private static (Form, WfuiListBox) Shown()
    {
        Form form = new Form { StartPosition = FormStartPosition.Manual, Location = new Point(50, 50), ClientSize = new Size(200, 300), ShowInTaskbar = false };
        WfuiListBox list = (WfuiListBox)UIStyles.ListBoxes.CreateStandard();
        list.Dock = DockStyle.Fill;
        list.Items.AddRange(new object[] { "A", "B", "C", "D" });
        form.Controls.Add(list);
        form.Show();
        Application.DoEvents();
        list.Update();

        return (form, list);
    }

    [Fact]
    public void AnItemThatIsNotSelected_IsPaintedAgain_WhenTheMouseEntersIt()
    {
        (Form form, WfuiListBox list) = Shown();
        using (form)
            Assert.Contains(2, PaintedWhileHovering(list, 2));
    }

    [Fact]
    public void ASelectedItem_IsNotPaintedAgain_WhenTheMouseEntersIt_ItLooksTheSame()
    {
        (Form form, WfuiListBox list) = Shown();

        using (form)
        {
            list.SelectedIndex = 2;
            Application.DoEvents();
            list.Update();

            Assert.DoesNotContain(2, PaintedWhileHovering(list, 2));
        }
    }
}
