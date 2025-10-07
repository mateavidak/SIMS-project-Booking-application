using BookingApp.Domain.Models;
using System;
using System.Windows;
using System.Windows.Controls;

namespace BookingApp.View.Guest
{
    public partial class NavigationDrawer : UserControl
    {
        public User CurrentUser
        {
            get => (User)DataContext;
            set => DataContext = value;
        }

        public NavigationDrawer()
        {
            InitializeComponent();
        }

        public event Action HomeClicked;
        public event Action ReservationsClicked;
        public event Action FlexibleClicked;
        public event Action ReviewsClicked;
        public event Action ForumsClicked;
        public event Action LogoutClicked;

        private void HomeBtn_Click(object sender, RoutedEventArgs e) => HomeClicked?.Invoke();
        private void ReservationsBtn_Click(object sender, RoutedEventArgs e) => ReservationsClicked?.Invoke();
        private void FlexibleBtn_Click(object sender, RoutedEventArgs e) => FlexibleClicked?.Invoke();
        private void ReviewsBtn_Click(object sender, RoutedEventArgs e) => ReviewsClicked?.Invoke();
        private void ForumsBtn_Click(object sender, RoutedEventArgs e) => ForumsClicked?.Invoke();
        private void LogoutBtn_Click(object sender, RoutedEventArgs e) => LogoutClicked?.Invoke();
    }
}
