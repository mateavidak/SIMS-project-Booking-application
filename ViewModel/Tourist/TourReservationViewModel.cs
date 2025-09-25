using BookingApp.Domain.Models;
using BookingApp.Repositories;
using BookingApp.Services;
using BookingApp.View.Tourist;
using BookingApp.ViewModel.Tourist;
using BookingApp.ViewModel.Tourist.Interfaces;
using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Input;

namespace BookingApp.ViewModel.Tourist
{
    // Extended Tourist class sa DisplayIndex
    public class TouristWithIndex : Tourists
    {
        public string DisplayIndex { get; set; }

        public TouristWithIndex(int index, string firstName, string lastName, int age)
        {
            DisplayIndex = $"{index}.";
            FirstName = firstName;
            LastName = lastName;
            Age = age;
        }
    }

    public class TourReservationsViewModel : INotifyPropertyChanged
    {
        private readonly TourReservationCoordinator _coordinator;
        private readonly Tour _tour;
        private readonly TourReservationViewService _service;
        private readonly NavigationWindowTouristViewModel _navigationViewModel;

        // Tour name for binding
        public string Name => _tour?.Name ?? "Unknown Tour";

        // ObservableCollection za prikaz unetih turista
        public ObservableCollection<TouristWithIndex> EnteredTourists { get; } = new();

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

        private string _ageText;
        public string AgeText
        {
            get => _ageText;
            set { _ageText = value; OnPropertyChanged(); }
        }

        private int _numberOfPeople = 1;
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

        public TourReservationsViewModel(Tour tour, TourReservationViewService service, NavigationWindowTouristViewModel navigationViewModel = null)
        {
            _tour = tour ?? throw new ArgumentNullException(nameof(tour));
            _service = service ?? throw new ArgumentNullException(nameof(service));
            _navigationViewModel = navigationViewModel;

            var ui = new TourReservationUIHandlerMock(new ObservableCollection<Tourists>());
            var validation = new TourReservationValidationService();
            var input = new TouristInputService();

            _coordinator = new TourReservationCoordinator(tour, service, validation, input, ui);

            TourStartTimes = new ObservableCollection<TourStartTime>(tour.TourStartTimes);
            SelectedTourStartTime = TourStartTimes.FirstOrDefault();

            AddPersonCommand = new RelayCommand(_ => AddPerson(), _ => CanAddPerson());
            RemovePersonCommand = new RelayCommand(param => RemovePerson(param));
            ConfirmReservationCommand = new RelayCommand(_ => ConfirmReservation(), _ => CanConfirmReservation());
            CancelCommand = new RelayCommand(_ => Cancel());
        }

        private bool CanAddPerson()
        {
            return !string.IsNullOrWhiteSpace(FirstName) &&
                   !string.IsNullOrWhiteSpace(LastName) &&
                   !string.IsNullOrWhiteSpace(AgeText) &&
                   int.TryParse(AgeText, out int age) && age > 0 &&
                   EnteredTourists.Count < NumberOfPeople;
        }

        private bool CanConfirmReservation()
        {
            return EnteredTourists.Count == NumberOfPeople &&
                   NumberOfPeople > 0 &&
                   SelectedTourStartTime != null;
        }

