using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using ErikwnkWFUI.Helpers;
using ErikwnkWFUI.Styles;
using ErikwnkWFUI.Localization;
using static ErikwnkWFUI.Native.NativeMethods;

namespace ErikwnkWFUI.Controls
{
    /// <summary>
    /// A <see cref="ReadOnlyTabControl"/> whose user can also add, rename and
    /// close tabs, through a right-click menu in the library's own design.
    /// </summary>
    /// <remarks>
    /// Named like the WinForms control it builds on, the same way
    /// <see cref="DataGridView"/> sits next to <see cref="ReadOnlyDataGridView"/>.
    /// Right-click a tab: "Add tab" inserts a new page right after that tab
    /// (at the end when the click was not on a tab), "Close tab" closes it.
    /// A right-click also selects the tab (see
    /// <see cref="SelectTabOnRightClick"/>), so it is clear which one the menu
    /// acts on. Closing the selected tab selects the one before it (the next
    /// one when it was the first), and the last remaining tab can never be
    /// closed. "Rename tab" (or a double-click on the tab) turns the tab's
    /// name into a text box to type the new name straight into: Enter or
    /// leaving it applies the name, Escape drops it.
    /// Switch an action off with <see cref="AllowUserToAddTabs"/> /
    /// <see cref="AllowUserToCloseTabs"/> / <see cref="AllowUserToRenameTabs"/>. Use
    /// <see cref="ReadOnlyTabControl"/> for tabs that cannot be edited at all.
    /// </remarks>
    // In files by task: this one (the switches, the rights of the tabs, the events), TabControl.Menu.cs (the right-click menu),
    // TabControl.Rename.cs (renaming in place) and TabControl.Padlock.cs (the padlock on locked tabs).
    public partial class TabControl : ReadOnlyTabControl
    {
        // The right-click menu takes the color of the set as well.
        internal override void FollowColors(Func<UIColorSet> colors)
        {
            base.FollowColors(colors);
            _contextMenuSelectionColor.SetDefault(() => colors().Hover);
        }

        private bool _allowUserToAddTabs;
        private bool _allowUserToCloseTabs;
        private bool _selectTabOnRightClick = true;
        private bool _allowUserToRenameTabs;
        private bool _renameTabOnDoubleClick = true;
        private bool _renameTabAfterAdding;

        // The text box that sits on a tab while its name is being edited.
        private TextBox _renameBox;
        private int _renameIndex = -1;
        private OutsideClickFilter _renameClickFilter;

        private const int MinimumRenameWidth96 = 60;
        private const int DefaultMaxTabNameLength = 40;

        private int _maxTabNameLength = DefaultMaxTabNameLength;

        private const int LockSlotWidth96 = 7;
        private const int LockSlotHeight96 = 14;
        private const int LockContentShift96 = 6;
        private bool _showLockIcon = true;

        // Room for the lock in front of a locked tab's name. The width of a
        // tab comes from the native control, which only makes room for text
        // and an image - so a transparent image of the lock's size is what
        // reserves it; the lock is drawn where that image would be.
        private ImageList _lockSlots;

        // Per-tab switches, on top of the control-wide ones: a page that was
        // never touched can be renamed and closed (as far as the control
        // allows it). Weak, so a removed page is not kept alive by it.
        private sealed class TabPermissions
        {
            public bool CanRename = true;
            public bool CanClose = true;
        }

        private readonly ConditionalWeakTable<TabPage, TabPermissions> _permissions =
            new ConditionalWeakTable<TabPage, TabPermissions>();

        /// <summary>Raised before a tab is added from the context menu. Cancel it, or replace <see cref="TabAddingEventArgs.TabPage"/> to add a different page.</summary>
        public event EventHandler<TabAddingEventArgs> TabAdding;

        /// <summary>Raised before the user closes a tab (context menu or middle button). Cancel it to keep the tab.</summary>
        public event EventHandler<TabClosingEventArgs> TabClosing;

        /// <summary>Raised before a typed name is applied to a tab. Cancel it to keep the old name, or change <see cref="TabRenamingEventArgs.NewName"/>.</summary>
        public event EventHandler<TabRenamingEventArgs> TabRenaming;

        /// <summary>
        /// Raised when a rename is about to start - and also when the control
        /// only checks whether one would be allowed, to enable or disable the
        /// menu entry. Cancel it to keep that tab's name from being edited.
        /// </summary>
        public event EventHandler<TabRenameStartingEventArgs> TabRenameStarting;

