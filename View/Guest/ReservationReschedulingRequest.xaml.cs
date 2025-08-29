using System;
using System.Windows;
using BookingApp.Domain.Models;
using BookingApp.Services;

namespace BookingApp.View.Guest
{
    public partial class ReservationReschedulingRequest : Window
    {
        private readonly AccommodationReservation _reservation;
        private readonly ReservationReschedulingRequestService _service;
        private readonly AccommodationReservationService _reservationService;

        public ReservationReschedulingRequest(AccommodationReservation reservation, ReservationReschedulingRequestService service, AccommodationReservationService reservationService)
        {
            InitializeComponent();
            _reservation = reservation ?? throw new ArgumentNullException(nameof(reservation));
            _service = service ?? throw new ArgumentNullException(nameof(service));
            _reservationService = reservationService ?? throw new ArgumentNullException(nameof(reservationService));
            DataContext = this;

            NewStartDatePicker.DisplayDateStart = DateTime.Today;
            NewStartDatePicker.SelectedDateChanged += (s, e) =>
            {
                if (NewStartDatePicker.SelectedDate.HasValue)
                {
                    NewEndDatePicker.DisplayDateStart = NewStartDatePicker.SelectedDate.Value.AddDays(1);
                }
            };
        }

        private void SendRequest_Click(object sender, RoutedEventArgs e)
        {
            if (!AreDatesSelected()) return;

            var newStart = NewStartDatePicker.SelectedDate.Value;
            var newEnd = NewEndDatePicker.SelectedDate.Value;

            if (!IsDateRangeValid(newStart, newEnd)) return;
            if (!MeetsMinDaysRequirement(newStart, newEnd)) return;

            TrySendRequest(newStart, newEnd);
        }

        private bool AreDatesSelected()
        {
            if (!NewStartDatePicker.SelectedDate.HasValue || !NewEndDatePicker.SelectedDate.HasValue)
            {
                MessageBox.Show("Please select both start and end dates.");
                return false;
            }
            return true;
        }

        private bool IsDateRangeValid(DateTime newStart, DateTime newEnd)
        {
            if (newStart >= newEnd)
            {
                MessageBox.Show("Start date must be before end date.");
                return false;
            }
            return true;
        }

        private bool MeetsMinDaysRequirement(DateTime newStart, DateTime newEnd)
        {
            int days = (newEnd - newStart).Days;

            if (days < _reservation.Accommodation.MinReservationDays)
            {
                MessageBox.Show($"This accommodation requires a minimum stay of {_reservation.Accommodation.MinReservationDays} days.");
                return false;
            }
            return true;
        }

        private void TrySendRequest(DateTime newStart, DateTime newEnd)
        {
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


        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
        }
    }
}
