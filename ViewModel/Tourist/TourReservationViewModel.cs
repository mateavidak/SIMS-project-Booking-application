using BookingApp.Domain.Models;
using BookingApp.Services;
using BookingApp.ViewModel.Tourist;
using BookingApp.ViewModel.Tourist.Interfaces;
using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Input;

namespace BookingApp.ViewModel.Tourist
{
    public class TourReservationsViewModel : BaseViewModel
    {
        private readonly TourReservationCoordinator _coordinator;
        private readonly Tour _tour;

        // ObservableCollection za prikaz unetih turista
        public ObservableCollection<Tourists> EnteredTourists { get; } = new();

        // Binding za UI kontrole
        private string _firstName;
        public string FirstName
        {
            get => _firstName;
            set { _firstName = value; OnPropertyChanged(); }
        }

        private string _lastName;
        public string LastName
        {
            get => _lastName;
            set { _lastName = value; OnPropertyChanged(); }
        }

        private int _selectedAge;
        public int SelectedAge
        {
            get => _selectedAge;
            set { _selectedAge = value; OnPropertyChanged(); }
        }

        private int _numberOfPeople;
        public int NumberOfPeople
        {
            get => _numberOfPeople;
            set { _numberOfPeople = value; OnPropertyChanged(); }
        }

        private TourStartTime _selectedTourStartTime;
        public TourStartTime SelectedTourStartTime
        {
            get => _selectedTourStartTime;
            set { _selectedTourStartTime = value; OnPropertyChanged(); }
        }

        public ObservableCollection<TourStartTime> TourStartTimes { get; }

        // Commands
        public ICommand AddPersonCommand { get; }
        public ICommand RemovePersonCommand { get; }
        public ICommand ConfirmReservationCommand { get; }
        public ICommand CancelCommand { get; }

        // Zatvaranje prozora
        public Action CloseAction { get; set; }

        public TourReservationsViewModel(Tour tour, TourReservationViewService service)
        {
            _tour = tour ?? throw new ArgumentNullException(nameof(tour));

            var ui = new TourReservationUIHandlerMock(EnteredTourists); // koristi Tourists
            var validation = new TourReservationValidationService();
            var input = new TouristInputService();

            _coordinator = new TourReservationCoordinator(tour, service, validation, input, ui);

            TourStartTimes = new ObservableCollection<TourStartTime>(tour.TourStartTimes);
            SelectedTourStartTime = TourStartTimes.FirstOrDefault();

            AddPersonCommand = new RelayCommand(_ => AddPerson());
            RemovePersonCommand = new RelayCommand(param => RemovePerson(param));
            ConfirmReservationCommand = new RelayCommand(_ => ConfirmReservation());
            CancelCommand = new RelayCommand(_ => CloseAction?.Invoke());
        }

        private void AddPerson()
        {
            _coordinator.TrySetNumberOfPeople(NumberOfPeople.ToString());
            if (_coordinator.TryAddTourist(FirstName, LastName, SelectedAge.ToString()))
            {
                // Reset input fields
                FirstName = "";
                LastName = "";
                SelectedAge = 0;
            }
        }

        private void RemovePerson(object param)
        {
            if (param is Tourists tourist)
            {
                int index = EnteredTourists.IndexOf(tourist);
                _coordinator.RemoveTouristAt(index);
            }
        }

        private void ConfirmReservation()
        {
            if (!_coordinator.TrySetNumberOfPeople(NumberOfPeople.ToString())) return;
            if (!_coordinator.ValidateBeforeConfirmation()) return;

            if (!_coordinator.ValidateTourStartTime(SelectedTourStartTime)) return;

            if (SelectedTourStartTime.EmptySpots == 0)
            {
                if (!_coordinator.HandleFullyBooked(SelectedTourStartTime)) return;
            }

            if (!_coordinator.HandleCapacity(SelectedTourStartTime)) return;

            _coordinator.ConfirmReservation(SelectedTourStartTime);
            CloseAction?.Invoke();
        }
    }

    // Mock UIHandler koji koristi ObservableCollection<Tourists>
    public class TourReservationUIHandlerMock : ITourReservationUIHandler
    {
        private ObservableCollection<Tourists> _collection;

        public TourReservationUIHandlerMock(ObservableCollection<Tourists> collection)
        {
            _collection = collection;
        }

        public void RefreshTouristList(System.Collections.Generic.List<Tourists> tourists)
        {
            _collection.Clear();
            foreach (var t in tourists)
                _collection.Add(t);
        }

        public void ResetInputFields()
        {
            // VM već resetuje polja preko bindovanja
        }

        public void ShowMessage(string message, string title = "Info", MessageBoxImage icon = MessageBoxImage.Information)
        {
            MessageBox.Show(message, title, MessageBoxButton.OK, icon);
        }

        public void CloseWindow()
        {
            // Zatvaranje prozora ide preko CloseAction u VM
        }

        public void ShowAlternativeToursWindow(AlternativeToursViewModel viewModel)
        {
            var window = new BookingApp.View.Tourist.AlternativeTours
            {
                DataContext = viewModel,
                Owner = Application.Current.Windows.OfType<Window>().FirstOrDefault(),
                WindowStartupLocation = WindowStartupLocation.CenterOwner
            };
            window.ShowDialog();
        }

        public void ShowTourReservationsWindow(TourReservationsViewModel viewModel)
        {
            var window = new BookingApp.View.Tourist.TourReservations
            {
                DataContext = viewModel
            };
            window.ShowDialog();
        }
    }
}
