using System.Drawing;
using System.Windows.Forms;
using ErikwnkWFUI.Forms;
using ErikwnkWFUI.Tests.Infrastructure;
using LibraryList = ErikwnkWFUI.Controls.ListBox;

namespace ErikwnkWFUI.Tests.Controls.ListBox;

/// <summary>The text of an empty list, the check boxes and the popup of an item.</summary>
[Collection(AccentColorTestCollection.Name)]
public class ListBoxExtrasTests : IDisposable
{
    private readonly Form _form;

    public ListBoxExtrasTests()
    {
        _form = new Form
        {
            FormBorderStyle = FormBorderStyle.None,
            StartPosition = FormStartPosition.Manual,
            Location = new Point(-3000, 0),
            ShowInTaskbar = false,
            ClientSize = new Size(300, 300)
        };
        _form.Show();
    }

    public void Dispose()
    {
        _form.Dispose();
    }

    private LibraryList Create(params string[] items)
    {
        LibraryList list = UIStyles.ListBoxes.CreateStandard();
        list.Size = new Size(200, 200);
        _form.Controls.Add(list);
        list.Items.AddRange(items.Cast<object>().ToArray());
        list.Refresh();

        return list;
    }

    private static void Press(LibraryList list, int x, int y)
    {
        list.InvokePrivate("OnMouseDown", new MouseEventArgs(MouseButtons.Left, 1, x, y, 0));
        list.InvokePrivate("OnMouseUp", new MouseEventArgs(MouseButtons.Left, 1, x, y, 0));
    }

    private static int CountPixelsOfOtherColor(LibraryList list)
    {
        using Bitmap picture = new Bitmap(list.Width, list.Height);
        list.DrawToBitmap(picture, new Rectangle(Point.Empty, list.Size));
        Color back = picture.GetPixel(5, 5);
        int count = 0;

        for (int x = 3; x < picture.Width - 3; x++)
        {
            for (int y = 3; y < picture.Height - 3; y++)
            {
                if (picture.GetPixel(x, y) != back)
                    count++;
            }
        }

        return count;
    }

    [Fact]
    public void TheEmptyText_IsPaintedWhileThereAreNoItems()
    {
        LibraryList list = Create();
        Assert.Equal(0, CountPixelsOfOtherColor(list));

        list.EmptyText = "No entries";
        Assert.True(CountPixelsOfOtherColor(list) > 20);
    }

    [Fact]
    public void AClickOnTheBox_ChecksTheItem_AClickOnTheTextDoesNot()
    {
        LibraryList list = Create("one", "two", "three");
        list.ShowCheckBoxes = true;
        var changes = new List<string>();
        list.ItemCheckedChanged += (sender, e) => changes.Add(e.Item + " " + e.IsChecked);
        int y = list.GetItemRectangle(1).Top + 5;

        Press(list, 100, y);
        Assert.Empty(list.CheckedItems);

        Press(list, 14, y);
        Assert.True(list.IsChecked(1));

        Press(list, 14, y);
        Assert.False(list.IsChecked(1));
        Assert.Equal(new[] { "two True", "two False" }, changes);
    }

    [Fact]
    public void Space_ChecksTheSelectedItems_AndADisabledOneIsLeftAlone()
    {
        LibraryList list = Create("one", "two", "three");
        list.ShowCheckBoxes = true;
        list.SelectionMode = SelectionMode.MultiExtended;
        list.IsItemDisabled = item => (string)item == "two";
        list.SetSelected(0, true);
        list.SetSelected(1, true);
        list.SetSelected(2, true);

        list.InvokePrivate("OnKeyDown", new KeyEventArgs(Keys.Space));
        Assert.Equal(new object[] { "one", "three" }, list.CheckedItems);

        list.InvokePrivate("OnKeyDown", new KeyEventArgs(Keys.Space));
        Assert.Empty(list.CheckedItems);
    }

    [Fact]
    public void TheMark_StaysWithItsItem()
    {
        LibraryList list = Create("one", "two", "three");
        list.SetChecked(0, true);

        list.MoveItem(0, 2);
        Assert.True(list.IsChecked(list.Items.IndexOf("one")));
        Assert.False(list.IsChecked(0));

        list.SetAllChecked(true);
        Assert.Equal(3, list.CheckedItems.Count);

        list.SetAllChecked(false);
        Assert.Empty(list.CheckedItems);
    }

    [Fact]
    public void ThePopup_IsAskedForTheItemUnderTheMouse()
    {
        LibraryList list = Create("one", "two");
        var asked = new List<object>();
        list.ItemPopup = item =>
        {
            asked.Add(item);
            return new[] { new InfoPopupSection((string)item, "About it") };
        };

        int y = list.GetItemRectangle(1).Top + 5;
        list.InvokePrivate("OnMouseMove", new MouseEventArgs(MouseButtons.None, 0, 50, y, 0));
        list.InvokePrivate("OnMouseMove", new MouseEventArgs(MouseButtons.None, 0, 60, y, 0));
        list.InvokePrivate("OnMouseLeave", EventArgs.Empty);

        Assert.Equal(new object[] { "two" }, asked);
    }
}
