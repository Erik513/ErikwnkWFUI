using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using ErikwnkWFUI.Controls;
using ErikwnkWFUI.Tests.Infrastructure;
using Combo = ErikwnkWFUI.Controls.ComboBox;

namespace ErikwnkWFUI.Tests.Controls.ComboBoxes;

/// <summary>The placeholder, removing an entry and search as you type.</summary>
public class ComboBoxSearchAndRemoveTests
{
    private static Form Offscreen(Control box)
    {
        Form form = new Form { StartPosition = FormStartPosition.Manual, Location = new Point(-4000, -4000), ShowInTaskbar = false };
        form.Controls.Add(box);
        form.Show();

        return form;
    }

    private static Combo Box(ComboBoxStyle style = ComboBoxStyle.DropDownList)
    {
        Combo box = new Combo { DropDownStyle = style, Width = 200 };
        box.Items.AddRange(new object[] { "Berlin", "Uber", "Hamburg", "Bern" });

        return box;
    }

    private static void Type(Combo box, string text)
    {
        box.Text = text;
        box.InvokePrivate("OnTextUpdate", System.EventArgs.Empty);
    }

    private static Bitmap Picture(Combo box)
    {
        Bitmap picture = new Bitmap(box.Width, box.Height);
        box.DrawToBitmap(picture, new Rectangle(Point.Empty, box.Size));

        return picture;
    }

    private static int Differences(Bitmap a, Bitmap b)
    {
        int count = 0;

        for (int x = 0; x < a.Width; x++)
        for (int y = 0; y < a.Height; y++)
        {
            if (a.GetPixel(x, y) != b.GetPixel(x, y))
                count++;
        }

        return count;
    }

    [Fact]
    public void ThePlaceholder_IsDrawnWhileNothingIsChosen()
    {
        using Combo box = Box();
        using Form form = Offscreen(box);
        using Bitmap empty = Picture(box);

        box.Placeholder = "Please choose";

        using Bitmap hinted = Picture(box);
        Assert.True(Differences(empty, hinted) > 20);

        box.SelectedIndex = 0;
        using Bitmap chosen = Picture(box);
        box.Placeholder = "";
        using Bitmap chosenWithout = Picture(box);
        Assert.Equal(0, Differences(chosen, chosenWithout));
    }

    [Fact]
    public void Removing_AsksFirstAndTellsAfterwards()
    {
        using Combo box = Box();
        string removed = null;
        box.ItemRemoving += (s, e) => e.Cancel = e.Item.Equals("Uber");
        box.ItemRemoved += (s, e) => removed = (string)e.Item;

        Assert.False(box.RemoveByUser(1));
        Assert.Null(removed);
        Assert.True(box.RemoveByUser(2));
        Assert.Equal("Hamburg", removed);
        Assert.Equal(3, box.Items.Count);
    }

    [Fact]
    public void Removing_FromABindingList_RemovesFromTheList()
    {
        BindingList<string> names = new BindingList<string> { "a", "b" };
        using Combo box = new Combo { DropDownStyle = ComboBoxStyle.DropDownList };
        using Form form = Offscreen(box);
        box.DataSource = names;

        Assert.True(box.RemoveByUser(0));
        Assert.Equal(new[] { "b" }, names);
    }

    [Fact]
    public void TheSearch_FindsTheTextAnywhere()
    {
        using Combo box = Box();

        Assert.Equal(new[] { 0, 1, 3 }, box.FindMatches("ber"));
        Assert.Empty(box.FindMatches("xyz"));
    }

    [Fact]
    public void Typing_OpensTheFoundEntries_AndAPickChoosesOne()
    {
        using Combo box = Box();
        using Form form = Offscreen(box);
        box.SearchAsYouType = true;
        int committed = 0;
        box.SelectionChangeCommitted += (s, e) => committed++;

        Type(box, "ham");
        Assert.True(box.IsSearchOpen);

        box.PickFound(2);

        Assert.False(box.IsSearchOpen);
        Assert.Equal(2, box.SelectedIndex);
        Assert.Equal("Hamburg", box.Text);
        Assert.Equal(1, committed);
    }

    [Fact]
    public void AListOnlyBox_GoesBackToTheLastChoice_AfterTextThatIsNoEntry()
    {
        using Combo box = Box();
        using Form form = Offscreen(box);
        box.SelectedIndex = 3;
        box.SearchAsYouType = true;

        Type(box, "xyz");
        box.EndTyping();

        Assert.Equal(3, box.SelectedIndex);
        Assert.Equal("Bern", box.Text);
    }

    [Fact]
    public void AnEditableBox_KeepsItsFreeText()
    {
        using Combo box = Box(ComboBoxStyle.DropDown);
        using Form form = Offscreen(box);
        box.SearchAsYouType = true;

        Type(box, "Bre");
        box.EndTyping();

        Assert.Equal("Bre", box.Text);
    }

    [Fact]
    public void SwitchingTheSearchOff_GivesTheDropDownListBack()
    {
        using Combo box = Box();
        box.SelectedIndex = 1;

        box.SearchAsYouType = true;
        Assert.Equal(ComboBoxStyle.DropDown, box.DropDownStyle);
        Assert.Equal(1, box.SelectedIndex);

        box.SearchAsYouType = false;
        Assert.Equal(ComboBoxStyle.DropDownList, box.DropDownStyle);
    }
}
