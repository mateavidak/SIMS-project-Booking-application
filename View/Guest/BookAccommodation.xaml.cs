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
    /// Interaction logic for BookAccommodation.xaml
    /// </summary>
    public partial class BookAccommodation : Window
    {
        private readonly Accommodation _accommodation;
        private readonly User _currentUser;

        public BookAccommodation(Accommodation accommodation, User currentUser)
        {
            InitializeComponent();
            _accommodation = accommodation;
            _currentUser = currentUser;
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

            AccommodationReservationRepository reservationRepository = new AccommodationReservationRepository();
            List<AccommodationReservation> reservations = reservationRepository.GetAll()
                .Where(r => r.Accommodation.Id == _accommodation.Id)
                .ToList();

            List<DateTime> availableDates = FindAvailableStartDates(startDate, endDate, requestedDays, reservations);
            AvailableDatesListBox.ItemsSource = availableDates.Select(d => d.ToString("yyyy-MM-dd"));

            if (availableDates.Any())
            {
                MessageBox.Show("Available dates found. Please select one.");
            }
            else
            {
                MessageBox.Show("No available dates found in selected range. Searching alternatives...");
                List<DateTime> alternativeDates = FindAvailableStartDates(startDate.AddDays(-30), endDate.AddDays(30), requestedDays, reservations);

                if (alternativeDates.Any())
                {
                    availableDates = alternativeDates;
                    AvailableDatesListBox.ItemsSource = availableDates.Select(d => d.ToString("yyyy-MM-dd"));
                    MessageBox.Show("Alternative dates found. Please select one.");
                }
                else
                {
                    MessageBox.Show("No dates available within the alternative search range.");
                }
            }

        }
        private List<DateTime> FindAvailableStartDates(DateTime startDate, DateTime endDate, int requestedDays, List<AccommodationReservation> reservations)
        {
            List<DateTime> availableDates = new List<DateTime>();

            for (DateTime date = startDate; date <= endDate.AddDays(-requestedDays + 1); date = date.AddDays(1))
            {
                bool isFree = true;
                for (int i = 0; i < requestedDays; i++)
                {
                    DateTime checkDate = date.AddDays(i);
                    if (reservations.Any(r => checkDate >= r.StartDate && checkDate <= r.EndDate))
                    {
                        isFree = false;
                        break;
                    }
                }

                if (isFree)
                {
                    availableDates.Add(date);
                }
            }

            return availableDates;
        }

        private void ConfirmReservation_Click(object sender, RoutedEventArgs e)
        {
            if (AvailableDatesListBox.SelectedItem == null)
            {
                MessageBox.Show("Please select a date from the list.");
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

            DateTime selectedStartDate = DateTime.Parse(AvailableDatesListBox.SelectedItem.ToString());
            DateTime selectedEndDate = selectedStartDate.AddDays(int.Parse(DaysTextBox.Text) - 1);

            AccommodationReservation newReservation = new AccommodationReservation(
                GenerateNewReservationId(),
                _accommodation,
                _currentUser,
                selectedStartDate,
                selectedEndDate,
                guestsNumber
            );

            AccommodationReservationRepository reservationRepository = new AccommodationReservationRepository();
            reservationRepository.Add(newReservation);
            reservationRepository.Save();

            MessageBox.Show("Reservation confirmed.");
            this.Close();
        }

        private int GenerateNewReservationId()
        {
            AccommodationReservationRepository repository = new AccommodationReservationRepository();
            return repository.GetAll().Count + 1;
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