        /// <summary>Raised after a tab got its new name.</summary>
        public event EventHandler<TabRenamedEventArgs> TabRenamed;

        /// <summary>Lets the user rename tabs - from the right-click menu and, see <see cref="RenameTabOnDoubleClick"/>, by double-clicking. On by default.</summary>
        [DefaultValue(true)]
        public bool AllowUserToRenameTabs
        {
            get => _allowUserToRenameTabs;
            set
            {
                _allowUserToRenameTabs = value;
                UpdateBuiltInMenu();

                if (!value)
                {
                    EndRename(commit: false);
                }
            }
        }

        /// <summary>Whether a double-click on a tab starts renaming it (needs <see cref="AllowUserToRenameTabs"/>). On by default.</summary>
        [DefaultValue(true)]
        public bool RenameTabOnDoubleClick
        {
            get => _renameTabOnDoubleClick;
            set => _renameTabOnDoubleClick = value;
        }

        /// <summary>Whether a tab added from the menu starts out in rename mode, so it can be named right away. Off by default.</summary>
        [DefaultValue(false)]
        public bool RenameTabAfterAdding
        {
            get => _renameTabAfterAdding;
            set => _renameTabAfterAdding = value;
        }

        /// <summary>
        /// Allows or forbids the user to rename one tab, on top of
        /// <see cref="AllowUserToRenameTabs"/> (which forbids it for all).
        /// A tab is renamable until this says otherwise.
        /// </summary>
        public void SetTabRenamable(TabPage tabPage, bool renamable)
        {
            if (tabPage == null)
                throw new ArgumentNullException(nameof(tabPage));

            _permissions.GetOrCreateValue(tabPage).CanRename = renamable;
            SyncLockSlots();
            Repaint();
        }

        /// <summary>Whether <see cref="SetTabRenamable"/> allows renaming this tab. Says nothing about the control-wide switch or <see cref="TabRenameStarting"/>.</summary>
        public bool IsTabRenamable(TabPage tabPage)
        {
            if (tabPage == null)
                throw new ArgumentNullException(nameof(tabPage));

            return !_permissions.TryGetValue(tabPage, out TabPermissions permissions) || permissions.CanRename;
        }

        /// <summary>
        /// Allows or forbids the user to close one tab, on top of
        /// <see cref="AllowUserToCloseTabs"/> (which forbids it for all).
        /// A tab is closable until this says otherwise - though never the
        /// last one left.
        /// </summary>
        public void SetTabClosable(TabPage tabPage, bool closable)
        {
            if (tabPage == null)
                throw new ArgumentNullException(nameof(tabPage));

            _permissions.GetOrCreateValue(tabPage).CanClose = closable;
            SyncLockSlots();
            Repaint();
        }

        /// <summary>Whether <see cref="SetTabClosable"/> allows closing this tab. Says nothing about the control-wide switch or the last-tab rule.</summary>
        public bool IsTabClosable(TabPage tabPage)
        {
            if (tabPage == null)
                throw new ArgumentNullException(nameof(tabPage));

            return !_permissions.TryGetValue(tabPage, out TabPermissions permissions) || permissions.CanClose;
        }

        /// <summary>
        /// The most characters a tab name can have when the user types it -
        /// the rename box stops accepting more, and a pasted text is cut to
        /// fit. 40 by default; must be at least 1. Names that are already
        /// longer are left as they are until they are edited.
        /// </summary>
        [DefaultValue(DefaultMaxTabNameLength)]
        public int MaxTabNameLength
        {
            get => _maxTabNameLength;
            set
            {
                if (value < 1)
                    throw new ArgumentOutOfRangeException(nameof(value), "A tab name needs room for at least one character.");

                _maxTabNameLength = value;

                if (_renameBox != null)
                {
                    _renameBox.MaxLength = value;
                }
            }
        }

        /// <summary>
        /// Whether a tab that was locked against renaming or closing (with
        /// <see cref="SetTabRenamable"/> / <see cref="SetTabClosable"/>)
        /// shows a small padlock in front of its name, and a tooltip saying
        /// what is locked. On by default. The room for the padlock is only
        /// reserved while the control's own <c>ImageList</c> is not in use;
        /// with one of yours, the padlock sits at the right end of the tab
        /// instead. Assign your own <c>ImageList</c> before locking tabs: tabs that
        /// were locked first have taken an image index of the control's own list,
        /// which would then point into yours.
        /// </summary>
        [DefaultValue(true)]
        public bool ShowLockIcon
        {
            get => _showLockIcon;
            set
            {
                _showLockIcon = value;
                SyncLockSlots();
                Repaint();
            }
        }

