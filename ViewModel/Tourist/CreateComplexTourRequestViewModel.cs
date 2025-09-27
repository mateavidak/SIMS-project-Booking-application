using BookingApp.Domain.Models;
using BookingApp.Repositories;
using BookingApp.Services;
using BookingApp.Services.DTO;
using BookingApp.ViewModel.Tourist;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Input;
using BookingApp.ViewModel;

namespace BookingApp.ViewModel.Tourist
{
    public class CreateComplexTourRequestViewModel : INotifyPropertyChanged
    {
        private readonly NavigationWindowTouristViewModel _navigationViewModel;
        private readonly ComplexTourRequestService _service;
        private string _description = string.Empty;

        public string Description
        {
            get => _description;
            set
            {
                _description = value ?? string.Empty;
                OnPropertyChanged();
            }
        }

        public ObservableCollection<ComplexTourPartViewModel> TourParts { get; set; }

        // Dodaj dostupne jezike
        public ObservableCollection<string> AvailableLanguages { get; }

        // Commands
        public ICommand AddTourPartCommand { get; }
        public ICommand RemoveTourPartCommand { get; }
        public ICommand CreateRequestCommand { get; }
        public ICommand CancelCommand { get; }

        public CreateComplexTourRequestViewModel(NavigationWindowTouristViewModel navigationViewModel)
        {
            _navigationViewModel = navigationViewModel;
            _service = new ComplexTourRequestService();

            TourParts = new ObservableCollection<ComplexTourPartViewModel>();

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

            // Initialize commands
            AddTourPartCommand = new RelayCommand(_ => AddTourPart());
            RemoveTourPartCommand = new RelayCommand(RemoveTourPart);
            CreateRequestCommand = new RelayCommand(_ => CreateRequest(), _ => CanCreateRequest());
            CancelCommand = new RelayCommand(_ => Cancel());

            // Add initial part
            AddTourPart();
        }

        private void AddTourPart()
        {
            var part = new ComplexTourPartViewModel(AvailableLanguages)
            {
                PartNumber = TourParts.Count + 1
            };
            TourParts.Add(part);
            UpdatePartNumbers();
        }

        private void RemoveTourPart(object parameter)
        {
            if (parameter is ComplexTourPartViewModel part && TourParts.Contains(part) && TourParts.Count > 1)
            {
                TourParts.Remove(part);
                UpdatePartNumbers();
            }
        }

        private void UpdatePartNumbers()
        {
            for (int i = 0; i < TourParts.Count; i++)
            {
                TourParts[i].PartNumber = i + 1;
            }
        }

        private bool CanCreateRequest()
        {
            return !string.IsNullOrWhiteSpace(Description) &&
                   TourParts.Count > 0 &&
                   TourParts.All(p => p.IsValid());
        }

