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
                Console.WriteLine("\n========================================");
                Console.WriteLine("=== CREATE COMPLEX REQUEST STARTED ===");
                Console.WriteLine("========================================\n");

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
                    Console.WriteLine("ERROR: App.CurrentUser is null");
                    MessageBox.Show("User not logged in.", "Error",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                Console.WriteLine($"Tourist ID: {App.CurrentUser.Id}");
                Console.WriteLine($"Description: '{Description}'");
                Console.WriteLine($"Number of parts: {TourParts.Count}");

                // KLJUČNO: Iteriraj kroz delove i ispiši SVE podatke
                for (int i = 0; i < TourParts.Count; i++)
                {
                    var part = TourParts[i];
                    Console.WriteLine($"\n--- Part {i + 1} ---");
                    Console.WriteLine($"  City: '{part.City}'");
                    Console.WriteLine($"  State: '{part.State}'");
                    Console.WriteLine($"  Language: '{part.Language}'");
                    Console.WriteLine($"  Description: '{part.Description}'");
                    Console.WriteLine($"  NumberOfPeople: {part.NumberOfPeople}");
                    Console.WriteLine($"  StartDate: {part.StartDate?.ToString("yyyy-MM-dd HH:mm:ss") ?? "NULL"}");
                    Console.WriteLine($"  EndDate: {part.EndDate?.ToString("yyyy-MM-dd HH:mm:ss") ?? "NULL"}");
                    Console.WriteLine($"  Tourists count: {part.Tourists?.Count ?? 0}");
                }

                // KONVERTUJ U DTO - OVDE PADA!
                Console.WriteLine("\n=== Converting to DTOs ===");

                var tourRequestDtos = new List<TourRequestDTO>();

                for (int i = 0; i < TourParts.Count; i++)
                {
                    try
                    {
                        Console.WriteLine($"\nConverting part {i + 1}...");
                        var dto = TourParts[i].ToTourRequestDTO();
                        tourRequestDtos.Add(dto);
                        Console.WriteLine($"✓ Part {i + 1} converted successfully");
                        Console.WriteLine($"  DTO City: '{dto.City}'");
                        Console.WriteLine($"  DTO Country: '{dto.Country}'");
                        Console.WriteLine($"  DTO LocationId: {dto.LocationId}");
                        Console.WriteLine($"  DTO Language: '{dto.Language}'");
                        Console.WriteLine($"  DTO Description: '{dto.Description}'");
                        Console.WriteLine($"  DTO NumberOfPeople: {dto.NumberOfPeople}");
                        Console.WriteLine($"  DTO StartDate: {dto.StartDate:yyyy-MM-dd HH:mm:ss}");
                        Console.WriteLine($"  DTO EndDate: {dto.EndDate:yyyy-MM-dd HH:mm:ss}");
                    }
                    catch (Exception partEx)
                    {
                        Console.WriteLine($"\n✗ ERROR converting part {i + 1}:");
                        Console.WriteLine($"  Exception Type: {partEx.GetType().Name}");
                        Console.WriteLine($"  Message: {partEx.Message}");
                        Console.WriteLine($"  Stack trace:\n{partEx.StackTrace}");

                        if (partEx.InnerException != null)
                        {
                            Console.WriteLine($"\n  Inner Exception:");
                            Console.WriteLine($"    Type: {partEx.InnerException.GetType().Name}");
                            Console.WriteLine($"    Message: {partEx.InnerException.Message}");
                        }

                        throw;
                    }
                }

                Console.WriteLine("\n=== Creating ComplexTourRequestDTO ===");
                var requestDto = new ComplexTourRequestDTO
                {
                    TouristId = App.CurrentUser.Id,
                    Description = Description?.Trim() ?? string.Empty,
                    Status = ComplexTourRequestStatus.Pending,
                    CreatedAt = DateTime.Now,
                    TourRequests = tourRequestDtos
                };

                Console.WriteLine($"ComplexTourRequestDTO created:");
                Console.WriteLine($"  TouristId: {requestDto.TouristId}");
                Console.WriteLine($"  Description: '{requestDto.Description}'");
                Console.WriteLine($"  Status: {requestDto.Status}");
                Console.WriteLine($"  TourRequests count: {requestDto.TourRequests.Count}");

                Console.WriteLine("\n=== Calling service.Create ===");
                var savedRequest = _service.Create(requestDto);

                Console.WriteLine($"\n✓✓✓ SUCCESS! Created complex request ID: {savedRequest.Id} ✓✓✓");
                Console.WriteLine("========================================\n");

                MessageBox.Show("Complex tour request created successfully!", "Success",
                    MessageBoxButton.OK, MessageBoxImage.Information);

                _navigationViewModel?.RequestsCommand?.Execute(null);
            }
            catch (FormatException fex)
            {
                Console.WriteLine("\n========================================");
                Console.WriteLine("=== FORMAT EXCEPTION ===");
                Console.WriteLine("========================================");
                Console.WriteLine($"Message: {fex.Message}");
                Console.WriteLine($"Stack trace:\n{fex.StackTrace}");

                if (fex.InnerException != null)
                {
                    Console.WriteLine($"\nInner Exception:");
                    Console.WriteLine($"  Type: {fex.InnerException.GetType().Name}");
                    Console.WriteLine($"  Message: {fex.InnerException.Message}");
                    Console.WriteLine($"  Stack: {fex.InnerException.StackTrace}");
                }

                Console.WriteLine("========================================\n");

                MessageBox.Show($"Format error: {fex.Message}\n\nCheck Output window (View → Output) for details.", "Format Error",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
            catch (Exception ex)
            {
                Console.WriteLine("\n========================================");
                Console.WriteLine("=== GENERAL EXCEPTION ===");
                Console.WriteLine("========================================");
                Console.WriteLine($"Exception Type: {ex.GetType().Name}");
                Console.WriteLine($"Message: {ex.Message}");
                Console.WriteLine($"Stack trace:\n{ex.StackTrace}");

                if (ex.InnerException != null)
                {
                    Console.WriteLine($"\nInner Exception:");
                    Console.WriteLine($"  Type: {ex.InnerException.GetType().Name}");
                    Console.WriteLine($"  Message: {ex.InnerException.Message}");
                    Console.WriteLine($"  Stack: {ex.InnerException.StackTrace}");
                }

                Console.WriteLine("========================================\n");

                MessageBox.Show($"Error: {ex.Message}\n\nCheck Output window (View → Output) for details.", "Error",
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

    // KLASA ComplexTourPartViewModel - UI helper za unos dela kompleksne ture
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
                   Tourists.Count < NumberOfPeople;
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
                   Tourists.Count == NumberOfPeople;
        }

        // KLJUČNA METODA: Konvertuje unos u TourRequestDTO
        public TourRequestDTO ToTourRequestDTO()
        {
            Console.WriteLine($"\n=== ToTourRequestDTO START ===");
            Console.WriteLine($"City: '{City}'");
            Console.WriteLine($"State: '{State}'");
            Console.WriteLine($"Language: '{Language}'");
            Console.WriteLine($"Description: '{Description}'");
            Console.WriteLine($"NumberOfPeople: {NumberOfPeople}");
            Console.WriteLine($"StartDate: {StartDate?.ToString("yyyy-MM-dd HH:mm:ss") ?? "NULL"}");
            Console.WriteLine($"EndDate: {EndDate?.ToString("yyyy-MM-dd HH:mm:ss") ?? "NULL"}");

            try
            {
                // Kreiraj/nađi lokaciju
                Location location = null;
                if (!string.IsNullOrWhiteSpace(City) && !string.IsNullOrWhiteSpace(State))
                {
                    Console.WriteLine("Searching for location...");
                    try
                    {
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
                            Console.WriteLine("Creating new location...");
                            location = new Location
                            {
                                City = City.Trim(),
                                Country = State.Trim()
                            };
                            locationRepo.Add(location);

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
                                Console.WriteLine($"Location created but ID not assigned, using temp");
                            }
                        }
                    }
                    catch (Exception locEx)
                    {
                        Console.WriteLine($"ERROR with location repository: {locEx.Message}");
                        location = new Location
                        {
                            City = City.Trim(),
                            Country = State.Trim(),
                            Id = 0
                        };
                    }
                }

                Console.WriteLine("Creating TourRequestDTO...");
                var dto = new TourRequestDTO
                {
                    Location = location,
                    LocationId = location?.Id ?? 0,
                    City = City?.Trim() ?? string.Empty,
                    Country = State?.Trim() ?? string.Empty,
                    Language = Language?.Trim() ?? string.Empty,
                    Description = Description?.Trim() ?? string.Empty,
                    NumberOfPeople = NumberOfPeople,
                    StartDate = StartDate ?? DateTime.Now,
                    EndDate = EndDate ?? DateTime.Now,
                    Status = TourRequestStatus.Pending,
                    CreatedAt = DateTime.Now
                };

                Console.WriteLine($"TourRequestDTO created successfully:");
                Console.WriteLine($"  LocationId: {dto.LocationId}");
                Console.WriteLine($"  City: '{dto.City}'");
                Console.WriteLine($"  Country: '{dto.Country}'");
                Console.WriteLine("=== ToTourRequestDTO END ===\n");

                return dto;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"\n✗✗✗ EXCEPTION in ToTourRequestDTO ✗✗✗");
                Console.WriteLine($"Type: {ex.GetType().Name}");
                Console.WriteLine($"Message: {ex.Message}");
                Console.WriteLine($"Stack: {ex.StackTrace}");
                throw;
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}