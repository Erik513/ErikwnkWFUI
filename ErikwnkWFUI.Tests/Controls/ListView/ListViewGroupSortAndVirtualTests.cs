using System.Windows.Forms;
using ErikwnkWFUI.Controls;
using ErikwnkWFUI.Tests.Infrastructure;

namespace ErikwnkWFUI.Tests.Controls.ListView;

[Collection(ClipboardTestCollection.Name)]
public class ListViewGroupSortAndVirtualTests
{
    private static string Rows(ErikwnkWFUI.Controls.ListView list) =>
        string.Join(",", list.Items.Cast<ListViewItem>().Select(item => item.Text + "/" + item.Group?.Header));

    [Fact]
    public void Sorting_KeepsEveryRowInItsGroup_InAllThreeStates()
    {
        var list = (ErikwnkWFUI.Controls.ListView)UIStyles.ListViews.CreateStandard();
        list.Columns.Add("A", 100);
        var first = new ListViewGroup("g");
        var second = new ListViewGroup("h");
        list.Groups.Add(first);
        list.Groups.Add(second);
        list.Items.Add(new ListViewItem("b", first));
        list.Items.Add(new ListViewItem("a", second));
        list.Items.Add(new ListViewItem("c"));

        list.InvokePrivate("OnColumnClick", new ColumnClickEventArgs(0));
        Assert.Equal("a/h,b/g,c/", Rows(list));

        list.InvokePrivate("OnColumnClick", new ColumnClickEventArgs(0));
        Assert.Equal("c/,b/g,a/h", Rows(list));

        list.InvokePrivate("OnColumnClick", new ColumnClickEventArgs(0));
        Assert.Equal("b/g,a/h,c/", Rows(list));
    }

    private static ErikwnkWFUI.Controls.ListView Virtual(Form form)
    {
        var list = (ErikwnkWFUI.Controls.ListView)UIStyles.ListViews.CreateStandard();
        list.Columns.Add("A", 100);
        list.VirtualMode = true;
        list.RetrieveVirtualItem += (_, e) => e.Item = new ListViewItem("row " + e.ItemIndex);
        list.VirtualListSize = 20;
        form.Controls.Add(list);
        _ = form.Handle;
        _ = list.Handle;

        return list;
    }

    [Fact]
    public void VirtualMode_AClickOnTheHeader_LeavesTheSortingToTheProgram()
    {
        using var form = new Form();
        var list = Virtual(form);
        int clicked = -1;
        list.ColumnClick += (_, e) => clicked = e.Column;

        list.InvokePrivate("OnColumnClick", new ColumnClickEventArgs(0));

        Assert.Equal(0, clicked);
        Assert.False(list.IsColumnSortable(0));
    }

    [Fact]
    public void VirtualMode_SelectingEverythingAndCopying_Works()
    {
        StaThread.Run(() =>
        {
            using var form = new Form();
            var list = Virtual(form);
            list.CopyConfirmation = CopyConfirmationStyle.None;

            list.InvokePrivate("SelectAll");
            Assert.Equal(20, list.SelectedIndices.Count);

            list.InvokePrivate("CopySelection");
            Assert.StartsWith("row 0\r\nrow 1\r\n", TestClipboard.GetText());

            list.InvokePrivate("DeselectAll");
            Assert.Empty(list.SelectedIndices);

            list.AllowSelection = false;
        });
    }
}
