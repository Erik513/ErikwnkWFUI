using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace ErikwnkWFUI.Controls
{
    /// <summary>
    /// "Select all": one check box above several others. It is checked when all of them are, unchecked when none is, and shows the dash
    /// (<see cref="CheckState.Indeterminate"/>) when only some are. A click on it checks all, or unchecks all when all are checked already.
    /// The boxes do not have to share a parent: <c>new CheckGroup(all, bold, italic, underline);</c>
    /// </summary>
    /// <remarks>
    /// The group does not draw anything and is not a control. A click on the box above changes only the boxes that are enabled. Setting its
    /// <c>Checked</c> from the program does the same as a click. While the group lives it switches <c>AutoCheck</c> of that box off.
    /// </remarks>
    public class CheckGroup : IDisposable
    {
        private readonly System.Windows.Forms.CheckBox _all;
        private readonly List<System.Windows.Forms.CheckBox> _boxes = new List<System.Windows.Forms.CheckBox>();
        private readonly bool _autoCheck;
        private bool _isChanging;
        private bool _isDisposed;

        /// <summary>Makes <paramref name="all"/> the box above <paramref name="boxes"/>; what it shows follows them right away.</summary>
        public CheckGroup(System.Windows.Forms.CheckBox all, params System.Windows.Forms.CheckBox[] boxes)
        {
            _all = all ?? throw new ArgumentNullException(nameof(all));
            _autoCheck = all.AutoCheck;
            all.AutoCheck = false;
            all.Click += AllClicked;
            all.CheckStateChanged += AllChanged;

            foreach (System.Windows.Forms.CheckBox box in boxes ?? new System.Windows.Forms.CheckBox[0])
                Add(box);

            ShowState();
        }

        /// <summary>Raised once when the checked boxes change, by the user or by the program.</summary>
        public event EventHandler SelectionChanged;

        /// <summary>The boxes below, in the order they were added (without the one above).</summary>
        public IReadOnlyList<System.Windows.Forms.CheckBox> Boxes
        {
            get { return _boxes.AsReadOnly(); }
        }

        /// <summary>The boxes below that are checked.</summary>
        public IReadOnlyList<System.Windows.Forms.CheckBox> CheckedBoxes
        {
            get { return _boxes.Where(box => box.Checked).ToList(); }
        }

        /// <summary>Adds a box below. A box that is in the group already is not added again.</summary>
        public void Add(System.Windows.Forms.CheckBox box)
        {
            if (box == null)
                throw new ArgumentNullException(nameof(box));

            if (box == _all)
                throw new ArgumentException("The box above cannot be one of the boxes below.", nameof(box));

            if (_isDisposed)
                throw new ObjectDisposedException(nameof(CheckGroup));

            if (_boxes.Contains(box))
                return;

            _boxes.Add(box);
            box.CheckStateChanged += BoxChanged;
            box.Disposed += BoxDisposed;
            ShowState();
        }

        /// <summary>Takes a box out of the group (it is left as it is).</summary>
        public bool Remove(System.Windows.Forms.CheckBox box)
        {
            if (box == null || !_boxes.Remove(box))
                return false;

            Detach(box);
            ShowState();
            return true;
        }

        /// <summary>Lets go of the boxes (they are not disposed and keep their state).</summary>
        public void Dispose()
        {
            if (_isDisposed)
                return;

            _isDisposed = true;

            foreach (System.Windows.Forms.CheckBox box in _boxes)
                Detach(box);

            _boxes.Clear();
            _all.Click -= AllClicked;
            _all.CheckStateChanged -= AllChanged;
            _all.AutoCheck = _autoCheck;
        }

        private void Detach(System.Windows.Forms.CheckBox box)
        {
            box.CheckStateChanged -= BoxChanged;
            box.Disposed -= BoxDisposed;
        }

        private void BoxDisposed(object sender, EventArgs e)
        {
            Remove((System.Windows.Forms.CheckBox)sender);
        }

        private void BoxChanged(object sender, EventArgs e)
        {
            if (_isChanging)
                return;

            ShowState();
            SelectionChanged?.Invoke(this, EventArgs.Empty);
        }

        private void AllClicked(object sender, EventArgs e)
        {
            SetAll(_boxes.Any(box => box.Enabled && !box.Checked));
        }

        // The program set the box above.
        private void AllChanged(object sender, EventArgs e)
        {
            if (_isChanging)
                return;

            if (_all.CheckState == CheckState.Indeterminate)
                ShowState();
            else
                SetAll(_all.Checked);
        }

        private void SetAll(bool isChecked)
        {
            bool changed = false;
            _isChanging = true;

            try
            {
                foreach (System.Windows.Forms.CheckBox box in _boxes.ToArray())
                {
                    if (box.Enabled && box.Checked != isChecked)
                    {
                        box.Checked = isChecked;
                        changed = true;
                    }
                }
            }
            finally
            {
                _isChanging = false;
            }

            ShowState();

            if (changed)
                SelectionChanged?.Invoke(this, EventArgs.Empty);
        }

        // What the box above shows.
        private void ShowState()
        {
            if (_all.IsDisposed)
                return;

            int count = _boxes.Count(box => box.Checked);
            CheckState state = count == 0 ? CheckState.Unchecked : count == _boxes.Count ? CheckState.Checked : CheckState.Indeterminate;
            bool wasChanging = _isChanging;
            _isChanging = true;
            _all.CheckState = state;
            _isChanging = wasChanging;
        }
    }
}
