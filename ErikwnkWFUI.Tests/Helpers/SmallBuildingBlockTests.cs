using System.Drawing;
using ErikwnkWFUI.Styles;
using System.Windows.Forms;
using ErikwnkWFUI.Controls;
using ErikwnkWFUI.Forms;
using ErikwnkWFUI.Tests.Infrastructure;

namespace ErikwnkWFUI.Tests.Helpers;

/// <summary>The small building blocks from the LyricsSync findings: silent switches, symbol buttons, info symbol, shell, columns, tabs, full screen keys.</summary>
public class SmallBuildingBlockTests
{
    [Fact]
    public void AToggleSwitch_SetSilently_RaisesNoEvent()
    {
        using ToggleSwitch toggle = UIStyles.ToggleSwitches.CreateStandard(false);
        int changes = 0;
        toggle.CheckedChanged += (s, e) => changes++;

        toggle.SetCheckedSilently(true);
        Assert.True(toggle.Checked);
        Assert.Equal(0, changes);

        toggle.Checked = false;
        Assert.Equal(1, changes);
    }

    [Fact]
    public void AToggleSymbolButton_ChangesSymbolAndLook_WithEachClick()
    {
        using ToggleSymbolButton button = UIStyles.Buttons.CreateToggleSymbolPrimary(
            UIStyles.Symbols.Volume, UIStyles.Symbols.Mute, () => "on", () => "off");
        int changes = 0;
        button.CheckedChanged += (s, e) => changes++;
        Color off = button.BackColor;

        Assert.Equal(UIStyles.Symbols.Mute, button.Text);
        Assert.Equal("off", button.AccessibleName);

        button.InvokePrivate("OnClick", EventArgs.Empty);

        Assert.True(button.Checked);
        Assert.Equal(1, changes);
        Assert.Equal(UIStyles.Symbols.Volume, button.Text);
        Assert.Equal("on", button.AccessibleName);

        button.SetCheckedSilently(false);
        Assert.Equal(1, changes);
        Assert.Equal(off, button.BackColor);
    }

    [Fact]
    public void AStandardToggle_ShowsItsStateByTheSymbolOnly()
    {
        using ToggleSymbolButton button = UIStyles.Buttons.CreateToggleSymbolStandard(UIStyles.Symbols.Microphone, isChecked: true);
        Color fill = button.BackColor;
        Color pressed = button.FlatAppearance.MouseDownBackColor;
        Color on = button.ForeColor;

        button.Checked = false;

        Assert.NotEqual(on, button.ForeColor);
        Assert.Equal(fill, button.BackColor);
        Assert.Equal(pressed, button.FlatAppearance.MouseDownBackColor);
        Assert.NotEqual(UIStyles.Colors.Primary, pressed);
    }

    [Fact]
    public void ASymbolTextButton_KeepsItsCaption_AndDrawsMoreThanTheTextAlone()
    {
        using Button button = UIStyles.Buttons.CreateSymbolTextStandard(UIStyles.Symbols.Logout, "Sign out", "", new Size(140, 30));
        using Button plain = UIStyles.Buttons.CreateStandard("Sign out", "", new Size(140, 30));

        Assert.Equal("Sign out", button.Text);
        Assert.True(InkWidth(button) > InkWidth(plain) + 8, InkWidth(button) + " against " + InkWidth(plain));
    }

    private static int InkWidth(Button button)
    {
        button.CreateControl();
        using Bitmap picture = new Bitmap(button.Width, button.Height);
        button.DrawToBitmap(picture, new Rectangle(Point.Empty, button.Size));
        int first = picture.Width;
        int last = 0;

        for (int x = 3; x < picture.Width - 3; x++)
        {
            for (int y = 3; y < picture.Height - 3; y++)
            {
                if (picture.GetPixel(x, y).GetBrightness() > 0.5f)
                {
                    first = Math.Min(first, x);
                    last = Math.Max(last, x);
                }
            }
        }

        return last - first;
    }

