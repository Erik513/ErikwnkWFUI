using System;
using System.ComponentModel;
using System.Windows.Forms;
using ErikwnkWFUI.Localization;

namespace ErikwnkWFUI.Controls
{
    /// <summary>
    /// A text box that is locked (read-only) until the user unlocks it: a pencil in the box, at its right end, starts the editing - the box
    /// is unlocked, has the focus and has its text selected, and the pencil becomes a check mark - and the check mark or the Enter key
    /// accepts what was typed and locks the box again; the Escape key gives the old text back. The F2 key and the Enter key on a locked
    /// box start the editing too, so that it can be done with the keyboard alone (the pencil is painted by the box and is not seen by a
    /// screen reader). The box keeps its <see cref="Control.TabStop"/> as it is: locked, it can still be reached with the Tab key.
    /// Make one with
    /// <c>UIStyles.TextBoxes.CreateLockable</c>.
    /// </summary>
    public class LockableTextBox : TextField
    {
        private bool _locked = true;
        private bool _canUnlock = true;
        private string _textBeforeEdit = "";
        private bool _password;
        private bool _shown;

        // The dot that hides a letter (as in the password box) and the eye that shows it.
        private const char Dot = '\u25CF';
        private const string Eye = "\U0001F441";

        /// <summary>Makes a box that is locked, with the pencil in it; <c>UIStyles.TextBoxes.CreateLockable</c> makes the usual one.</summary>
        public LockableTextBox()
        {
            ReadOnly = true;
            ShowLockState();
            UIStrings.LanguageChanged += OnLanguageChanged;
        }

        /// <summary>Raised when the box has been locked or unlocked (by the user or by code).</summary>
        public event EventHandler LockedChanged;

        /// <summary>
        /// Raised when the user has accepted the text with the check mark or the Enter key, before the box is locked: a handler that finds the text
        /// wrong sets <see cref="CancelEventArgs.Cancel"/> and the box stays open with the text as it is (and the focus), for example
        /// <c>box.EditAccepting += (s, e) => { if (!Valid(box.Text)) { box.ErrorText = "..."; e.Cancel = true; } };</c> - the red frame and the
        /// message of <see cref="TextField.ErrorText"/> go when the user changes the text. Not raised for <see cref="CancelEdit"/>.
        /// </summary>
        public event CancelEventHandler EditAccepting;

        /// <summary>Raised when the user has accepted the text with the check mark or the Enter key; the box is locked again then.</summary>
        public event EventHandler EditAccepted;

        /// <summary>Raised when the user has given up the editing with the Escape key; the old text is back and the box is locked again.</summary>
        public event EventHandler EditCancelled;

        /// <summary>
        /// Whether the box is locked (true by default): read-only, with a pencil. Setting it from code locks or unlocks the box and
        /// raises <see cref="LockedChanged"/>, and nothing else: the text stays as it is, and the box does not take the focus (see
        /// <see cref="BeginEdit"/>, <see cref="AcceptEdit"/> and <see cref="CancelEdit"/> for what the user's buttons do).
        /// </summary>
        [DefaultValue(true)]
        public bool IsLocked
        {
            get { return _locked; }
            set
            {
                if (value == _locked)
                    return;

                if (!value)
                    _textBeforeEdit = Text;

                SetLocked(value);
            }
        }

        /// <summary>
        /// Whether the user may unlock the box (true by default). False takes the pencil away and makes <see cref="BeginEdit"/>, the F2 key and the
        /// Enter key do nothing, while the box looks as it always does (it is not dimmed like a disabled one); <see cref="IsLocked"/> set from
        /// code still unlocks it. An editing that is going on is not interrupted: the box is locked again with the check mark and has no pencil then.
        /// </summary>
        [DefaultValue(true)]
        public bool CanUnlock
        {
            get { return _canUnlock; }
            set
            {
                if (value == _canUnlock)
                    return;

                _canUnlock = value;
                ShowLockState();
            }
        }

        /// <summary>
        /// Whether what the box holds is a password (false by default): the text is hidden (dots), and an eye left of the pencil shows it, also
        /// while the box is locked (or the keys Alt+F8). Locking the box hides it again. Not for a box of several lines.
        /// </summary>
        [DefaultValue(false)]
        public bool IsPassword
        {
            get { return _password; }
            set
            {
                if (value == _password)
                    return;

                _password = value;
                _shown = false;
                ShowPasswordState();
            }
        }

        /// <summary>Whether the password is shown in plain text at the moment (false by default).</summary>
        public bool IsPasswordShown
        {
            get { return _shown; }
            set
            {
                if (!_password || value == _shown)
                    return;

                _shown = value;
                ShowPasswordState();
            }
        }

