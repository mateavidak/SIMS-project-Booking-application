using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using System.Linq;
using System.Windows;
using BookingApp.Services.DTO;
using BookingApp.Services;
using BookingApp.Repositories;
using BookingApp.Domain.Models;
using System.Collections.Generic;
using System.Collections.Specialized;
using BookingApp.ViewModel.Tourist;

namespace BookingApp.ViewModel.Tourist
{
    public class CreateTourRequestViewModel : INotifyPropertyChanged
    {
        private readonly NavigationWindowTouristViewModel _navigationViewModel;
        private readonly TourRequestService _tourRequestService;

        // Basic request properties
        private string _city = string.Empty;
        private string _state = string.Empty;
        private string _language = string.Empty;
        private string _description = string.Empty;
        private DateTime? _startDate;
        private DateTime? _endDate;
        private int _numberOfPeople = 1;

        // Person input properties
        private string _firstName = string.Empty;
        private string _lastName = string.Empty;
        private string _ageText = string.Empty;

        // Validation message
        private string _touristValidationMessage = string.Empty;

        public string City
        {
            get => _city;
            set
            {
                _city = value ?? string.Empty;
                OnPropertyChanged();
            }
        }

        public string State
        {
            get => _state;
            set
            {
                _state = value ?? string.Empty;
                OnPropertyChanged();
            }
        }

        public string Language
        {
            get => _language;
            set
            {
                _language = value ?? string.Empty;
                OnPropertyChanged();
            }
        }

        public string Description
        {
            get => _description;
            set
            {
                _description = value ?? string.Empty;
                OnPropertyChanged();
            }
        }

        public DateTime? StartDate
        {
            get => _startDate;
            set
            {
                _startDate = value;
                OnPropertyChanged();
            }
        }

        public DateTime? EndDate
        {
            get => _endDate;
            set
            {
                _endDate = value;
                OnPropertyChanged();
            }
        }

        public int NumberOfPeople
        {
            get => _numberOfPeople;
            set
            {
                _numberOfPeople = value;
                OnPropertyChanged();
                CheckTouristCount();
            }
        }

        public string FirstName
        {
            get => _firstName;
            set
            {
                _firstName = value ?? string.Empty;
                OnPropertyChanged();
            }
        }

        public string LastName
        {
            get => _lastName;
            set
            {
                _lastName = value ?? string.Empty;
                OnPropertyChanged();
            }
        }

        public string AgeText
        {
            get => _ageText;
            set
            {
                _ageText = value ?? string.Empty;
                OnPropertyChanged();
            }
        }

        public string TouristValidationMessage
        {
            get => _touristValidationMessage;
            set
            {
                _touristValidationMessage = value;
                OnPropertyChanged();
            }
        }

        // Collection of tourists
        public ObservableCollection<TouristInfo> Tourists { get; set; }

        // Lista dostupnih jezika
        public ObservableCollection<string> AvailableLanguages { get; }

        // Commands
        public ICommand AddPersonCommand { get; }
        public ICommand RemovePersonCommand { get; }
        public ICommand CreateCommand { get; }
        public ICommand CancelCommand { get; }

        public CreateTourRequestViewModel(NavigationWindowTouristViewModel navigationViewModel)
        {
            _navigationViewModel = navigationViewModel;

            // SAFE initialization
            Tourists = new ObservableCollection<TouristInfo>();

            // Inicijalizuj servis sa proper null check
            try
            {
                _tourRequestService = new TourRequestService(new TourRequestRepository());
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error initializing TourRequestService: {ex.Message}");
            }

            // Inicijalizuj dostupne jezike
            AvailableLanguages = new ObservableCollection<string>
            {
                "English",
                "Serbian",
                "Spanish",
                "French",
                "German",
                "Italian",
                "Russian",
                "Chinese",
                "Japanese"
            };

            // Initialize commands with proper null checks
            AddPersonCommand = new RelayCommand(AddPerson, CanAddPerson);
            RemovePersonCommand = new RelayCommand(RemovePerson);
            CreateCommand = new RelayCommand(CreateRequest, CanCreateRequest);
            CancelCommand = new RelayCommand(Cancel);

            // Initialize default values
            StartDate = DateTime.Now.AddDays(7);
            EndDate = DateTime.Now.AddDays(14);
            Language = "English"; // Set default language

            // Subscribe to collection changes
            Tourists.CollectionChanged += (s, e) => CheckTouristCount();

            // Initial check
            CheckTouristCount();
        }

