using System.Drawing;
using System.Windows.Forms;
using ErikwnkWFUI.Styles;
using FlowLayoutPanel = System.Windows.Forms.FlowLayoutPanel;
using Panel = System.Windows.Forms.Panel;

namespace ErikwnkWFUI.Tests.Controls.Panels;

public class FlowLayoutExtensionTests
{
    private static Panel Box() => new Panel { Size = new Size(20, 10) };

    [Fact]
    public void TheRoomIsBetweenTheControls_NotAroundThem()
    {
        using FlowLayoutPanel panel = UIStyles.FlowLayoutPanels.CreateStandard();
        panel.Controls.Add(Box());
        panel.Controls.Add(Box());

        panel.SetSpacing(8);
        panel.Controls.Add(Box());
        panel.PerformLayout();

        Assert.Equal(new[] { 0, 28, 56 }, panel.Controls.Cast<Control>().Select(c => c.Left).ToArray());
        Assert.Equal(new Size(76, 10), panel.PreferredSize);
    }

    [Fact]
    public void TheNewLastControl_HasNoRoomBehindIt_AfterARemoval()
    {
        using var panel = new FlowLayoutPanel { FlowDirection = FlowDirection.TopDown, WrapContents = false };
        Panel first = Box(), second = Box();
        panel.Controls.Add(first);
        panel.Controls.Add(second);
        panel.SetSpacing(8);

        Assert.Equal(new Padding(0, 0, 0, 8), first.Margin);

        panel.Controls.Remove(second);

        Assert.Equal(new Padding(0), first.Margin);
    }

    [Theory]
    [InlineData(FlowDirection.LeftToRight, 0, 0, 5, 5)]
    [InlineData(FlowDirection.RightToLeft, 5, 0, 0, 5)]
    [InlineData(FlowDirection.BottomUp, 0, 5, 5, 0)]
    public void APanelThatWraps_HasTheRoomBetweenItsLinesToo(FlowDirection direction, int left, int top, int right, int bottom)
    {
        using var panel = new FlowLayoutPanel { FlowDirection = direction, WrapContents = true };
        Panel box = Box();
        panel.Controls.Add(box);

        panel.SetSpacing(5);

        Assert.Equal(new Padding(left, top, right, bottom), box.Margin);
    }

    [Fact]
    public void Dark_IsTheDarkSurface_AsBigAsItsContent()
    {
        using FlowLayoutPanel panel = UIStyles.FlowLayoutPanels.CreateDark();

        Assert.Equal(UIStyles.Colors.BackgroundDark, panel.BackColor);
        Assert.Equal(AutoSizeMode.GrowAndShrink, panel.AutoSizeMode);
    }

    [Fact]
    public void NonsenseIsRefused()
    {
        using var panel = new FlowLayoutPanel();

        Assert.Throws<ArgumentOutOfRangeException>(() => panel.SetSpacing(-1));
    }
}
