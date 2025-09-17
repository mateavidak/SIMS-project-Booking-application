using System;
using System.Linq;
using System.Windows;

namespace BookingApp.Services
{
    public static class GuideThemeService
    {
        public enum Theme { Light, Dark }

        public static void ApplyToScope(FrameworkElement scope, Theme theme)
        {
            if (scope == null) return;

            var dict = new ResourceDictionary();
            switch (theme)
            {
                case Theme.Dark:
                    dict.Source = new Uri("/Styles/Themes/Dark.xaml", UriKind.Relative);
                    break;
                default:
                    dict.Source = new Uri("/Styles/Themes/Light.xaml", UriKind.Relative);
                    break;
            }

            var existing = scope.Resources.MergedDictionaries
                               .FirstOrDefault(d => d.Source != null &&
                                                    d.Source.OriginalString.Contains("/Styles/Themes/"));
            if (existing != null)
                scope.Resources.MergedDictionaries.Remove(existing);

            scope.Resources.MergedDictionaries.Add(dict);
        }
    }
}
