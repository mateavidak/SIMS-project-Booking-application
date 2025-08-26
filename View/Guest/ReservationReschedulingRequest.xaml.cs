using BookingApp.Domain.Models;
using BookingApp.Services;
using System;
using System.Windows;

namespace BookingApp.View.Guest
{
    public partial class ReservationReschedulingRequest : Window
    {
        private readonly AccommodationReservation _reservation;
        private readonly ReservationReschedulingRequestService _service;
        private readonly AccommodationReservationService _reservationService;

        public string ReservationInfo => $"{_reservation.Accommodation.Name} ({_reservation.StartDate:yyyy-MM-dd} - {_reservation.EndDate:yyyy-MM-dd})";

        public ReservationReschedulingRequest(AccommodationReservation reservation, ReservationReschedulingRequestService service, AccommodationReservationService reservationService)
        {
            InitializeComponent();
            _reservation = reservation ?? throw new ArgumentNullException(nameof(reservation));
            _service = service ?? throw new ArgumentNullException(nameof(service));
            _reservationService = reservationService ?? throw new ArgumentNullException(nameof(reservationService));
            DataContext = this;
        }

        private void SendRequest_Click(object sender, RoutedEventArgs e)
        {
            if (!NewStartDatePicker.SelectedDate.HasValue || !NewEndDatePicker.SelectedDate.HasValue)
            {
                MessageBox.Show("Please select both start and end dates.");
                return;
            }

            var newStart = NewStartDatePicker.SelectedDate.Value;
            var newEnd = NewEndDatePicker.SelectedDate.Value;

            if (newStart >= newEnd)
            {
                MessageBox.Show("Start date must be before end date.");
                return;
            }

            try
            {
                _reservation.Status = ReservationStatus.Requested;
                _reservationService.UpdateReservationStatus(_reservation);
                _service.CreateRequest(_reservation.Id, newStart, newEnd);
                MessageBox.Show("Your request has been sent to the owner.");
                DialogResult = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error sending request: {ex.Message}");
            }
        }
    }
}
