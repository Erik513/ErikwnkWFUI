using System.Drawing;
using System.Reflection;
using System.Windows.Forms;
using ErikwnkWFUI.Styles;
using ErikwnkWFUI.Tests.Infrastructure;

namespace ErikwnkWFUI.Tests.Controls;

/// <summary>
/// The rough treatment every control has to survive, whatever it is: sizes of nothing and far too wide, disabled, hidden, another font and theme,
/// right to left (which makes the window anew), an empty and a very long text, disposed before it ever had a window. The controls are found by
/// reflection over the factories of <c>UIStyles</c>, so a new one is tested without being listed here.
/// </summary>
[Collection(AccentColorTestCollection.Name)]
public class EveryControlEdgeCaseTests : IDisposable
{
    public void Dispose()
    {
        UIColors.ApplyTheme(UIThemes.Dark);
    }

    private static IEnumerable<MethodInfo> Factories()
    {
        foreach (Type type in typeof(UIStyles).GetNestedTypes(BindingFlags.Public).OrderBy(t => t.Name))
        {
            foreach (MethodInfo method in type.GetMethods(BindingFlags.Public | BindingFlags.Static).OrderBy(m => m.Name))
            {
                if (!method.Name.StartsWith("Create", StringComparison.Ordinal) || method.IsGenericMethod || method.GetCustomAttribute<ObsoleteAttribute>() != null)
                    continue;

                if (!typeof(Control).IsAssignableFrom(method.ReturnType) || typeof(Form).IsAssignableFrom(method.ReturnType)
                    || typeof(ToolStripDropDown).IsAssignableFrom(method.ReturnType))
                    continue;

                if (method.GetParameters().Any(p => !p.IsOptional && p.ParameterType != typeof(string)))
                    continue;

                yield return method;
            }
        }
    }

    private static string NameOf(MethodInfo m) =>
        m.DeclaringType!.Name + "." + m.Name + "(" + string.Join(",", m.GetParameters().Select(p => p.ParameterType.Name)) + ")";

    public static IEnumerable<object[]> Names() => Factories().Select(m => new object[] { NameOf(m) });

    private static Control Make(string name)
    {
        MethodInfo method = Factories().Single(m => NameOf(m) == name);
        object?[] arguments = method.GetParameters().Select(p => p.ParameterType == typeof(string) && !p.IsOptional ? "1" : Type.Missing).ToArray();

        return (Control)method.Invoke(null, arguments)!;
    }

    private static void Paint(Control control)
    {
        Application.DoEvents();

        if (control.Width > 0 && control.Height > 0 && control.Width < 5000)
        {
            using Bitmap picture = TestPictures.Draw(control);
        }
    }

    [Theory]
    [MemberData(nameof(Names))]
    public void WithoutEverAWindow_ItTakesSettings_AndIsDisposedTwice(string name)
    {
        Control control = Make(name);

        control.Size = Size.Empty;
        control.Enabled = false;
        control.Text = "";
        control.Text = null;
        control.Size = new Size(300, 40);
        control.Enabled = true;
        control.Dispose();
        control.Dispose();
    }

    [Theory]
    [MemberData(nameof(Names))]
    public void InAWindow_ItSurvivesRoughTreatment(string name)
    {
        using Control control = Make(name);
        using Form host = OffscreenForm.Show(control, new Size(500, 300), Color.Black, new Point(5, 5));

        foreach (Size size in new[] { new Size(0, 0), new Size(1, 1), new Size(3, 200), new Size(2000, 3), new Size(200, 40) })
        {
            control.Size = size;
            Paint(control);
        }

        control.Text = new string('W', 5000);
        Paint(control);
        control.Text = "a\r\nb\tc & d";
        Paint(control);
        control.Text = "";
        control.Enabled = false;
        Paint(control);
        control.Enabled = true;
        control.Visible = false;
        control.Visible = true;
        control.Font = new Font("Segoe UI", 28f);
        Paint(control);
        control.Font = new Font("Segoe UI", 4f);
        Paint(control);
        control.RightToLeft = RightToLeft.Yes;
        Paint(control);
        UIColors.ApplyTheme(UIThemes.Light);
        Paint(control);
        host.Controls.Remove(control);
        UIColors.ApplyTheme(UIThemes.Dark);
        host.Controls.Add(control);
        Paint(control);
    }

