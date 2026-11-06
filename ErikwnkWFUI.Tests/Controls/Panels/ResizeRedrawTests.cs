using System.Reflection;
using System.Windows.Forms;
using ErikwnkWFUI.Styles;

namespace ErikwnkWFUI.Tests.Controls.Panels;

/// <summary>A control that paints itself relative to its right or bottom edge (or in proportion to its width) paints the whole control again when it is resized.</summary>
public class ResizeRedrawTests
{
    private static bool RedrawsOnResize(Control control)
    {
        return (bool)typeof(Control).GetMethod("GetStyle", BindingFlags.NonPublic | BindingFlags.Instance)!.Invoke(control, new object[] { ControlStyles.ResizeRedraw })!;
    }

    [Fact]
    public void TheVersionStrip_ThatPaintsItsTextAtTheRightEnd_RedrawsWhenItsWidthChanges()
    {
        // (A window dragged wider left the version at every old position: only the new part at the right was painted.)
        using Control strip = UIStyles.VersionPanels.CreateElevated();

        Assert.True(RedrawsOnResize(strip));
    }

    [Fact]
    public void TheProgressBar_TheCheckBox_AndTheRadioButton_RedrawWhenTheyAreResized()
    {
        using Control bar = UIStyles.ProgressBars.CreateStandard();
        using Control check = UIStyles.CheckBoxes.CreateStandard("Check");
        using Control radio = UIStyles.RadioButtons.CreateStandard("Radio");

        Assert.True(RedrawsOnResize(bar));
        Assert.True(RedrawsOnResize(check));
        Assert.True(RedrawsOnResize(radio));
    }
}
