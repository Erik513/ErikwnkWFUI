using System.ComponentModel;

namespace ErikwnkWFUI.Controls
{
    /// <summary>The entry of a <see cref="ComboBox"/> the user removes by a right click (see <see cref="ComboBox.AllowRemoveItems"/>).</summary>
    public class ComboBoxItemEventArgs : CancelEventArgs
    {
        /// <summary>For the entry at <paramref name="index"/>.</summary>
        public ComboBoxItemEventArgs(object item, int index)
        {
            Item = item;
            Index = index;
        }

        /// <summary>The entry itself.</summary>
        public object Item { get; }

        /// <summary>Where it is (before it is removed).</summary>
        public int Index { get; }
    }
}