    // Values at the edges of a type.
    private static IEnumerable<object?> EdgeValues(Type type)
    {
        if (type == typeof(int))
            return new object?[] { int.MinValue, -1, 0, 1, 100000, int.MaxValue };
        if (type == typeof(double))
            return new object?[] { double.MinValue, -1.0, 0.0, 1e12, double.MaxValue, double.NaN, double.PositiveInfinity };
        if (type == typeof(float))
            return new object?[] { -1f, 0f, 1e9f, float.NaN };
        if (type == typeof(decimal))
            return new object?[] { decimal.MinValue, -1m, 0m, decimal.MaxValue };
        if (type == typeof(string))
            return new object?[] { null, "", new string('x', 3000), "a\r\nb" };
        if (type == typeof(TimeSpan))
            return new object?[] { TimeSpan.MinValue, TimeSpan.Zero, TimeSpan.MaxValue };
        if (type.IsEnum)
            return new object?[] { Enum.ToObject(type, -1), Enum.ToObject(type, 999) };
        if (type == typeof(Color))
            return new object?[] { Color.Empty, Color.Transparent };
        if (!type.IsValueType && type.Assembly == typeof(UIStyles).Assembly)
            return new object?[] { null };

        return Array.Empty<object?>();
    }

    /// <summary>A value that makes no sense may be refused (an argument exception), but never break the control, then or when it is painted.</summary>
    [Theory]
    [MemberData(nameof(Names))]
    public void ItsOwnProperties_RefuseOrTakeExtremeValues(string name)
    {
        var broken = new List<string>();
        Type type;

        using (Control first = Make(name))
            type = first.GetType();

        foreach (PropertyInfo property in type.GetProperties(BindingFlags.Public | BindingFlags.Instance))
        {
            if (property.DeclaringType!.Assembly != typeof(UIStyles).Assembly || property.SetMethod?.IsPublic != true || property.GetIndexParameters().Length > 0)
                continue;

            foreach (object? value in EdgeValues(property.PropertyType))
            {
                using Control control = Make(name);
                using Form host = OffscreenForm.Show(control, new Size(500, 300), Color.Black, new Point(5, 5));
                string shown = value is string text && text.Length > 20 ? "long" : value?.ToString() ?? "null";

                try
                {
                    try
                    {
                        property.SetValue(control, value);
                    }
                    catch (TargetInvocationException refused) when (refused.InnerException is ArgumentException or NotSupportedException)
                    {
                    }

                    control.Size = new Size(200, 40);
                    control.Invalidate(true);
                    control.Update();
                    Paint(control);
                }
                catch (Exception exception)
                {
                    Exception inner = exception is TargetInvocationException ? exception.InnerException! : exception;
                    broken.Add(property.Name + " = " + shown + ": " + inner.GetType().Name + " " + inner.StackTrace?.Split('\n').FirstOrDefault(l => l.Contains("ErikwnkWFUI"))?.Trim());
                }
            }
        }

        Assert.True(broken.Count == 0, string.Join(Environment.NewLine, broken));
    }

    // Every call of a method with edge values: all parameters at their first edge value, then each one varied on its own.
    private static IEnumerable<object?[]> Calls(ParameterInfo[] parameters)
    {
        object?[][] values = parameters.Select(p => EdgeValues(p.ParameterType).ToArray()).ToArray();

        if (values.Any(v => v.Length == 0))
            yield break;

        object?[] basis = values.Select(v => v[v.Length / 2]).ToArray();
        yield return basis;

        for (int i = 0; i < parameters.Length; i++)
        {
            foreach (object? value in values[i])
            {
                object?[] call = (object?[])basis.Clone();
                call[i] = value;
                yield return call;
            }
        }
    }

