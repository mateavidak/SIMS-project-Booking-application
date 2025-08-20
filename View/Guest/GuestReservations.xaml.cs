using BookingApp.Domain.Models;
using BookingApp.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace BookingApp.View.Guest
{
    /// <summary>
    /// Interaction logic for GuestReservations.xaml
    /// </summary>
    public partial class GuestReservations : Window
    {
        private readonly User _currentUser;
        private readonly AccommodationReservationRepository _reservationRepo = new AccommodationReservationRepository();
        private readonly List<AccommodationReservation> _userReservations;

        public GuestReservations(User user)
        {
            InitializeComponent();
            _currentUser = user;
            _userReservations = _reservationRepo.GetAll()
                                    .Where(r => r.Guest.Id == _currentUser.Id)
                                    .ToList();
            LoadReservations();
        }

        private void LoadReservations()
        {
            var active = _userReservations
                .Where(r => r.EndDate >= DateTime.Now)
                .ToList();

            var past = _userReservations
                .Where(r => r.EndDate < DateTime.Now)
                .ToList();

            ActiveReservationsList.ItemsSource = active;
            PastReservationsList.ItemsSource = past;
        }

        private void RateButton_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            var reservation = button?.DataContext as AccommodationReservation;

            if (reservation == null) return;

            if (reservation.EndDate.AddDays(5) < DateTime.Now)
            {
                MessageBox.Show("You can no longer rate this reservation (more than 5 days have passed)");
                return;
            }

            var rateWindow = new RateAccommodation(reservation);
            rateWindow.ShowDialog();
        }
    }
}
