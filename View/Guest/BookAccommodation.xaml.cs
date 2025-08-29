using BookingApp.Domain.Models;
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
    /// Interaction logic for BookAccommodation.xaml
    /// </summary>
    public partial class BookAccommodation : Window
    {
        private readonly Accommodation _accommodation;
        private readonly User _currentUser;
        private readonly AccommodationReservationService _reservationService;

        public BookAccommodation(Accommodation accommodation, User currentUser, AccommodationReservationService service)
        {
            InitializeComponent();
            _accommodation = accommodation ?? throw new ArgumentNullException(nameof(accommodation));
            _currentUser = currentUser ?? throw new ArgumentNullException(nameof(currentUser));
            _reservationService = service ?? throw new ArgumentNullException(nameof(service));
        }


        private void SearchAvailableDates_Click(object sender, RoutedEventArgs e)
        {
            if (StartDatePicker.SelectedDate == null || EndDatePicker.SelectedDate == null)
            {
                MessageBox.Show("Please select both start and end dates.");
                return;
            }

            if (!int.TryParse(DaysTextBox.Text, out int requestedDays) || requestedDays <= 0)
            {
                MessageBox.Show("Please enter a valid number of reservation days.");
                return;
            }

            DateTime startDate = StartDatePicker.SelectedDate.Value;
            DateTime endDate = EndDatePicker.SelectedDate.Value;

            if (startDate > endDate)
            {
                MessageBox.Show("Start date must be before end date.");
                return;
            }

            if (requestedDays < _accommodation.MinReservationDays)
            {
                MessageBox.Show($"Minimum reservation days for this accommodation is {_accommodation.MinReservationDays}.");
                return;
            }

            int totalRangeDays = (endDate - startDate).Days + 1;

            if (requestedDays > totalRangeDays)
            {
                MessageBox.Show("Requested days exceed the selected date range.");
                return;
            }

            List<DateTime> availableDates = _reservationService.GetAvailableStartDates(_accommodation, startDate, endDate, requestedDays);

            if (availableDates.Any())
            {
                AvailableDatesListBox.ItemsSource = availableDates.Select(d => $"{d:MM/dd/yyyy} - {d.AddDays(requestedDays - 1):MM/dd/yyyy}"
    );
            }
            else
            {
                MessageBox.Show("No available dates found in selected range. Searching alternatives...");

                DateTime minStart = startDate.AddDays(-30);
                if (minStart < DateTime.Today)
                {
                    minStart = DateTime.Today;
                }

                List<DateTime> alternativeDates = _reservationService.GetAvailableStartDates(_accommodation, minStart, endDate.AddDays(30), requestedDays);

                if (alternativeDates.Any())
                {
                    AvailableDatesListBox.ItemsSource = alternativeDates.Select(d => $"{d:MM/dd/yyyy} - {d.AddDays(requestedDays - 1):MM/dd/yyyy}"
        );
                    MessageBox.Show("Alternative dates found. Please select one.");
                }
                else
                {
                    MessageBox.Show("No dates available within the alternative search range.");
                }
            }

        }
        private void ConfirmReservation_Click(object sender, RoutedEventArgs e)
        {
            if (AvailableDatesListBox.SelectedItem == null)
            {
                MessageBox.Show("Please select a date range from the list.");
                return;
            }

            if (!int.TryParse(GuestsNumberTextBox.Text, out int guestsNumber) || guestsNumber <= 0)
            {
                MessageBox.Show("Please enter a valid number of guests.");
                return;
            }

            if (guestsNumber > _accommodation.MaxGuests)
            {
                MessageBox.Show($"Maximum number of guests for this accommodation is {_accommodation.MaxGuests}.");
                return;
            }

            string selectedRange = AvailableDatesListBox.SelectedItem.ToString();
            string startDateString = selectedRange.Split('-')[0].Trim();
            DateTime selectedStartDate = DateTime.Parse(startDateString);

            int requestedDays = int.Parse(DaysTextBox.Text);

            _reservationService.CreateReservation(_accommodation, _currentUser, selectedStartDate, requestedDays, guestsNumber);

            MessageBox.Show("Reservation confirmed.");
            this.Close();
        }

        private void StartDatePicker_SelectedDateChanged(object sender, SelectionChangedEventArgs e)
        {
            if (StartDatePicker.SelectedDate.HasValue)
            {
                EndDatePicker.DisplayDateStart = StartDatePicker.SelectedDate.Value.AddDays(1);
            }
        }
    }
}
