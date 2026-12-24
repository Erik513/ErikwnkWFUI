using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace ErikwnkWFUI.Controls
{
    /// <summary>Data for <see cref="TabControl.TabAdding"/>.</summary>
    public class TabAddingEventArgs : CancelEventArgs
    {
        /// <summary>Makes the arguments for the tab that is about to be added.</summary>
        public TabAddingEventArgs(TabPage tabPage)
        {
            TabPage = tabPage;
        }

        /// <summary>The page that is about to be added. Replace it to add a different one.</summary>
        public TabPage TabPage { get; set; }
    }

    /// <summary>Data for <see cref="TabControl.TabClosing"/>.</summary>
    public class TabClosingEventArgs : CancelEventArgs
    {
        /// <summary>Makes the arguments for the tab that is about to be closed.</summary>
        public TabClosingEventArgs(TabPage tabPage)
        {
            TabPage = tabPage;
        }

        /// <summary>The page that is about to be closed.</summary>
        public TabPage TabPage { get; }
    }

    /// <summary>Data for <see cref="ReadOnlyTabControl.TabRightClick"/>.</summary>
    public class TabRightClickEventArgs : EventArgs
    {
        /// <summary>Makes the arguments for a right click on a tab, at a place in the control.</summary>
        public TabRightClickEventArgs(TabPage tabPage, int tabIndex, Point location)
        {
            TabPage = tabPage;
            TabIndex = tabIndex;
            Location = location;
        }

        /// <summary>The page whose tab was clicked.</summary>
        public TabPage TabPage { get; }

        /// <summary>The index of that tab.</summary>
        public int TabIndex { get; }

        /// <summary>Where the click was, in the tab control's own coordinates.</summary>
        public Point Location { get; }
    }

    /// <summary>Data for <see cref="TabControl.TabRenaming"/>.</summary>
    public class TabRenamingEventArgs : CancelEventArgs
    {
        /// <summary>Makes the arguments for a tab that is about to get a new name.</summary>
        public TabRenamingEventArgs(TabPage tabPage, string oldName, string newName)
        {
            TabPage = tabPage;
            OldName = oldName;
            NewName = newName;
        }

        /// <summary>The page that is being renamed.</summary>
        public TabPage TabPage { get; }

        /// <summary>The name it has now.</summary>
        public string OldName { get; }

        /// <summary>The name that was typed. Change it to use a different one; an empty name is ignored.</summary>
        public string NewName { get; set; }
    }

    /// <summary>Data for <see cref="TabControl.TabRenamed"/>.</summary>
    public class TabRenamedEventArgs : EventArgs
    {
        /// <summary>Makes the arguments for a tab that has got a new name.</summary>
        public TabRenamedEventArgs(TabPage tabPage, string oldName)
        {
            TabPage = tabPage;
            OldName = oldName;
        }

        /// <summary>The page that was renamed; <c>Text</c> already holds the new name.</summary>
        public TabPage TabPage { get; }

        /// <summary>The name it had before.</summary>
        public string OldName { get; }
    }

    /// <summary>Data for <see cref="TabControl.TabRenameStarting"/>.</summary>
    public class TabRenameStartingEventArgs : CancelEventArgs
    {
        /// <summary>Makes the arguments for a tab whose renaming is about to start.</summary>
        public TabRenameStartingEventArgs(TabPage tabPage, int tabIndex)
        {
            TabPage = tabPage;
            TabIndex = tabIndex;
        }

        /// <summary>The page whose tab would be renamed.</summary>
        public TabPage TabPage { get; }

        /// <summary>The index of that tab.</summary>
        public int TabIndex { get; }
    }

    /// <summary>The data of <see cref="TabControl.TabMoved"/>.</summary>
    public class TabMovedEventArgs : EventArgs
    {
        /// <summary>For the page that was moved.</summary>
        public TabMovedEventArgs(System.Windows.Forms.TabPage tabPage, int oldIndex, int newIndex)
        {
            TabPage = tabPage;
            OldIndex = oldIndex;
            NewIndex = newIndex;
        }

        /// <summary>The page that was moved.</summary>
        public System.Windows.Forms.TabPage TabPage { get; }

        /// <summary>Where it was before the drag.</summary>
        public int OldIndex { get; }

        /// <summary>Where it is now.</summary>
        public int NewIndex { get; }
    }
}
