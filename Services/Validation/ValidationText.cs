using System.Globalization;
using BookingApp.Localization;
using BookingApp.Properties; 

namespace BookingApp.Services.Validation
{
    public static class ValidationText
    {
        static CultureInfo Current =>
            TranslationSource.Instance.CurrentCulture ?? CultureInfo.CurrentUICulture;

        static string Get(string key) =>
            Resources.ResourceManager.GetString(key, Current) ?? key;

        public static string Warn(string key) => "⚠ " + Get(key);
    }
}
