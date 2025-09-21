using System.Globalization;
using System.Threading;
using System.Windows;
using BookingApp.Domain.Models;
using BookingApp.Localization;
using BookingApp.Services;
using BookingApp.View.Owner;
using BookingApp.ViewModel.Guide;
using static BookingApp.Services.GuideThemeService;

namespace BookingApp.View.Guide
{
    public partial class MainWindowGuide : Window
    {
        private const string ENG = "en-US";

        public MainWindowGuide(User user)
        {
            InitializeComponent();

            var vm = new BookingApp.ViewModel.Guide.MainWindowGuideViewModel(
                user,
                changeLanguage: ApplyLanguage,
                applyTheme: ApplyTheme,
                logout: () => Close()
            );

            DataContext = vm;
            ApplyTheme(Theme.Light);
        }

        private void ApplyLanguage(string cultureName)
        {
            var culture = new CultureInfo(cultureName);
            Thread.CurrentThread.CurrentCulture = culture;
            Thread.CurrentThread.CurrentUICulture = culture;
            TranslationSource.Instance.CurrentCulture = culture;
        }

        private void ApplyTheme(Theme theme)
        {
            GuideThemeService.ApplyToScope(this, theme);
        }
    }
}
