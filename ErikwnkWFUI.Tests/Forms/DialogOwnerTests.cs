using System.Windows.Forms;

namespace ErikwnkWFUI.Tests.Forms;

// The dialogs take what MessageBox of Windows takes as owner: a window or any control in one.
public class DialogOwnerTests
{
    [Theory]
    [InlineData(typeof(ErikwnkWFUI.Forms.MessageBox))]
    [InlineData(typeof(ErikwnkWFUI.Forms.InputBox))]
    public void EveryOwnerParameter_TakesAControl(Type dialogs)
    {
        List<System.Reflection.ParameterInfo> owners = dialogs.GetMethods(System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Static)
            .SelectMany(method => method.GetParameters())
            .Where(parameter => parameter.Name == "owner")
            .ToList();

        Assert.NotEmpty(owners);
        Assert.All(owners, owner => Assert.True(owner.ParameterType.IsAssignableFrom(typeof(UserControl)), owner.Member.Name));
    }
}
