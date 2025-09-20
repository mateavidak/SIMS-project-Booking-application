using System.Windows;
using BookingApp.Domain.Models;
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

            var app = (App)Application.Current;
            GuideThemeService.ApplyToScope(this, Theme.Light);
            app.ChangeLanguage(ENG);

            DataContext = new MainWindowGuideViewModel(
                user,
                app.ChangeLanguage,
                theme => GuideThemeService.ApplyToScope(this, theme),
                () =>
                {
                    App.CurrentUser = null;
                    var signIn = new SignInForm();
                    signIn.Show();
                    Close();
                });
        }
    }
}
