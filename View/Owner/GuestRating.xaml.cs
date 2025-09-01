using BookingApp.Domain.Models;
using BookingApp.Services.DTO;
using BookingApp.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace BookingApp.View.Owner
{
    public partial class GuestRating : Window
    {
        private readonly int _ownerId;
        private readonly GuestRatingService _guestRatingService;
        private List<GuestReservationsDTO> _reservations;

        public event Action RatingSaved;

        public GuestRating(int ownerId, GuestRatingService guestRatingService)
        {
            InitializeComponent();
            _ownerId = ownerId;
            _guestRatingService = guestRatingService;
            LoadReservations();
        }

        private void LoadReservations()
        {
            _reservations = _guestRatingService.GetPendingRatingsForOwner(_ownerId);
            ReservationComboBox.ItemsSource = _reservations;
        }

        private void SaveRating_Click(object sender, RoutedEventArgs e)
        {
            if (ReservationComboBox.SelectedItem is not GuestReservationsDTO selected)
            {
                MessageBox.Show("Please select a reservation.");
                return;
            }

            int cleanliness = int.Parse(((ComboBoxItem)txtCleanliness.SelectedItem).Content.ToString());
            int ruleCompliance = int.Parse(((ComboBoxItem)txtRuleCompliance.SelectedItem).Content.ToString());
            string comment = txtComment.Text;

            var rating = new BookingApp.Domain.Models.GuestRating(
                selected.GuestId,
                _ownerId,
                selected.AccommodationId,
                selected.ReservationId,
                cleanliness,
                ruleCompliance,
                comment
            );

            _guestRatingService.SaveGuestRating(rating);

            MessageBox.Show("Guest successfully rated.");
            RatingSaved?.Invoke();
            Close();
        }
    }
}
