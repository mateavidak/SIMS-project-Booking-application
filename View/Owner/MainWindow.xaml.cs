using System;
using System.Windows;
using BookingApp.Model;

namespace BookingApp.View.Owner
{
    public partial class MainWindow : Window
    {
        private readonly User _currentUser;

        public MainWindow(User user)
        {
            InitializeComponent();

            _currentUser = user ?? throw new ArgumentNullException(nameof(user));

            Title = $"Booking app – {_currentUser.Username}";

            if (_currentUser.Type != UserType.Owner)
                btnRegisterAccommodation.Visibility = Visibility.Collapsed;
        }

        private void RegisterAccommodation_Click(object sender, RoutedEventArgs e)
        {
            var reg = new AccommodationRegistration(_currentUser.Id);
            reg.Owner = this;
            reg.ShowDialog();
        }

        private void Logout_Click(object sender, RoutedEventArgs e)
        {
            App.CurrentUser = null;
            var signIn = new SignInForm();
            signIn.Show();
            Close();
        }
    }
}

