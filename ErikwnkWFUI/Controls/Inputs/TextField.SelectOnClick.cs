using System.ComponentModel;
using System.Windows.Forms;

namespace ErikwnkWFUI.Controls
{
    public partial class TextField
    {
        /// <summary>
        /// A click in the box selects the whole text (a drag still selects what is dragged over) - for a box that is there to be copied
        /// from, a read-only link say. Off by default.
        /// </summary>
        [Category("Behavior")]
        [DefaultValue(false)]
        public bool SelectAllOnClick { get; set; }

        /// <inheritdoc/>
        protected override void OnMouseUp(MouseEventArgs e)
        {
            base.OnMouseUp(e);

            if (SelectAllOnClick && e.Button == MouseButtons.Left && SelectionLength == 0)
                SelectAll();
        }
    }
}
