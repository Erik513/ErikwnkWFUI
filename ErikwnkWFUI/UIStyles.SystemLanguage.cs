using System.Globalization;
using ErikwnkWFUI.Styles;

namespace ErikwnkWFUI
{
    public static partial class UIStyles
    {
        /// <summary>
        /// The language that fits the one of Windows: German where Windows is German, English everywhere else. For the first start:
        /// <c>UIStyles.Language = UIStyles.SystemLanguage;</c> before <c>RememberAppearance</c>, which then puts a saved choice over it.
        /// </summary>
        public static UILanguage SystemLanguage
        {
            get { return LanguageOf(CultureInfo.CurrentUICulture); }
        }

        internal static UILanguage LanguageOf(CultureInfo culture)
        {
            return culture.TwoLetterISOLanguageName == "de" ? UILanguage.German : UILanguage.English;
        }
    }
}
