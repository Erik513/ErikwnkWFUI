using System.Runtime.CompilerServices;
using System.Windows.Forms;

namespace ErikwnkWFUI.Tests.Infrastructure;

/// <summary>
/// Every program turns visual styles on, and some parts of the standard controls sit elsewhere then. They are on for all tests from the
/// start: otherwise the first test that turns them on changes what the later ones see.
/// </summary>
internal static class VisualStylesSetup
{
    [ModuleInitializer]
    internal static void Enable()
    {
        Application.EnableVisualStyles();
    }
}