        private void CheckTouristCount()
        {
            if (Tourists.Count < NumberOfPeople)
            {
                TouristValidationMessage = $"Need {NumberOfPeople - Tourists.Count} more tourists";
            }
            else if (Tourists.Count > NumberOfPeople)
            {
                TouristValidationMessage = $"Too many tourists! Remove {Tourists.Count - NumberOfPeople}";
            }
            else
            {
                TouristValidationMessage = "✓ Correct number of tourists";
            }
        }

        private bool CanAddPerson(object parameter)
        {
            return !string.IsNullOrWhiteSpace(FirstName) &&
                   !string.IsNullOrWhiteSpace(LastName) &&
                   int.TryParse(AgeText, out int age) && age > 0 && age < 150 &&
                   Tourists.Count < NumberOfPeople; // Ne dozvoljava više od potrebnog broja
        }

        private void AddPerson(object parameter)
        {
            if (Tourists.Count >= NumberOfPeople)
            {
                MessageBox.Show($"Already have {NumberOfPeople} tourists. Cannot add more.",
                    "Maximum Reached", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (int.TryParse(AgeText, out int age))
            {
                var tourist = new TouristInfo
                {
                    FirstName = FirstName?.Trim() ?? string.Empty,
                    LastName = LastName?.Trim() ?? string.Empty,
                    Age = age,
                    DisplayIndex = Tourists.Count + 1
                };

                Tourists.Add(tourist);

                // Clear input fields
                FirstName = string.Empty;
                LastName = string.Empty;
                AgeText = string.Empty;

                // Update display indices
                UpdateDisplayIndices();
                CheckTouristCount();
            }
        }

        private void RemovePerson(object parameter)
        {
            if (parameter is TouristInfo tourist && Tourists.Contains(tourist))
            {
                Tourists.Remove(tourist);
                UpdateDisplayIndices();
                CheckTouristCount();
            }
        }

        private void UpdateDisplayIndices()
        {
            for (int i = 0; i < Tourists.Count; i++)
            {
                Tourists[i].DisplayIndex = i + 1;
            }
        }

        private bool CanCreateRequest(object parameter)
        {
            return !string.IsNullOrWhiteSpace(City) &&
                   !string.IsNullOrWhiteSpace(State) &&
                   !string.IsNullOrWhiteSpace(Language) &&
                   !string.IsNullOrWhiteSpace(Description) &&
                   StartDate.HasValue &&
                   EndDate.HasValue &&
                   StartDate < EndDate &&
                   NumberOfPeople > 0 &&
                   Tourists.Count == NumberOfPeople; // KLJUČNO: Mora imati tačno broj turista
        }

        private void CreateRequest(object parameter)
        {
            Console.WriteLine("=== CreateRequest STARTED ===");

            try
            {
                Console.WriteLine("Step 1: Checking tourist count validation");
                Console.WriteLine($"Tourists.Count: {Tourists?.Count ?? -1}");
                Console.WriteLine($"NumberOfPeople: {NumberOfPeople}");

                // Proveri validaciju pre kreiranja
                if (Tourists.Count != NumberOfPeople)
                {
                    Console.WriteLine("VALIDATION FAILED - Tourist count mismatch");
                    if (Tourists.Count < NumberOfPeople)
                    {
                        MessageBox.Show($"You need to add {NumberOfPeople - Tourists.Count} more tourists.\nEntered: {Tourists.Count}, Required: {NumberOfPeople}",
                            "Not Enough Tourists", MessageBoxButton.OK, MessageBoxImage.Warning);
                    }
                    else
                    {
                        MessageBox.Show($"You have too many tourists. Please remove {Tourists.Count - NumberOfPeople}.\nEntered: {Tourists.Count}, Required: {NumberOfPeople}",
                            "Too Many Tourists", MessageBoxButton.OK, MessageBoxImage.Warning);
                    }
                    return;
                }

                Console.WriteLine("Step 2: Checking App.CurrentUser");
                if (App.CurrentUser == null)
                {
                    Console.WriteLine("ERROR: App.CurrentUser is null");
                    MessageBox.Show("Korisnik nije prijavljen.", "Greška",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }
                Console.WriteLine($"App.CurrentUser.Id: {App.CurrentUser.Id}");

                Console.WriteLine("Step 3: Checking _tourRequestService");
                if (_tourRequestService == null)
                {
                    Console.WriteLine("ERROR: _tourRequestService is null");
                    MessageBox.Show("Servis nije dostupan.", "Greška",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }
                Console.WriteLine("_tourRequestService is OK");

                // ISPRAVKA za CreateTourRequestViewModel.cs - zameni deo u CreateRequest metodi:

                Console.WriteLine("Step 4: Creating/Finding Location object");
                Location location = null;
                if (!string.IsNullOrWhiteSpace(City) && !string.IsNullOrWhiteSpace(State))
                {
                    // ISPRAVKA: Pokušaj da nađeš postojeću lokaciju ili kreiraj novu
                    var locationRepo = new LocationRepository();
                    var existingLocation = locationRepo.GetAll()
                        .FirstOrDefault(l => l.City.Equals(City.Trim(), StringComparison.OrdinalIgnoreCase) &&
                                           l.Country.Equals(State.Trim(), StringComparison.OrdinalIgnoreCase));

                    if (existingLocation != null)
                    {
                        location = existingLocation;
                        Console.WriteLine($"Found existing location: ID={location.Id}, {location.City}, {location.Country}");
                    }
                    else
                    {
                        // Kreiraj novu lokaciju i sačuvaj je
                        location = new Location
                        {
                            City = City.Trim(),
                            Country = State.Trim()
                        };

                        // ISPRAVKA: Add metoda ne vraća objekat, samo dodaje u repozitorijum
                        locationRepo.Add(location);

                        // Ponovo učitaj lokaciju da dobijaš ID (ako ga repozitorijum postavlja)
                        var savedLocation = locationRepo.GetAll()
                            .FirstOrDefault(l => l.City.Equals(City.Trim(), StringComparison.OrdinalIgnoreCase) &&
                                               l.Country.Equals(State.Trim(), StringComparison.OrdinalIgnoreCase));

                        if (savedLocation != null)
                        {
                            location = savedLocation;
                            Console.WriteLine($"Created and found location: ID={location.Id}, {location.City}, {location.Country}");
                        }
                        else
                        {
                            Console.WriteLine($"Created location without ID: {location.City}, {location.Country}");
                        }
                    }
                }
                else
                {
                    Console.WriteLine("Location is null (City or State empty)");
                }

                Console.WriteLine("Step 5: Creating domain model");
                var domainModel = new TourRequest
                {
                    TouristId = App.CurrentUser.Id,
                    Location = location, // SADA ĆE IMATI PRAVI ID
                    Description = Description?.Trim() ?? string.Empty,
                    Language = Language?.Trim() ?? string.Empty,
                    NumberOfPeople = NumberOfPeople,
                    StartDate = StartDate ?? DateTime.Now,
                    EndDate = EndDate ?? DateTime.Now,
                    Status = TourRequestStatus.Pending,
                    CreatedAt = DateTime.Now
                };
                Console.WriteLine($"Domain model created with LocationId: {domainModel.Location?.Id ?? 0}");

                Console.WriteLine("Step 6: Adding tourist info");
                if (Tourists != null && Tourists.Count > 0)
                {
                    domainModel.PeopleInfo = Tourists.Select(t => new Tourists
                    {
                        FirstName = t?.FirstName ?? string.Empty,
                        LastName = t?.LastName ?? string.Empty,
                        Age = t?.Age ?? 0
                    }).ToList();
                    Console.WriteLine($"Added {domainModel.PeopleInfo.Count} tourists to domain model");
                }
                else
                {
                    domainModel.PeopleInfo = new List<Tourists>();
                    Console.WriteLine("No tourists to add");
                }

                Console.WriteLine("Step 7: Creating repository");
                var repo = new TourRequestRepository();
                Console.WriteLine("Repository created");

                Console.WriteLine("Step 8: Saving request");
                var savedRequest = repo.AddRequest(domainModel);
                Console.WriteLine($"Request saved with ID: {savedRequest.Id}");

                MessageBox.Show("Zahtev za turu je uspešno kreiran!", "Uspeh",
                    MessageBoxButton.OK, MessageBoxImage.Information);

                Console.WriteLine("Step 9: Navigating back");
                _navigationViewModel?.RequestsCommand?.Execute(null);
                Console.WriteLine("=== CreateRequest COMPLETED ===");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"=== EXCEPTION in CreateRequest ===");
                Console.WriteLine($"Message: {ex.Message}");
                Console.WriteLine($"Stack trace: {ex.StackTrace}");

                if (ex.InnerException != null)
                {
                    Console.WriteLine($"Inner exception: {ex.InnerException.Message}");
                }

                MessageBox.Show($"Greška pri kreiranju zahteva: {ex.Message}", "Greška",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Cancel(object parameter)
        {
            // Go back to requests view without saving
            _navigationViewModel?.RequestsCommand?.Execute(null);
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }

    // Helper class for tourist information - ISTA
    public class TouristInfo : INotifyPropertyChanged
    {
        private int _displayIndex;

        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public int Age { get; set; }

        public int DisplayIndex
        {
            get => _displayIndex;
            set
            {
                _displayIndex = value;
                OnPropertyChanged();
            }
        }

        public string FullInfo => $"{FirstName}, {LastName}, {Age}";

        public event PropertyChangedEventHandler PropertyChanged;

        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}