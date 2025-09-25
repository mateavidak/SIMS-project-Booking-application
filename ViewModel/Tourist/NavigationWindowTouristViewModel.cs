using BookingApp.Domain.Models;
using BookingApp.Services;
using BookingApp.View;
using BookingApp.View.Tourist;
using BookingApp.ViewModel; // Za RelayCommand
using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace BookingApp.ViewModel.Tourist
{
    public class NavigationWindowTouristViewModel : INotifyPropertyChanged
    {
        private readonly User _currentUser;
        private UserControl _currentView;

        public User CurrentUser => _currentUser;

        public UserControl CurrentView
        {
            get => _currentView;
            set
            {
                _currentView = value;
                OnPropertyChanged();
            }
        }

        // Commands
        public ICommand HomeCommand { get; }
        public ICommand ReservationsCommand { get; }
        public ICommand RequestsCommand { get; }
        public ICommand NotificationsCommand { get; }
        public ICommand WizardCommand { get; }
        public ICommand HelpCommand { get; }
        public ICommand ShortcutsCommand { get; }
        public ICommand LogoutCommand { get; }

        public NavigationWindowTouristViewModel(User currentUser)
        {
            _currentUser = currentUser;

            // Initialize commands
            HomeCommand = new RelayCommand(_ => OpenHome());
            ReservationsCommand = new RelayCommand(_ => OpenReservations());
            RequestsCommand = new RelayCommand(_ => OpenRequests());
            NotificationsCommand = new RelayCommand(_ => OpenNotifications());
            WizardCommand = new RelayCommand(_ => OpenWizard());
            HelpCommand = new RelayCommand(_ => OpenHelp());
            ShortcutsCommand = new RelayCommand(_ => ShowShortcuts());
            LogoutCommand = new RelayCommand(_ => Logout());

            // Load home view by default
            OpenHome();
        }

        private void OpenHome()
        {
            CurrentView = new TourSearchView(_currentUser, this);
        }

     
        public void OpenReservations()
        {
            Console.WriteLine("OpenReservations called");
            CurrentView = new MyTours(this);
            Console.WriteLine("MyTours view set as CurrentView");
        }

        // Dodaj novu metodu za otvaranje TourReservations-a
        public void OpenTourReservations(Tour tour, TourReservationViewService service)
        {
            CurrentView = new TourReservations(tour, service, this);
        }

        public void ShowAlternativeTours(TourReservationViewService service, Location location, Tour originalTour, int numberOfPeople)
        {
            Console.WriteLine("ShowAlternativeTours called");
            CurrentView = new AlternativeTours(service, location, originalTour, numberOfPeople, this); // Dodao 'this'
        }

        private void OpenRequests()
        {
            CurrentView = new TourRequestView(this);
        }

        // Nova metoda za otvaranje Create Tour Request view-a
        public void OpenCreateTourRequest()
        {
            CurrentView = new CreateTourRequestView(this);
        }

        // Nova metoda za otvaranje TourReview view-a
        public void OpenTourReview(TourReservation reservation)
        {
            Console.WriteLine($"OpenTourReview called for reservation: {reservation?.TourReservationId ?? 0}");
            try
            {
                CurrentView = new TourReviewView(reservation, this);
                Console.WriteLine("TourReviewView opened successfully");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error opening TourReviewView: {ex.Message}");
                MessageBox.Show($"Error opening review page: {ex.Message}", "Error",
                               MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void OpenNotifications()
        {
            // Kada dodaš NotificationsView kao UserControl, ovde ćeš staviti:
            // CurrentView = new TourNotificationsView(_currentUser);

            MessageBox.Show("Opening Notifications View", "Navigation", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void OpenWizard()
        {
            MessageBox.Show("Opening Wizard View", "Wizard", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void OpenHelp()
        {
            MessageBox.Show("Opening Help View", "Help", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void ShowShortcuts()
        {
            MessageBox.Show("Keyboard Shortcuts:\n\n" +
                          "Ctrl+H - Home\n" +
                          "Ctrl+R - Reservations\n" +
                          "Ctrl+Q - Requests\n" +
                          "Ctrl+N - Notifications\n" +
                          "F1 - Help\n" +
                          "Ctrl+W - Wizard\n" +
                          "Alt+F4 - Exit",
                          "Shortcuts", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void Logout()
        {
            MessageBoxResult result = MessageBox.Show("Are you sure you want to log out?",
                                                     "Log Out",
                                                     MessageBoxButton.YesNo,
                                                     MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                App.CurrentUser = null;
                var signIn = new SignInForm();
                signIn.Show();

                // Zatvori navigation window
                foreach (Window window in Application.Current.Windows)
                {
                    if (window is NavigationWindow)
                    {
                        window.Close();
                        break;
                    }
                }
            }
        }

        public void OpenTourDetails(Tour tour, TourReservationViewService reservationService)
        {
            CurrentView = new SeeTourDetails(tour, this, reservationService);
        }



        public void OpenTourTracking(Tour tour)
        {
            try
            {
                Console.WriteLine($"OpenTourTracking called for tour: {tour?.Name ?? "null"}");
                CurrentView = new TourTrackingView(tour, this);
                Console.WriteLine("TourTrackingView opened successfully");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error opening TourTrackingView: {ex.Message}");
                MessageBox.Show($"Error opening tour tracking: {ex.Message}", "Error",
                               MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        public void OpenTourRequestStatistics()
        {
            try
            {
                Console.WriteLine("OpenTourRequestStatistics called");
                CurrentView = new TourRequestStatisticsView(this);
                Console.WriteLine("TourRequestStatisticsView opened successfully");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error opening TourRequestStatisticsView: {ex.Message}");
                MessageBox.Show($"Error opening statistics: {ex.Message}", "Error",
                               MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }


        public event PropertyChangedEventHandler PropertyChanged;

        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}