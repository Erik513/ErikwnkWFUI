using ErikwnkWFUI.Controls;
using ErikwnkWFUI.Styles;
using ErikwnkWFUI.Tests.Infrastructure;

namespace ErikwnkWFUI.Tests.Controls.VolumeControls;

public class VolumeSymbolTests
{
    [Theory]
    [InlineData(0.0, "Mute")]
    [InlineData(0.1, "VolumeLow")]
    [InlineData(0.33, "VolumeLow")]
    [InlineData(0.5, "VolumeMedium")]
    [InlineData(0.67, "Volume")]
    [InlineData(1.0, "Volume")]
    public void TheSymbolSaysHowLoudItIs(double volume, string name)
    {
        using VolumeControl control = UIStyles.VolumeControls.CreateStandard(0.9);
        control.Volume = volume;
        control.IsMuted = volume <= 0;

        string expected = (string)typeof(UIStyles.Symbols).GetField(name)!.GetRawConstantValue()!;

        Assert.Equal(expected, control.InvokePrivate<string>("GetSymbol"));
    }
}