    /// <summary>The same for the methods: a call that makes no sense may be refused, it must not fail somewhere inside.</summary>
    [Theory]
    [MemberData(nameof(Names))]
    public void ItsOwnMethods_RefuseOrTakeExtremeValues(string name)
    {
        var broken = new List<string>();
        Type type;

        using (Control first = Make(name))
            type = first.GetType();

        foreach (MethodInfo method in type.GetMethods(BindingFlags.Public | BindingFlags.Instance))
        {
            if (method.DeclaringType!.Assembly != typeof(UIStyles).Assembly || method.IsSpecialName || method.IsGenericMethod
                || method.GetBaseDefinition().DeclaringType!.Assembly != typeof(UIStyles).Assembly || method.Name == "Dispose" || method.Name == "Browse")   // (opens a dialog)
                continue;

            foreach (object?[] call in Calls(method.GetParameters()))
            {
                using Control control = Make(name);
                using Form host = OffscreenForm.Show(control, new Size(500, 300), Color.Black, new Point(5, 5));
                string shown = string.Join(", ", call.Select(a => a is string t && t.Length > 20 ? "long" : a?.ToString() ?? "null"));

                try
                {
                    try
                    {
                        method.Invoke(control, call);
                    }
                    catch (TargetInvocationException refused) when (refused.InnerException is ArgumentException or NotSupportedException)
                    {
                    }

                    control.Invalidate(true);
                    control.Update();
                    Paint(control);
                }
                catch (Exception exception)
                {
                    Exception inner = exception is TargetInvocationException ? exception.InnerException! : exception;
                    broken.Add(method.Name + "(" + shown + "): " + inner.GetType().Name + " " + inner.StackTrace?.Split('\n').FirstOrDefault(l => l.Contains("ErikwnkWFUI"))?.Trim());
                }
            }
        }

        Assert.True(broken.Count == 0, string.Join(Environment.NewLine, broken));
    }

    // Keys that do not reach for the clipboard.
    private static readonly Keys[] SomeKeys =
    {
        Keys.Up, Keys.Down, Keys.Left, Keys.Right, Keys.PageUp, Keys.PageDown, Keys.Home, Keys.End, Keys.Delete, Keys.Back, Keys.Enter,
        Keys.Space, Keys.Escape, Keys.F2, Keys.Add, Keys.Subtract, Keys.D5, Keys.Control | Keys.A, Keys.Shift | Keys.Down, Keys.Control | Keys.Home,
    };

    private static void Raise(Control control, string method, object argument)
    {
        control.GetType().GetMethod(method, BindingFlags.Instance | BindingFlags.NonPublic, null, new[] { argument.GetType() }, null)?
            .Invoke(control, new[] { argument });
    }

    /// <summary>Keys, clicks and the wheel on a control that holds nothing, also at places outside of it, and again while it is disabled.</summary>
    [Theory]
    [MemberData(nameof(Names))]
    public void KeysAndMouse_OnAnEmptyControl_DoNoHarm(string name)
    {
        // (Enter or a click on a link opens its address, and the button of a path box opens a dialog: not to be done by a test.)
        if (name.Contains("Link") || name.Contains("Path"))
            return;

        using Control control = Make(name);
        using Form host = OffscreenForm.Show(control, new Size(500, 300), Color.Black, new Point(5, 5));
        Point[] places = { new Point(0, 0), new Point(control.Width / 2, control.Height / 2), new Point(control.Width - 1, control.Height - 1), new Point(-50, -50), new Point(5000, 5000) };

        foreach (bool enabled in new[] { true, false })
        {
            control.Enabled = enabled;

            foreach (Keys key in SomeKeys)
            {
                Raise(control, "OnKeyDown", new KeyEventArgs(key));
                Raise(control, "OnKeyUp", new KeyEventArgs(key));
            }

            foreach (Point place in places)
            {
                Raise(control, "OnMouseEnter", EventArgs.Empty);
                Raise(control, "OnMouseMove", new MouseEventArgs(MouseButtons.None, 0, place.X, place.Y, 0));
                Raise(control, "OnMouseDown", new MouseEventArgs(MouseButtons.Left, 1, place.X, place.Y, 0));
                Raise(control, "OnMouseUp", new MouseEventArgs(MouseButtons.Left, 1, place.X, place.Y, 0));
                Raise(control, "OnMouseDoubleClick", new MouseEventArgs(MouseButtons.Left, 2, place.X, place.Y, 0));
                Raise(control, "OnMouseWheel", new MouseEventArgs(MouseButtons.None, 0, place.X, place.Y, 120));
                Raise(control, "OnMouseWheel", new MouseEventArgs(MouseButtons.None, 0, place.X, place.Y, -12000));
                Raise(control, "OnMouseLeave", EventArgs.Empty);
            }

            Paint(control);
        }
    }
}
