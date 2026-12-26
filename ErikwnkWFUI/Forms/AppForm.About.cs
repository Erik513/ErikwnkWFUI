using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using ErikwnkWFUI.Styles;

namespace ErikwnkWFUI.Forms
{
    public partial class AppForm
    {
        private AboutInfo _about;
        private bool _aboutWired;
        private Color _versionColor;
        private bool _overVersion;

        /// <summary>
        /// When set, the version in the strip at the bottom is a link: a click on it opens the "About" window with these texts (its version is the
        /// one of the strip unless set), as <c>VersionPanel.About</c> does. A window without a version strip has nothing to click
        /// (<see cref="FormOptions.About"/> adds the strip by itself).
        /// </summary>
        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public AboutInfo About
        {
            get { return _about; }
            set
            {
                _about = value;

                if (_versionLabel == null)
                    return;

                if (value == null)
                    ShowVersionAsLink(false);

                if (value != null || _aboutWired)
                    _versionLabel.Cursor = value != null ? Cursors.Hand : Cursors.Default;

                if (value != null && !_aboutWired)
                {
                    _aboutWired = true;
                    _versionLabel.MouseEnter += (sender, e) => ShowVersionAsLink(true);
                    _versionLabel.MouseLeave += (sender, e) => ShowVersionAsLink(false);
                    _versionLabel.MouseClick += (sender, e) =>
                    {
                        if (e.Button == MouseButtons.Left)
                            _about?.WithVersion(_versionLabel.Text).Show(this);
                    };
                }
            }
        }

        // Under the mouse the version is as clear as a text to click, as in a VersionPanel.
        private void ShowVersionAsLink(bool over)
        {
            over &= _about != null;

            if (over == _overVersion)
                return;

            _overVersion = over;

            if (over)
            {
                _versionColor = _versionLabel.ForeColor;
                _versionLabel.ForeColor = UIColors.GetMutedText(_versionStrip.BackColor, 0.0);
            }
            else
            {
                _versionLabel.ForeColor = _versionColor;
            }
        }
    }
}
