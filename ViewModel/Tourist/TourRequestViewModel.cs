using BookingApp.Domain.Models;
using BookingApp.Services.DTO;
using BookingApp.Repositories;
using BookingApp.Services;
using BookingApp.ViewModel.Tourist;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using System.Linq;
using System.Windows;
using System;
using System.Collections.Generic; // Dodato za Service

namespace BookingApp.ViewModel.Tourist
{
    /// <summary>
    /// ViewModel za prikaz jednostavnih i kompleksnih zahteva za ture.
    /// </summary>
    public class TourRequestViewModel : INotifyPropertyChanged
    {
        private readonly NavigationWindowTouristViewModel _navigationViewModel;
        private readonly TourRequestService _simpleRequestService;
        private readonly ComplexTourRequestService _complexRequestService;
        private readonly User _currentUser;

        // Tab Selection Properties
        private bool _isSimpleToursSelected = true;
        private bool _isComplexToursSelected = false;

        public bool IsSimpleToursSelected
        {
            get => _isSimpleToursSelected;
            set
            {
                _isSimpleToursSelected = value;
                _isComplexToursSelected = !value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(IsComplexToursSelected));
            }
        }

        public bool IsComplexToursSelected
        {
            get => _isComplexToursSelected;
            set
            {
                _isComplexToursSelected = value;
                _isSimpleToursSelected = !value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(IsSimpleToursSelected));
            }
        }

        // Collections
        public ObservableCollection<TourRequestDTO> SimpleRequests { get; } = new();
        public ObservableCollection<ComplexTourRequestDTO> ComplexRequests { get; } = new();

        // Commands
        public ICommand SeeDetailsCommand { get; }
        public ICommand CreateNewCommand { get; }
        public ICommand StatisticsCommand { get; }
        public ICommand SeeComplexDetailsCommand { get; }

        public TourRequestViewModel(NavigationWindowTouristViewModel navigationViewModel = null)
        {
            _navigationViewModel = navigationViewModel;
            _currentUser = App.CurrentUser; // Assuming global current user

            // Initialize services
            _simpleRequestService = new TourRequestService(new TourRequestRepository());
            _complexRequestService = new ComplexTourRequestService();

            // Initialize commands
            SeeDetailsCommand = new RelayCommand(param => SeeSimpleRequestDetails(param as TourRequestDTO));
            SeeComplexDetailsCommand = new RelayCommand(param => SeeComplexRequestDetails(param as ComplexTourRequestDTO));
            CreateNewCommand = new RelayCommand(_ => CreateNewRequest());
            StatisticsCommand = new RelayCommand(_ => OpenStatistics());

            LoadData();
        }

        private void LoadData()
        {
            // Prvo pokreni ažuriranje statusa kompleksnih zahteva (pravilo 48h)
            _complexRequestService.UpdateAllRequestStatuses();
            LoadSimpleRequests();
            LoadComplexRequests();
        }

        private void LoadSimpleRequests()
        {
            try
            {
                SimpleRequests.Clear();
                if (_currentUser != null)
                {
                    // Load simple requests for current user
                    var requests = _simpleRequestService.GetAll()
                        .Where(r => r.TouristId == _currentUser.Id)
                        .OrderByDescending(r => r.CreatedAt);

                    foreach (var request in requests)
                    {
                        // DODAJ OVU LINIJU: Učitaj lokaciju ako nije učitana
                        request.LoadLocationFromRepository();
                        SimpleRequests.Add(request);
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error loading simple requests: {ex.Message}");
            }
        }

        private void LoadComplexRequests()
        {
            try
            {
                ComplexRequests.Clear();
                if (_currentUser != null)
                {
                    var requests = _complexRequestService.GetByTourist(_currentUser.Id)
                        .OrderByDescending(r => r.CreatedAt);

                    foreach (var request in requests)
                    {
                        ComplexRequests.Add(request);
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error loading complex requests: {ex.Message}");
            }
        }

        private void SeeSimpleRequestDetails(TourRequestDTO request)
        {
            if (request == null) return;

            try
            {
                // Open simple tour request details view
                MessageBox.Show($"Opening details for simple request: {request.Description}",
                    "Request Details", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error opening simple request details: {ex.Message}");
                MessageBox.Show($"Error opening request details: {ex.Message}",
                    "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void SeeComplexRequestDetails(ComplexTourRequestDTO request)
        {
            if (request == null) return;

            try
            {
                // KLJUČNA IZMENA: Ponovo učitaj zahtev iz servisa/repozitorijuma
                // kako bi se dobili najnoviji statusi delova (TourParts) pre navigacije.
                var updatedRequest = _complexRequestService.GetById(request.Id);

                if (updatedRequest == null)
                {
                    MessageBox.Show("Request details could not be loaded or request no longer exists.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                // Navigate to complex tour request details view
                if (_navigationViewModel != null)
                {
                    _navigationViewModel.OpenComplexTourRequestDetails(updatedRequest);
                }
                else
                {
                    MessageBox.Show($"Opening details for complex request: {updatedRequest.Description}\n" +
                                    $"Status: {updatedRequest.StatusText}\n" +
                                    $"Progress: {updatedRequest.ProgressText}",
                        "Complex Request Details", MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error opening complex request details: {ex.Message}");
                MessageBox.Show($"Error opening request details: {ex.Message}",
                    "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void CreateNewRequest()
        {
            try
            {
                if (IsSimpleToursSelected)
                {
                    // Navigate to simple tour request creation
                    _navigationViewModel?.OpenCreateTourRequest();
                }
                else if (IsComplexToursSelected)
                {
                    // Navigate to complex tour request creation
                    if (_navigationViewModel != null)
                    {
                        _navigationViewModel.OpenCreateComplexTourRequest();
                    }
                    else
                    {
                        MessageBox.Show("Creating new complex tour request...",
                            "Create Complex Request", MessageBoxButton.OK, MessageBoxImage.Information);
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error creating new request: {ex.Message}");
                MessageBox.Show($"Error creating new request: {ex.Message}",
                    "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void OpenStatistics()
        {
            try
            {
                _navigationViewModel?.OpenTourRequestStatistics();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error opening statistics: {ex.Message}");
                MessageBox.Show($"Error opening statistics: {ex.Message}",
                    "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        public void RefreshData()
        {
            LoadData();
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }

}