        private void ShowPasswordState()
        {
            PasswordChar = _password && !_shown ? Dot : '\0';
            ExtraGlyph = _password ? Eye : null;
            ExtraActive = _shown;
            ExtraToolTip = UIStrings.Get(_shown ? "TextBox.HidePassword" : "TextBox.ShowPassword");
            RefreshToolTip();
        }

        /// <inheritdoc/>
        protected override void OnExtraClick()
        {
            IsPasswordShown = !IsPasswordShown;
        }

        /// <summary>What the pencil does: unlocks the box, gives it the focus and selects its text.</summary>
        public void BeginEdit()
        {
            if (!_locked || !Enabled || !_canUnlock)
                return;

            _textBeforeEdit = Text;
            SetLocked(false);
            Focus();
            SelectAll();
        }

        /// <summary>
        /// What the check mark does: asks <see cref="EditAccepting"/> (a handler can refuse), then locks the box with the text that was typed, takes
        /// the focus away from it and raises <see cref="EditAccepted"/>. Returns false when the box is still open because a handler refused, true otherwise (also for a
        /// box that was locked already).
        /// </summary>
        public bool AcceptEdit()
        {
            if (_locked)
                return true;

            CancelEventArgs asking = new CancelEventArgs();
            EditAccepting?.Invoke(this, asking);

            if (asking.Cancel)
                return false;

            SetLocked(true);
            SelectionLength = 0;
            LeaveFocus();
            EditAccepted?.Invoke(this, EventArgs.Empty);

            return true;
        }

        /// <summary>What the Escape key does: gives the old text back, locks the box, takes the focus away from it and raises <see cref="EditCancelled"/>.</summary>
        public void CancelEdit()
        {
            if (_locked)
                return;

            Text = _textBeforeEdit;
            SetLocked(true);
            SelectionLength = 0;
            LeaveFocus();
            EditCancelled?.Invoke(this, EventArgs.Empty);
        }

        // The editing is over: the box that has just locked does not keep the keyboard focus (it would still look active, with the frame of the
        // focus, and the next key would go to a box that cannot be edited any more). The window has no control in focus then; a handler of
        // EditAccepted / EditCancelled can give the focus to another control. Nothing happens when the focus is somewhere else already.
        private void LeaveFocus()
        {
            if (!Focused)
                return;

            ContainerControl form = FindForm();

            if (form != null)
                form.ActiveControl = null;
        }

        private void SetLocked(bool locked)
        {
            _locked = locked;
            ReadOnly = locked;

            if (locked)
                IsPasswordShown = false;

            ShowLockState();
            LockedChanged?.Invoke(this, EventArgs.Empty);
        }

        // The pencil while it is locked, the check mark while the text is being edited.
        private void ShowLockState()
        {
            InnerGlyph = !_locked ? "✔" : _canUnlock ? "✎" : null;
            InnerActive = !_locked;
            InnerToolTip = UIStrings.Get(_locked ? "TextBox.Edit" : "TextBox.Accept");
        }

        /// <inheritdoc/>
        protected override void OnInnerClick()
        {
            base.OnInnerClick();

            if (_locked)
                BeginEdit();
            else
                AcceptEdit();
        }

        // The keys: F2 or Enter start the editing of a locked box; Enter accepts and Escape cancels while it is being edited (a box of
        // several lines keeps Enter for a new line: Ctrl+Enter accepts there).
        /// <inheritdoc/>
        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (_password && keyData == (Keys.Alt | Keys.F8) && Enabled)
            {
                IsPasswordShown = !IsPasswordShown;

                return true;
            }

            if (_locked)
            {
                if (_canUnlock && (keyData == Keys.F2 || (keyData == Keys.Enter && Enabled)))
                {
                    BeginEdit();

                    return true;
                }
            }
            else
            {
                if (keyData == Keys.Escape)
                {
                    CancelEdit();

                    return true;
                }

                if ((keyData == Keys.Enter && !Multiline) || keyData == (Keys.Enter | Keys.Control))
                {
                    AcceptEdit();

                    return true;
                }
            }

            return base.ProcessCmdKey(ref msg, keyData);
        }

        private void OnLanguageChanged(object sender, EventArgs e)
        {
            ShowLockState();
            ShowPasswordState();
        }

        /// <inheritdoc/>
        protected override void Dispose(bool disposing)
        {
            if (disposing)
                UIStrings.LanguageChanged -= OnLanguageChanged;

            base.Dispose(disposing);
        }
    }
}
