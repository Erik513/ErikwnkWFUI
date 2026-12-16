using System.Drawing;
using System.Windows.Forms;
using ErikwnkCore;
using ErikwnkWFUI.Controls;
using ErikwnkWFUI.Tests.Infrastructure;

namespace ErikwnkWFUI.Tests.Controls.SeekBars;

/// <summary>The position control of a player: the time text, the limits, what raises <c>PositionChanged</c> (only the user), the steps of the keys and the coupling to a player.</summary>
[Collection(AccentColorTestCollection.Name)]
public class SeekBarTests
{
    private static void UserMovesTo(SeekBar bar, double seconds)
    {
        bar.Slider.InvokePrivate("SetValueFromUser", seconds);
    }

    [Theory]
    [InlineData(0, "0:00")]
    [InlineData(5, "0:05")]
    [InlineData(187, "3:07")]
    [InlineData(3785, "1:03:05")]
    [InlineData(-4, "0:00")]
    public void FormatTime_WritesMinutesAndSeconds_AndHoursFromOneHourOn(double seconds, string expected)
    {
        Assert.Equal(expected, UIStyles.FormatTime(TimeSpan.FromSeconds(seconds)));
    }

    [Fact]
    public void WithoutALength_TheBarIsDisabled_AndTheTimeSaysSo()
    {
        using SeekBar bar = UIStyles.SeekBars.CreateStandard();

        Assert.False(bar.Slider.Enabled);
        Assert.Equal("-:- / -:-", bar.TimeLabel.Text);

        bar.Duration = TimeSpan.FromSeconds(187);
        bar.Position = TimeSpan.FromSeconds(5);

        Assert.True(bar.Slider.Enabled);
        Assert.Equal("0:05 / 3:07", bar.TimeLabel.Text);
    }

    [Fact]
    public void APositionFromCode_IsLimited_AndRaisesNothing()
    {
        using SeekBar bar = UIStyles.SeekBars.CreatePrimary();
        int raised = 0;
        bar.PositionChanged += (s, e) => raised++;
        bar.Duration = TimeSpan.FromSeconds(100);

        bar.Position = TimeSpan.FromSeconds(500);
        Assert.Equal(TimeSpan.FromSeconds(100), bar.Position);

        bar.Position = TimeSpan.FromSeconds(-3);
        Assert.Equal(TimeSpan.Zero, bar.Position);

        bar.Duration = TimeSpan.FromSeconds(50);
        Assert.Equal(0, raised);
    }

    [Fact]
    public void AShorterLength_PullsThePositionBack()
    {
        using SeekBar bar = UIStyles.SeekBars.CreateStandard();
        bar.Duration = TimeSpan.FromSeconds(100);
        bar.Position = TimeSpan.FromSeconds(80);

        bar.Duration = TimeSpan.FromSeconds(60);

        Assert.Equal(TimeSpan.FromSeconds(60), bar.Position);
    }

    [Fact]
    public void ASeekOfTheUser_RaisesPositionChanged_AndMovesThePosition()
    {
        using SeekBar bar = UIStyles.SeekBars.CreateStandard();
        bar.Duration = TimeSpan.FromSeconds(200);
        int raised = 0;
        bar.PositionChanged += (s, e) => raised++;

        UserMovesTo(bar, 42);

        Assert.Equal(1, raised);
        Assert.Equal(TimeSpan.FromSeconds(42), bar.Position);
        Assert.Equal("0:42 / 3:20", bar.TimeLabel.Text);
    }

    [Fact]
    public void TheSteps_AreTheSeekStep_AndThreeOfThemForPages()
    {
        using SeekBar bar = UIStyles.SeekBars.CreateStandard();
        bar.Duration = TimeSpan.FromMinutes(5);

        Assert.Equal(10, bar.Slider.SmallChange);
        Assert.Equal(30, bar.Slider.LargeChange);

        bar.SeekStep = TimeSpan.FromSeconds(5);
        Assert.Equal(5, bar.Slider.SmallChange);

        bar.SeekStep = TimeSpan.Zero;
        Assert.Equal(TimeSpan.FromSeconds(5), bar.SeekStep);
    }

    [Fact]
    public void ShowTimeOff_HidesTheLabel()
    {
        using SeekBar bar = UIStyles.SeekBars.CreateStandard(showTime: false);

        Assert.False(bar.ShowTime);
        Assert.False(bar.TimeLabel.Visible);
    }

    [Fact]
    public void ACoupledPlayer_IsFollowed_AndSeekedByTheUser_WithoutALoop()
    {
        AudioPositionState player = new AudioPositionState { Duration = TimeSpan.FromSeconds(120) };
        player.Position = TimeSpan.FromSeconds(10);
        using SeekBar bar = UIStyles.SeekBars.CreateStandard(target: player);

        Assert.Equal(TimeSpan.FromSeconds(10), bar.Position);
        Assert.Equal("0:10 / 2:00", bar.TimeLabel.Text);

        player.Position = TimeSpan.FromSeconds(30);
        Assert.Equal(TimeSpan.FromSeconds(30), bar.Position);

        int raised = 0;
        bar.PositionChanged += (s, e) => raised++;
        UserMovesTo(bar, 90);

        Assert.Equal(TimeSpan.FromSeconds(90), player.Position);
        Assert.Equal(1, raised);

        bar.Dispose();
        player.Position = TimeSpan.FromSeconds(5);
    }

    [Fact]
    public void TheBar_IsLaidOut_TimeAtTheRight_BarTakesTheRest()
    {
        using SeekBar bar = UIStyles.SeekBars.CreateStandard(size: new Size(300, 24));
        bar.Duration = TimeSpan.FromSeconds(187);
        using Form host = OffscreenForm.Show(bar, new Size(320, 40), Color.Black, new Point(5, 5));
        bar.PerformLayout();

        Assert.Equal(bar.ClientSize.Width, bar.TimeLabel.Right);
        Assert.True(bar.Slider.Right <= bar.TimeLabel.Left);
        Assert.True(bar.Slider.Width > bar.TimeLabel.Width);
    }

    [Fact]
    public void TheTimeHasRoomForItsWidestText_AsItsLabelMeasuresIt()
    {
        using ErikwnkWFUI.Controls.SeekBar bar = UIStyles.SeekBars.CreateStandard();
        bar.Size = new System.Drawing.Size(600, 24);
        bar.Duration = TimeSpan.FromSeconds(200);
        bar.Position = bar.Duration;
        bar.PerformLayout();

        System.Windows.Forms.Label time = bar.Controls.OfType<System.Windows.Forms.Label>().Single();

        Assert.True(time.Width >= time.PreferredWidth, "label " + time.Width + ", needs " + time.PreferredWidth);
    }
}
