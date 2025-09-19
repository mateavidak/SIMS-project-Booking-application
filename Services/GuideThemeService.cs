using System;
using System.Linq;
using System.Windows;

namespace BookingApp.Services
{
    public static class GuideThemeService
    {
        public enum Theme { Light, Dark }

        const string ThemesPrefix = "/Styles/Themes/";
        const string DarkDict = "/Styles/Themes/Dark.xaml";
        const string LightDict = "/Styles/Themes/Light.xaml";

        public static void ApplyToScope(FrameworkElement scope, Theme theme)
        {
            if (scope == null) return;

            var dict = new ResourceDictionary
            {
                Source = new Uri(theme == Theme.Dark ? DarkDict : LightDict, UriKind.Relative)
            };

            var existing = scope.Resources.MergedDictionaries
                .FirstOrDefault(d => d.Source != null && d.Source.OriginalString.Contains(ThemesPrefix));

            if (existing != null)
                scope.Resources.MergedDictionaries.Remove(existing);

            scope.Resources.MergedDictionaries.Add(dict);
        }

        public static Theme GetCurrentTheme(FrameworkElement scope)
        {
            var fromScope = DetectTheme(scope?.Resources?.MergedDictionaries);
            if (fromScope.HasValue) return fromScope.Value;

            var fromApp = DetectTheme(Application.Current?.Resources?.MergedDictionaries);
            if (fromApp.HasValue) return fromApp.Value;

            return Theme.Light;
        }

        public static void ApplyFromOwner(Window child)
        {
            if (child == null) return;

            var ownerTheme = child.Owner is FrameworkElement feOwner
                ? GetCurrentTheme(feOwner)
                : GetCurrentTheme(Application.Current?.MainWindow as FrameworkElement);

            ApplyToScope(child, ownerTheme);
        }

        static Theme? DetectTheme(System.Collections.Generic.IEnumerable<ResourceDictionary> dicts)
        {
            if (dicts == null) return null;

            var themeDict = dicts.FirstOrDefault(d => d.Source != null &&
                                                      d.Source.OriginalString.Contains(ThemesPrefix));
            if (themeDict == null) return null;

            var src = themeDict.Source.OriginalString;
            if (src.EndsWith("Dark.xaml", StringComparison.OrdinalIgnoreCase)) return Theme.Dark;
            if (src.EndsWith("Light.xaml", StringComparison.OrdinalIgnoreCase)) return Theme.Light;
            return null;
        }
    }
}
