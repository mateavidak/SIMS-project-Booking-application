using BookingApp.Domain.IRepositories;
using BookingApp.Domain.Models;
using BookingApp.Repositories;
using BookingApp.Services;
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
        private readonly AccommodationReservationService _reservationService;
        private readonly List<AccommodationReservation> _userReservations;
        private readonly RateAccommodationService _ratingService;

        public GuestReservations(User user, AccommodationReservationService service, RateAccommodationService ratingService)
        {
            InitializeComponent();
            _currentUser = user ?? throw new ArgumentNullException(nameof(user));
            _reservationService = service ?? throw new ArgumentNullException(nameof(service));
            _ratingService = ratingService ?? throw new ArgumentNullException(nameof(ratingService));

            _userReservations = _reservationService.GetReservationsByGuest(_currentUser);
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

            if (_ratingService.HasAlreadyRated(reservation))
            {
                MessageBox.Show("You have already rated this reservation!");
                return;
            }

            var rateWindow = new RateAccommodation(reservation, _ratingService);
            rateWindow.ShowDialog();
        }
    }
}
