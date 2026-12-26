using System;
using System.Collections.Generic;
using System.Reflection;
using System.Windows.Forms;
using ErikwnkWFUI.Helpers;
using ErikwnkWFUI.Localization;

namespace ErikwnkWFUI.Forms
{
    /// <summary>
    /// What the "About" window says. Name, version and copyright are those of the program unless set; license and link are the program's to
    /// give. Show it with <see cref="Show"/>, or give it to a <c>VersionPanel</c> or an <c>AppForm</c> (<c>About</c>): then a click on the version opens it.
    /// </summary>
    public class AboutInfo
    {
        /// <summary>The name of the program (default: its product name).</summary>
        public string Name { get; set; }

        /// <summary>The version (default: the one of the program).</summary>
        public string Version { get; set; }

        /// <summary>The copyright line (default: the one of the program's assembly).</summary>
        public string Copyright { get; set; }

        /// <summary>The license ("MIT License"); left out when empty.</summary>
        public string License { get; set; }

        /// <summary>The address of the program's page; adds a button that opens it.</summary>
        public string Link { get; set; }

        // A copy with the version of the strip it was opened from, unless a version was given.
        internal AboutInfo WithVersion(string version)
        {
            return new AboutInfo { Name = Name, Version = Version ?? version, Copyright = Copyright, License = License, Link = Link };
        }

        /// <summary>The window, on <paramref name="owner"/>.</summary>
        public void Show(IWin32Window owner = null)
        {
            bool hasLink = !string.IsNullOrEmpty(Link);
            string[] texts = hasLink ? new[] { UIStrings.Get("About.Website"), UIStrings.Get("ProgressForm.Close"), null } : new[] { UIStrings.Get("ProgressForm.Close"), null, null };

            using (MessageBoxForm form = UIStyles.Forms.CreateMessageStandard(BuildText(), string.Format(UIStrings.Get("About.Title"), GetName()),
                hasLink ? MessageBoxButtons.OKCancel : MessageBoxButtons.OK, MessageBoxIcon.None, size: FormSize.Small, buttonTexts: texts))
            {
                DialogResult result = owner != null ? form.ShowDialog(owner) : form.ShowDialog();

                if (hasLink && result == DialogResult.OK)
                    UIStyles.Shell.OpenUrl(Link, owner as Form);
            }
        }

        internal string BuildText()
        {
            List<string> lines = new List<string> { GetName() };
            string version = Version ?? EntryAssemblyVersion.GetText();

            if (!string.IsNullOrEmpty(version))
                lines.Add("Version " + version.TrimStart('v', 'V'));

            string copyright = Copyright ?? Attribute<AssemblyCopyrightAttribute>()?.Copyright;

            if (!string.IsNullOrEmpty(copyright) || !string.IsNullOrEmpty(License))
                lines.Add("");

            if (!string.IsNullOrEmpty(copyright))
                lines.Add(copyright);

            if (!string.IsNullOrEmpty(License))
                lines.Add(License);

            if (!string.IsNullOrEmpty(Link))
            {
                lines.Add("");
                lines.Add(Link);
            }

            return string.Join("\n", lines);
        }

        private string GetName()
        {
            return Name ?? Attribute<AssemblyProductAttribute>()?.Product ?? EntryAssemblyName.Get();
        }

        private static T Attribute<T>() where T : Attribute
        {
            return Assembly.GetEntryAssembly()?.GetCustomAttribute<T>();
        }
    }
}