        /// <summary>Whether a tab's name is being edited right now.</summary>
        [Browsable(false)]
        public bool IsRenamingTab => _renameBox != null;

        /// <summary>Lets the user add tabs from the right-click menu. On by default.</summary>
        [DefaultValue(true)]
        public bool AllowUserToAddTabs
        {
            get => _allowUserToAddTabs;
            set
            {
                _allowUserToAddTabs = value;
                UpdateBuiltInMenu();
            }
        }

        /// <summary>Lets the user close tabs from the right-click menu - never the last one. On by default.</summary>
        [DefaultValue(true)]
        public bool AllowUserToCloseTabs
        {
            get => _allowUserToCloseTabs;
            set
            {
                _allowUserToCloseTabs = value;
                UpdateBuiltInMenu();
            }
        }

        /// <summary>
        /// Whether a right-click on a tab selects it, so it is visible which
        /// tab the menu acts on. On by default; switch it off for the
        /// standard control's behavior, where only a left-click selects.
        /// </summary>
        [DefaultValue(true)]
        public bool SelectTabOnRightClick
        {
            get => _selectTabOnRightClick;
            set => _selectTabOnRightClick = value;
        }

        /// <summary>Makes a tab control with the look of the theme; the factories (<c>UIStyles.TabControls</c>) make the usual ones.</summary>
        public TabControl()
        {
            UIStrings.LanguageChanged += OnUIStringsLanguageChanged;

            AllowUserToAddTabs = true;
            AllowUserToCloseTabs = true;
            AllowUserToRenameTabs = true;
        }

        /// <inheritdoc/>
        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                UIStrings.LanguageChanged -= OnUIStringsLanguageChanged;
                EndRename(commit: false);

                if (_lockSlots != null)
                {
                    if (ImageList == _lockSlots)
                    {
                        ImageList = null;
                    }

                    _lockSlots.Dispose();
                    _lockSlots = null;
                }

                if (_builtInMenu != null)
                {
                    _builtInMenu.Dispose();
                    _builtInMenu = null;
                }
            }

            base.Dispose(disposing);
        }

        /// <inheritdoc/>
        protected override void OnControlAdded(ControlEventArgs e)
        {
            base.OnControlAdded(e);

            if (e.Control is TabPage && !_isMovingPage)
            {
                SyncLockSlots();
            }
        }

        /// <inheritdoc/>
        protected override void OnControlRemoved(ControlEventArgs e)
        {
            base.OnControlRemoved(e);

            if (e.Control is TabPage removed && !_isMovingPage)
            {
                SyncLockSlots(removed);
            }
        }

        /// <inheritdoc/>
        protected override void OnMouseDoubleClick(MouseEventArgs e)
        {
            base.OnMouseDoubleClick(e);

            if (e.Button == MouseButtons.Left && _allowUserToRenameTabs && _renameTabOnDoubleClick)
            {
                int index = GetTabIndexAt(e.Location);

                if (index >= 0)
                {
                    BeginRenameTab(index);
                }
            }
        }

        // Anything that moves the tabs, or changes which one is selected,
        // ends the edit - the box would be left over a tab it no longer
        // belongs to.
        /// <inheritdoc/>
        protected override void OnSelectedIndexChanged(EventArgs e)
        {
            EndRename(commit: true);
            base.OnSelectedIndexChanged(e);
        }

        /// <inheritdoc/>
        protected override void OnResize(EventArgs e)
        {
            EndRename(commit: true);
            base.OnResize(e);
        }

        /// <inheritdoc/>
        protected override void WndProc(ref Message m)
        {
            // The strip scrolling moves every tab.
            if ((m.Msg == WM_HSCROLL || m.Msg == WM_VSCROLL) && _renameBox != null)
            {
                EndRename(commit: true);
            }

            base.WndProc(ref m);
        }

        /// <inheritdoc/>
        protected override void OnMouseDown(MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right)
            {
                _rightClickedTabIndex = GetTabIndexAt(e.Location);

                // Before the base raises TabRightClick, so a handler already
                // sees the tab selected.
                if (_selectTabOnRightClick && _rightClickedTabIndex >= 0)
                {
                    SelectedIndex = _rightClickedTabIndex;
                }
            }

            base.OnMouseDown(e);
            RememberPress(e);
        }
    }
}
