using System.Windows.Forms;
using ErikwnkWFUI.Controls;
using ErikwnkWFUI.Styles;
using ErikwnkWFUI.Tests.Infrastructure;
using TrackBar = ErikwnkWFUI.Controls.TrackBar;

namespace ErikwnkWFUI.Tests.Controls.TrackBars;

public class TrackBarStepTests
{
    private static TrackBar Bar(double step, double value = 0, double maximum = 100)
    {
        TrackBar bar = UIStyles.TrackBars.CreatePrimary(value, maximum);
        bar.Step = step;

        return bar;
    }

    private static void Key(TrackBar bar, Keys key) => bar.InvokePrivate("OnKeyDown", new KeyEventArgs(key));

    [Theory]
    [InlineData(5, 12, 10)]
    [InlineData(5, 13, 15)]
    [InlineData(5, -4, 0)]
    [InlineData(30, 97, 100)]     // the top is a step too
    [InlineData(30, 92, 90)]
    public void WhatTheUserSets_IsAStep(double step, double set, double expected)
    {
        using TrackBar bar = Bar(step, 50);
        int changes = 0;
        bar.ValueChanged += (s, e) => changes++;

        bar.InvokePrivate("SetValueFromUser", set);

        Assert.Equal(expected, bar.Value);
        Assert.Equal(1, changes);
    }

    [Fact]
    public void AKey_MovesAtLeastOneStep()
    {
        using TrackBar bar = Bar(20);
        bar.SmallChange = 1;

        Key(bar, Keys.Right);
        Key(bar, Keys.Right);
        Key(bar, Keys.Left);

        Assert.Equal(20, bar.Value);
    }

    [Fact]
    public void PartsOfAWheelNotch_AreCollected()
    {
        using TrackBar bar = Bar(10);

        for (int i = 0; i < 3; i++)
            bar.InvokePrivate("StepByWheel", 40);

        Assert.Equal(10, bar.Value);
    }

    [Fact]
    public void TenthsHaveNoNoise_AndAValueFromCodeStays()
    {
        using TrackBar bar = Bar(0.1, 0, 1);

        bar.InvokePrivate("SetValueFromUser", 0.31);
        Assert.Equal(0.3, bar.Value);

        bar.Value = 0.55;
        Assert.Equal(0.55, bar.Value);

        bar.Step = -1;
        Assert.Equal(0.1, bar.Step);
    }
}