        private void CreateRequest()
        {
            try
            {
                // Proveri validaciju pre kreiranja
                var invalidParts = TourParts.Where(p => !p.IsValid()).ToList();
                if (invalidParts.Any())
                {
                    var errorMessages = new List<string>();

                    for (int i = 0; i < invalidParts.Count; i++)
                    {
                        var part = invalidParts[i];
                        var partNumber = part.PartNumber;

                        if (string.IsNullOrWhiteSpace(part.City))
                            errorMessages.Add($"Part {partNumber}: City is required");
                        if (string.IsNullOrWhiteSpace(part.State))
                            errorMessages.Add($"Part {partNumber}: State is required");
                        if (string.IsNullOrWhiteSpace(part.Language))
                            errorMessages.Add($"Part {partNumber}: Language is required");
                        if (string.IsNullOrWhiteSpace(part.Description))
                            errorMessages.Add($"Part {partNumber}: Description is required");
                        if (part.NumberOfPeople <= 0)
                            errorMessages.Add($"Part {partNumber}: Number of people must be greater than 0");
                        if (!part.StartDate.HasValue)
                            errorMessages.Add($"Part {partNumber}: Start date is required");
                        if (!part.EndDate.HasValue)
                            errorMessages.Add($"Part {partNumber}: End date is required");
                        if (part.StartDate.HasValue && part.EndDate.HasValue && part.StartDate > part.EndDate)
                            errorMessages.Add($"Part {partNumber}: Start date must be before end date");

                        // KLJUČNO: Validacija turista
                        if (part.Tourists.Count != part.NumberOfPeople)
                        {
                            if (part.Tourists.Count < part.NumberOfPeople)
                            {
                                errorMessages.Add($"Part {partNumber}: Need {part.NumberOfPeople - part.Tourists.Count} more tourists (entered {part.Tourists.Count}, required {part.NumberOfPeople})");
                            }
                            else
                            {
                                errorMessages.Add($"Part {partNumber}: Too many tourists (entered {part.Tourists.Count}, required {part.NumberOfPeople})");
                            }
                        }
                    }

                    string fullErrorMessage = "Please fix the following issues:\n\n" + string.Join("\n", errorMessages);
                    MessageBox.Show(fullErrorMessage, "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                if (App.CurrentUser == null)
                {
                    MessageBox.Show("User not logged in.", "Error",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                var requestDto = new ComplexTourRequestDTO
                {
                    TouristId = App.CurrentUser.Id,
                    Description = Description?.Trim() ?? string.Empty,
                    Status = ComplexTourRequestStatus.Pending,
                    CreatedAt = DateTime.Now,
                    TourParts = TourParts.Select(p => p.ToDTO()).ToList()
                };

                var savedRequest = _service.Create(requestDto);

                MessageBox.Show("Complex tour request created successfully!", "Success",
                    MessageBoxButton.OK, MessageBoxImage.Information);

                _navigationViewModel?.RequestsCommand?.Execute(null);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error creating complex tour request: {ex.Message}");
                MessageBox.Show($"Error creating request: {ex.Message}", "Error",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Cancel()
        {
            _navigationViewModel?.RequestsCommand?.Execute(null);
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }

    // KLASA ComplexTourPartViewModel - DODAJ U ISTI FAJL
    public class ComplexTourPartViewModel : INotifyPropertyChanged
    {
        private int _partNumber;
        private string _city = string.Empty;
        private string _state = string.Empty;
        private string _language = string.Empty;
        private int _numberOfPeople = 1;
        private DateTime? _startDate;
        private DateTime? _endDate;
        private string _description = string.Empty;

        // Lista jezika za svaki deo
        public ObservableCollection<string> AvailableLanguages { get; }

        // Informacije o turistima
        public ObservableCollection<TouristInfo> Tourists { get; set; }

        // Polja za dodavanje turista
        private string _firstName = string.Empty;
        private string _lastName = string.Empty;
        private string _ageText = string.Empty;

        public int PartNumber
        {
            get => _partNumber;
            set
            {
                _partNumber = value;
                OnPropertyChanged();
            }
        }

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

        public int NumberOfPeople
        {
            get => _numberOfPeople;
            set
            {
                _numberOfPeople = value;
                OnPropertyChanged();
                // Validiraj kad se promeni broj ljudi
                CheckTouristCount();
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

        public string Description
        {
            get => _description;
            set
            {
                _description = value ?? string.Empty;
                OnPropertyChanged();
            }
        }

        // Turistička polja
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

        // Status validacije turista
        private string _touristValidationMessage = string.Empty;
        public string TouristValidationMessage
        {
            get => _touristValidationMessage;
            set
            {
                _touristValidationMessage = value;
                OnPropertyChanged();
            }
        }

        // Commands za turiste
        public ICommand AddPersonCommand { get; }
        public ICommand RemovePersonCommand { get; }

        public ComplexTourPartViewModel(ObservableCollection<string> availableLanguages)
        {
            AvailableLanguages = availableLanguages;
            Tourists = new ObservableCollection<TouristInfo>();

            StartDate = DateTime.Now.AddDays(7);
            EndDate = DateTime.Now.AddDays(8);
            Language = "English"; // Default language

            // Initialize commands
            AddPersonCommand = new RelayCommand(_ => AddPerson(), _ => CanAddPerson());
            RemovePersonCommand = new RelayCommand(RemovePerson);

            // Subscribe to collection changes
            Tourists.CollectionChanged += (s, e) => CheckTouristCount();

            // Initial check
            CheckTouristCount();
        }

        private bool CanAddPerson()
        {
            return !string.IsNullOrWhiteSpace(FirstName) &&
                   !string.IsNullOrWhiteSpace(LastName) &&
                   int.TryParse(AgeText, out int age) && age > 0 && age < 150 &&
                   Tourists.Count < NumberOfPeople; // Ne dozvoljava više od potrebnog broja
        }

        private void AddPerson()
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

        public bool IsValid()
        {
            return !string.IsNullOrWhiteSpace(City) &&
                   !string.IsNullOrWhiteSpace(State) &&
                   !string.IsNullOrWhiteSpace(Language) &&
                   !string.IsNullOrWhiteSpace(Description) &&
                   NumberOfPeople > 0 &&
                   StartDate.HasValue &&
                   EndDate.HasValue &&
                   StartDate <= EndDate &&
                   Tourists.Count == NumberOfPeople; // KLJUČNO: Mora imati tačno broj turista
        }

        public ComplexTourPartDTO ToDTO()
        {
            Console.WriteLine($"=== ComplexTourPartViewModel ToDTO ===");
            Console.WriteLine($"City: '{City}', State: '{State}'");

            // ISPRAVKA: Kreiraj Location objekat sa ID-jem ako je potrebno
            Location location = null;
            if (!string.IsNullOrWhiteSpace(City) && !string.IsNullOrWhiteSpace(State))
            {
                try
                {
                    // Pokušaj da nađeš postojeću lokaciju
                    var locationRepo = new LocationRepository();
                    var existingLocation = locationRepo.GetAll()
                        .FirstOrDefault(l => l.City.Equals(City.Trim(), StringComparison.OrdinalIgnoreCase) &&
                                       l.Country.Equals(State.Trim(), StringComparison.OrdinalIgnoreCase));

                    if (existingLocation != null)
                    {
                        location = existingLocation;
                        Console.WriteLine($"Found existing location: ID={location.Id}");
                    }
                    else
                    {
                        // Kreiraj novu lokaciju
                        location = new Location
                        {
                            City = City.Trim(),
                            Country = State.Trim()
                        };

                        // ISPRAVKA: Add metoda ne vraća objekat
                        locationRepo.Add(location);

                        // Ponovo učitaj lokaciju da dobijaš ID
                        var savedLocation = locationRepo.GetAll()
                            .FirstOrDefault(l => l.City.Equals(City.Trim(), StringComparison.OrdinalIgnoreCase) &&
                                           l.Country.Equals(State.Trim(), StringComparison.OrdinalIgnoreCase));

                        if (savedLocation != null)
                        {
                            location = savedLocation;
                            Console.WriteLine($"Created and found location: ID={location.Id}");
                        }
                        else
                        {
                            Console.WriteLine($"Location created but ID not assigned");
                        }
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error with location repository: {ex.Message}");
                    // Fallback - kreiraj lokaciju bez ID-ja
                    location = new Location
                    {
                        City = City.Trim(),
                        Country = State.Trim(),
                        Id = 0
                    };
                }
            }

            var dto = new ComplexTourPartDTO
            {
                City = City?.Trim() ?? string.Empty,
                Country = State?.Trim() ?? string.Empty,
                LocationId = location?.Id ?? 0,
                Location = location,
                Language = Language?.Trim() ?? string.Empty,
                Description = Description?.Trim() ?? string.Empty,
                NumberOfPeople = NumberOfPeople,
                StartDate = StartDate ?? DateTime.Now,
                EndDate = EndDate ?? DateTime.Now,
                Status = ComplexTourRequestStatus.Pending,
                PeopleInfo = Tourists?.Select(t => new TouristDTO
                {
                    FirstName = t.FirstName,
                    LastName = t.LastName,
                    Age = t.Age
                }).ToList() ?? new List<TouristDTO>()
            };

            Console.WriteLine($"DTO created: City='{dto.City}', Country='{dto.Country}', LocationId={dto.LocationId}");
            return dto;
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}