    [Fact]
    public void AnInfoSymbol_ShowsItsSymbol_AndIsReadOutByItsTitle()
    {
        using ScrollingLabel info = UIStyles.Labels.CreateInfoSymbolStandard(() => "Title", () => "Text");
        using ScrollingLabel warning = UIStyles.Labels.CreateInfoSymbolPrimary(() => "Careful", () => "Text", UIStyles.Symbols.Warning);

        Assert.Equal(UIStyles.Symbols.Info, info.Text);
        Assert.Equal("Title", info.AccessibleName);
        Assert.Equal(UIStyles.Symbols.Warning, warning.Text);
    }

    [Fact]
    public void APathBox_OpensTheDialogWhereThePathPointsTo_AndTakesTheChoice()
    {
        using PathTextBox box = UIStyles.TextBoxes.CreatePath(Path.Combine(Path.GetTempPath(), "no-such-folder", "file.txt"));
        string? startedIn = null;
        int picked = 0;
        box.ShowDialog = (folder, file) =>
        {
            startedIn = folder;
            return "C:\\chosen.txt";
        };
        box.PathPicked += (s, e) => picked++;

        Assert.True(box.Browse());
        Assert.Equal(Path.GetTempPath().TrimEnd('\\'), startedIn!.TrimEnd('\\'));
        Assert.Equal("C:\\chosen.txt", box.Text);
        Assert.Equal(1, picked);

        box.ShowDialog = (folder, file) => null;
        Assert.False(box.Browse());
        Assert.Equal("C:\\chosen.txt", box.Text);
    }

    [Fact]
    public void TheSystemLanguage_IsGermanForAGermanWindows_AndEnglishOtherwise()
    {
        Assert.Equal(UILanguage.German, UIStyles.LanguageOf(new System.Globalization.CultureInfo("de-AT")));
        Assert.Equal(UILanguage.English, UIStyles.LanguageOf(new System.Globalization.CultureInfo("fr-FR")));
    }

    [Fact]
    public void AnUnhandledError_IsLogged_AndShownOnce_NotOnTopOfItself()
    {
        string folder = Path.Combine(Path.GetTempPath(), "ErikwnkWFUI-log-" + Guid.NewGuid().ToString("N"));
        string? before = ErikwnkCore.ErrorLog.Folder;
        Action<string> show = UIStyles.Errors.Show;
        List<string> shown = new List<string>();

        try
        {
            ErikwnkCore.ErrorLog.Folder = folder;
            UIStyles.Errors.Show = message =>
            {
                shown.Add(message);

                if (shown.Count == 1)
                    UIStyles.Errors.Handle("again", new InvalidOperationException("second"));
            };

            UIStyles.Errors.Handle("test", new InvalidOperationException("first"));

            Assert.Single(shown);
            Assert.Contains("first", shown[0]);
            Assert.Contains("second", File.ReadAllText(ErikwnkCore.ErrorLog.FilePath));
        }
        finally
        {
            UIStyles.Errors.Show = show;
            ErikwnkCore.ErrorLog.Folder = before;

            if (Directory.Exists(folder))
                Directory.Delete(folder, true);
        }
    }

    [Fact]
    public void AnInfoSymbol_IsBrighterUnderTheMouse()
    {
        using ScrollingLabel info = UIStyles.Labels.CreateInfoSymbolStandard(() => "Title", () => "Text");
        Color rest = info.ForeColor;

        info.InvokePrivate("OnMouseEnter", EventArgs.Empty);
        Color hovered = info.ForeColor;
        info.InvokePrivate("OnMouseLeave", EventArgs.Empty);

        Assert.NotEqual(rest, hovered);
        Assert.Equal(rest, info.ForeColor);
    }

