using System;
using System.ComponentModel;

namespace ErikwnkWFUI.Controls
{
    /// <summary>
    /// The choice of the language made by <c>UIStyles.ComboBoxes.CreateLanguageStandard</c> / <c>CreateLanguagePrimary</c>. A combo box like any other,
    /// with <see cref="LanguageChosen"/>: the event for what the user picked, which <c>UIStyles.LanguageChanged</c> cannot tell from a language
    /// the program set itself (while it loaded its settings, say).
    /// </summary>
    public class LanguageComboBox : ComboBox
    {
        /// <summary>
        /// The user picked a language in this box (and the language is set already). Not raised when the language is set by the program
        /// (<c>UIStyles.Language</c>) or by another box: those only move the selection. A program that sets <c>SelectedIndex</c> of this box itself
        /// counts as a pick.
        /// </summary>
        [Category("Behavior")]
        public event EventHandler LanguageChosen;

        internal void RaiseLanguageChosen()
        {
            LanguageChosen?.Invoke(this, EventArgs.Empty);
        }
    }
}
