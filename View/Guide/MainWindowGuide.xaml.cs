using System.Windows;
using BookingApp.Domain.Models;
using BookingApp.Services;
using BookingApp.View.Owner;
using BookingApp.ViewModel.Guide    ;
using static BookingApp.Services.GuideThemeService;

namespace BookingApp.View.Guide
{
    public partial class MainWindowGuide : Window
    {
        private App app;
        private const string SRB = "sr-Latn-RS";
        private const string ENG = "en-US";
        private readonly MainWindowGuideViewModel _viewModel;

        public MainWindowGuide(User user)
        {
            InitializeComponent();
            app = (App)Application.Current;
            app.ChangeLanguage(ENG);
            _viewModel = new MainWindowGuideViewModel(user);
            DataContext = _viewModel;
            GuideThemeService.ApplyToScope(this, Theme.Light);

        }

        private void Logout_Click(object sender, RoutedEventArgs e)
        {
            App.CurrentUser = null;
            var signIn = new SignInForm();
            signIn.Show();
            Close();
        }

        private void Serbian_Click(object sender, RoutedEventArgs e)
        {
            app.ChangeLanguage(SRB);


        }

        private void English_Click(object sender, RoutedEventArgs e)
        {
            app.ChangeLanguage(ENG);
        }

        private void ThemeLight_Click(object sender, RoutedEventArgs e)
        {
            GuideThemeService.ApplyToScope(this, Theme.Light);
        }

        private void ThemeDark_Click(object sender, RoutedEventArgs e)
        {
            GuideThemeService.ApplyToScope(this, Theme.Dark);
        }


    }
}
