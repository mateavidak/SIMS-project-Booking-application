using BookingApp.Domain.Models;
using BookingApp.Services;
using System.Windows;

namespace BookingApp.View.Tourist
{
    public partial class TourReservations : Window
    {
        private readonly TourReservationCoordinator _coordinator;

        public TourReservations(Tour tour, TourReservationViewService service)
        {
            InitializeComponent();

            var ui = new TourReservationUIHandler(this, FirstNameTextBox, LastNameTextBox, AgeComboBox, PersonListBox);
            var validation = new TourReservationValidationService();
            var input = new TouristInputService();

            _coordinator = new TourReservationCoordinator(tour, service, validation, input, ui, this);
            InitUI(tour);
        }

        public TourReservations(Tour tour, TourReservationViewService service, System.Collections.Generic.List<Tour> allTours)
            : this(tour, service) { }

        private void InitUI(Tour tour)
        {
            TourNameTextBlock.Text = $"Selected tour: {tour.Name}";
            AgeComboBox.ItemsSource = System.Linq.Enumerable.Range(1, 100);
            DateComboBox.ItemsSource = tour.TourStartTimes;
            DateComboBox.DisplayMemberPath = "DateStart";
            DateComboBox.SelectedIndex = 0;
        }

        private void AddPerson_Click(object sender, RoutedEventArgs e)
        {
            _coordinator.TrySetNumberOfPeople(PeopleCountTextBox.Text);
            _coordinator.TryAddTourist(FirstNameTextBox.Text, LastNameTextBox.Text, AgeComboBox.Text);
        }

        private void ConfirmReservation_Click(object sender, RoutedEventArgs e)
        {
            if (!_coordinator.TrySetNumberOfPeople(PeopleCountTextBox.Text)) return;
            if (!_coordinator.ValidateBeforeConfirmation()) return;

            var tourStartTime = DateComboBox.SelectedItem as TourStartTime;
            if (!_coordinator.ValidateTourStartTime(tourStartTime)) return;

            if (tourStartTime.EmptySpots == 0)
            {
                if (!_coordinator.HandleFullyBooked(tourStartTime)) return;
            }

            if (!_coordinator.HandleCapacity(tourStartTime)) return;

            _coordinator.ConfirmReservation(tourStartTime);
        }

        private void RemovePerson_Click(object sender, RoutedEventArgs e)
        {
            _coordinator.RemoveTouristAt(PersonListBox.SelectedIndex);
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}