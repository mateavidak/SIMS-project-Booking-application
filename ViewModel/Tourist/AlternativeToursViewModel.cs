using BookingApp.Domain.Models;
using BookingApp.Services;
using BookingApp.Services.DTO;
using BookingApp.ViewModel.Tourist;
using BookingApp.Repositories;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Input;

namespace BookingApp.ViewModel.Tourist
{
    public class AlternativeToursViewModel : BaseViewModel
    {
        private readonly TourReservationViewService _service;
        private readonly Tour _originalTour;
        private readonly Location _location;
        private readonly int _numberOfPeople;
        private readonly TourRepository _tourRepository;
        private readonly NavigationWindowTouristViewModel _navigationViewModel;

        public ObservableCollection<TourDTO> AlternativeTours { get; } = new();

        private TourDTO _selectedAlternativeTour;
        public TourDTO SelectedAlternativeTour
        {
            get => _selectedAlternativeTour;
            set
            {
                _selectedAlternativeTour = value;
                OnPropertyChanged();
            }
        }

        // Properties for no alternatives state
        private bool _hasAlternatives = true;
        public bool HasAlternatives
        {
            get => _hasAlternatives;
            set
            {
                _hasAlternatives = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(NoAlternativesMessage));
            }
        }

        public string NoAlternativesMessage =>
            "Tour is fully booked. No available alternatives for this destination at the moment.";

        public Tour ChosenTour { get; private set; }

        // Commands
        public ICommand BookCommand { get; }
        public ICommand SeeDetailsCommand { get; }
        public ICommand NextImageCommand { get; }
        public ICommand PreviousImageCommand { get; }
        public ICommand BackCommand { get; }
       

        public Action CloseAction { get; set; }
        public Action<bool?> SetDialogResult { get; set; }

        public AlternativeToursViewModel(TourReservationViewService service, Location location, Tour originalTour, int numberOfPeople, NavigationWindowTouristViewModel navigationViewModel = null)
        {
            _service = service;
            _originalTour = originalTour;
            _location = location;
            _numberOfPeople = numberOfPeople;
            _navigationViewModel = navigationViewModel;
            _tourRepository = new TourRepository();

            BookCommand = new RelayCommand(param => Book(param as TourDTO));
            SeeDetailsCommand = new RelayCommand(param => SeeDetails(param as TourDTO));
            NextImageCommand = new RelayCommand(param => NextImage(param as TourDTO));
            PreviousImageCommand = new RelayCommand(param => PreviousImage(param as TourDTO));
            BackCommand = new RelayCommand(_ => GoBack());

            LoadAlternativeTours();
        }

        private void LoadAlternativeTours()
        {
            try
            {
                Console.WriteLine("Loading alternative tours...");

                if (_location == null || _originalTour == null || _service == null)
                {
                    Console.WriteLine("Invalid data for alternative tours");
                    HasAlternatives = false;
                    return;
                }

                var alternativeTours = _service.GetAlternativeTours(_location, _originalTour, _numberOfPeople);
                Console.WriteLine($"Found {alternativeTours?.Count() ?? 0} alternative tours");

                AlternativeTours.Clear();

                if (!alternativeTours.Any())
                {
                    Console.WriteLine("No alternative tours found - tour is fully booked");
                    HasAlternatives = false;
                    // Ne zatvaramo view, samo pokazujemo poruku u UI-ju
                }
                else
                {
                    HasAlternatives = true;
                    foreach (var tour in alternativeTours.Select(t => new TourDTO(t)))
                    {
                        AlternativeTours.Add(tour);
                    }
                    Console.WriteLine($"Added {AlternativeTours.Count} alternative tours to collection");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error loading alternative tours: {ex.Message}");
                HasAlternatives = false;
                MessageBox.Show($"Error loading alternative tours: {ex.Message}", "Error",
                               MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Book(TourDTO tourDto)
        {
            if (tourDto == null) return;

            try
            {
                var selectedTour = _tourRepository.GetAll().FirstOrDefault(t => t.Id == tourDto.Id);

                if (selectedTour == null)
                {
                    MessageBox.Show("Error: Tour not found.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                ChosenTour = selectedTour;

                // Koristi navigation ViewModel ako je dostupan
                if (_navigationViewModel != null)
                {
                    Console.WriteLine($"Navigating to tour reservations for: {tourDto.TourName}");
                    _navigationViewModel.OpenTourReservations(selectedTour, _service);
                }
                else
                {
                    MessageBox.Show($"Booking tour: {tourDto.TourName}", "Info", MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error booking tour: {ex.Message}");
                MessageBox.Show($"Error booking tour: {ex.Message}", "Error",
                               MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void SeeDetails(TourDTO tourDto)
        {
            if (tourDto == null) return;

            try
            {
                var selectedTour = _tourRepository.GetAll().FirstOrDefault(t => t.Id == tourDto.Id);

                if (selectedTour == null)
                {
                    MessageBox.Show("Error: Tour not found.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                // Koristi navigation ViewModel ako je dostupan
                if (_navigationViewModel != null)
                {
                    Console.WriteLine($"Navigating to tour details for: {tourDto.TourName}");
                    _navigationViewModel.OpenTourDetails(selectedTour, _service);
                }
                else
                {
                    MessageBox.Show($"Tour details for: {tourDto.TourName}", "Tour Details", MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error opening tour details: {ex.Message}");
                MessageBox.Show($"Error opening tour details: {ex.Message}", "Error",
                               MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void NextImage(TourDTO tour)
        {
            if (tour == null) return;
            tour.NextImage();
            OnPropertyChanged(nameof(AlternativeTours));
        }

        private void PreviousImage(TourDTO tour)
        {
            if (tour == null) return;
            tour.PreviousImage();
            OnPropertyChanged(nameof(AlternativeTours));
        }

        private void GoBack()
        {
            try
            {
                Console.WriteLine("Going back from alternative tours...");
                if (_navigationViewModel != null)
                {
                    _navigationViewModel.HomeCommand.Execute(null);
                }
                else
                {
                    CloseAction?.Invoke();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error going back: {ex.Message}");
            }
        }
    }
}