        private void AddPerson()
        {
            if (!CanAddPerson()) return;

            if (!int.TryParse(AgeText, out int age) || age <= 0)
            {
                MessageBox.Show("Please enter a valid age.", "Invalid Age", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (EnteredTourists.Count >= NumberOfPeople)
            {
                MessageBox.Show($"You can only add {NumberOfPeople} people.", "Limit Reached", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // Dodaj osobu u listu
            var tourist = new TouristWithIndex(EnteredTourists.Count + 1, FirstName, LastName, age);
            EnteredTourists.Add(tourist);

            // Reset input fields
            FirstName = "";
            LastName = "";
            AgeText = "";

            // Update command availability
            CommandManager.InvalidateRequerySuggested();
        }

        private void RemovePerson(object param)
        {
            if (param is TouristWithIndex tourist)
            {
                EnteredTourists.Remove(tourist);

                // Update display indices
                for (int i = 0; i < EnteredTourists.Count; i++)
                {
                    EnteredTourists[i].DisplayIndex = $"{i + 1}.";
                }

                CommandManager.InvalidateRequerySuggested();
            }
        }

        private void ConfirmReservation()
        {
            if (!CanConfirmReservation()) return;

            try
            {
                Console.WriteLine($"=== STARTING RESERVATION CONFIRMATION ===");
                Console.WriteLine($"Selected tour: {Name}");
                Console.WriteLine($"Number of people: {NumberOfPeople}");
                Console.WriteLine($"Tourists entered: {EnteredTourists.Count}");

                // Konvertuj TouristWithIndex u Tourists
                var tourists = EnteredTourists.Select(t => new Tourists
                {
                    TouristId = 0, // Biće postavljen u repository
                    FirstName = t.FirstName,
                    LastName = t.LastName,
                    Age = t.Age,
                    ReservationId = 0, // Biće postavljen u repository
                    TourStartTimeId = SelectedTourStartTime.Id,
                    JoinedKeyPoint = 0,
                    HasArrived = false
                }).ToList();

                // Pozovi rezervaciju
                var result = _service.ConfirmReservation(_tour, tourists, NumberOfPeople, SelectedTourStartTime);

                if (result.success)
                {
                    MessageBox.Show("Reservation confirmed successfully!", "Success",
                                  MessageBoxButton.OK, MessageBoxImage.Information);
                    GoHome();
                }
                else
                {
                    Console.WriteLine($"Reservation failed: {result.message}");

                    // Provjeri da li je razlog što je tura popunjena
                    if (result.message.Contains("fully booked") || result.message.Contains("available spots"))
                    {
                        Console.WriteLine("Tour is fully booked - checking for alternatives...");

                        // Umesto MessageBox-a, provjeri da li postoje alternativne ture
                        if (_navigationViewModel != null && _tour.Location != null)
                        {
                            var alternativeTours = _service.GetAlternativeTours(_tour.Location, _tour, NumberOfPeople);

                            if (alternativeTours.Any())
                            {
                                Console.WriteLine($"Found {alternativeTours.Count} alternative tours - showing alternatives view");
                                // Postoje alternativne ture - otvori alternativni tours view
                                _navigationViewModel.ShowAlternativeTours(_service, _tour.Location, _tour, NumberOfPeople);
                            }
                            else
                            {
                                Console.WriteLine("No alternative tours found - showing message");
                                // Nema alternativnih tura - prikaži poruku i otvori prazan alternatives view
                                MessageBox.Show("Tour is fully booked and no alternative tours are available for this destination.",
                                               "No Alternatives Available", MessageBoxButton.OK, MessageBoxImage.Information);
                                _navigationViewModel.ShowAlternativeTours(_service, _tour.Location, _tour, NumberOfPeople);
                            }
                        }
                        else
                        {
                            Console.WriteLine("Cannot show alternatives - missing navigation or location");
                            MessageBox.Show(result.message, "Reservation Error", MessageBoxButton.OK, MessageBoxImage.Error);
                        }
                    }
                    else
                    {
                        // Za druge greške prikaži standardnu poruku
                        Console.WriteLine("Other reservation error - showing standard message");
                        MessageBox.Show(result.message, "Reservation Error", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }

                Console.WriteLine($"=== RESERVATION CONFIRMATION COMPLETED ===");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"ERROR in ConfirmReservation: {ex.Message}");
                Console.WriteLine($"Stack trace: {ex.StackTrace}");
                MessageBox.Show($"Error confirming reservation: {ex.Message}", "Error",
                              MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Cancel()
        {
            GoHome();
        }

        private void GoHome()
        {
            if (_navigationViewModel != null)
            {
                _navigationViewModel.HomeCommand.Execute(null);
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }

    // Mock UIHandler - zadržan za kompatibilnost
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

        public void ResetInputFields() { }

        public void ShowMessage(string message, string title = "Info", MessageBoxImage icon = MessageBoxImage.Information)
        {
            MessageBox.Show(message, title, MessageBoxButton.OK, icon);
        }

        public void CloseWindow() { }

        public void ShowAlternativeToursWindow(AlternativeToursViewModel viewModel) { }

        public void ShowTourReservationsWindow(TourReservationsViewModel viewModel) { }
    }
}