    [Fact]
    public void Shell_OpensFoldersAndWebAddresses_AndNothingElse()
    {
        List<string> started = new List<string>();
        List<string> reported = new List<string>();
        Action<string, string> start = UIStyles.Shell.Start;
        Action<string, Form> report = UIStyles.Shell.Report;
        string folder = Path.Combine(Path.GetTempPath(), "ErikwnkWFUI-shell-" + Guid.NewGuid().ToString("N"));

        try
        {
            UIStyles.Shell.Start = (target, arguments) => started.Add((target + " " + arguments).TrimEnd());
            UIStyles.Shell.Report = (message, owner) => reported.Add(message);

            Assert.True(UIStyles.Shell.OpenFolder(folder));
            Assert.True(Directory.Exists(folder));
            Assert.True(UIStyles.Shell.OpenUrl("https://example.org/a b"));
            Assert.False(UIStyles.Shell.OpenUrl("C:\\Windows\\notepad.exe"));
            Assert.False(UIStyles.Shell.OpenUrl("file:///C:/x.bat"));

            Assert.Equal(2, started.Count);
            Assert.EndsWith("explorer.exe \"" + folder + "\"", started[0]);
            Assert.Equal("https://example.org/a%20b", started[1]);
            Assert.Equal(2, reported.Count);
        }
        finally
        {
            UIStyles.Shell.Start = start;
            UIStyles.Shell.Report = report;

            if (Directory.Exists(folder))
                Directory.Delete(folder);
        }
    }

    [Fact]
    public void TheLastColumn_TakesTheRestOfTheWidth()
    {
        using ErikwnkWFUI.Controls.ListView list = (ErikwnkWFUI.Controls.ListView)UIStyles.ListViews.CreateStandard();
        list.Size = new Size(400, 120);
        list.Columns.Add("A", 100);
        list.Columns.Add("B", 50);
        list.CreateControl();

        list.StretchLastColumn = true;
        Assert.Equal(list.ClientSize.Width - 100, list.Columns[1].Width);

        list.Width = 500;
        Assert.Equal(list.ClientSize.Width - 100, list.Columns[1].Width);
    }

    [Fact]
    public void EqualTabWidths_KeepTheHeightOfTheControl_InAPropertyTable()
    {
        using Form form = new Form { ClientSize = new Size(900, 400) };
        var table = UIStyles.PropertyTables.CreateStandard();
        table.Dock = DockStyle.Fill;
        var tabs = UIStyles.TabControls.CreateStandard();
        tabs.TabPages.Add("A");
        tabs.TabPages.Add("B");
        tabs.EqualTabWidths = true;
        table.AddRow("Tabs", 140, tabs);
        form.Controls.Add(table);

        form.CreateControl();
        _ = form.Handle;
        form.PerformLayout();

        Assert.Equal(100, tabs.Height);
    }

    [Fact]
    public void EqualTabWidths_ShareTheWidth_AlsoWhenATabIsRemoved()
    {
        using var tabs = UIStyles.TabControls.CreateStandard();
        tabs.Size = new Size(306, 100);
        tabs.TabPages.Add("A");
        tabs.TabPages.Add("A much longer one");
        tabs.TabPages.Add("C");

        tabs.EqualTabWidths = true;
        Assert.Equal(100, tabs.ItemSize.Width);

        tabs.TabPages.RemoveAt(2);
        Assert.Equal(150, tabs.ItemSize.Width);

        // With a window the native control resizes itself for a new tab width: that must not go on forever.
        using Form form = new Form();
        form.Controls.Add(tabs);
        form.CreateControl();
        _ = tabs.Handle;
        tabs.Width = 456;
        Assert.InRange(tabs.ItemSize.Width, 220, 230);
        form.Controls.Remove(tabs);
    }

    [Fact]
    public void FullScreenKeys_F11Switches_AndEscapeLeaves()
    {
        FormOptions options = FormOptions.CreateStandard();
        options.FullScreenKeys = true;
        using AppForm form = new AppForm(options);
        object[] f11 = { new Message(), Keys.F11 };

        form.InvokePrivate("ProcessCmdKey", f11);
        Assert.True(form.FullScreen);

        form.InvokePrivate("ProcessDialogKey", Keys.Escape);
        Assert.False(form.FullScreen);

        // A program that switches itself (after an animation) cancels the request.
        int requests = 0;
        form.FullScreenRequested += (s, e) => { requests++; e.Cancel = true; };
        form.InvokePrivate("ProcessCmdKey", f11);

        Assert.False(form.FullScreen);
        Assert.Equal(1, requests);
    }
}
