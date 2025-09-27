using BookingApp.Domain.Models;
using BookingApp.Services;
using BookingApp.Services.DTO;
using BookingApp.View;
using BookingApp.View.Tourist;
using BookingApp.ViewModel; // Za RelayCommand
using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using BookingApp.View.Tourist.Wizard;
using BookingApp.View.Tourist.Help;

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
            WizardCommand = new RelayCommand(_ => OpenWizardStart());
            HelpCommand = new RelayCommand(_ => OpenHelp());
            ShortcutsCommand = new RelayCommand(_ => ShowShortcuts());
            LogoutCommand = new RelayCommand(_ => Logout());

            // FIX: Učitaj Wizard View umesto Home View po default-u
            OpenWizardStart();
        }

        public void OpenHome()
        {
            CurrentView = new TourSearchView(_currentUser, this);
        }

        // Promenjeno iz private u public da bi se moglo zvati iz konstruktora.
        public void OpenWizardStart()
        {
            CurrentView = new TourWizardStartView(this);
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

        public void OpenRequests()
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
            CurrentView = new TourNotificationsView(this);
        }

        private void OpenHelp()
        {
            string helpText = GetHelpTextForCurrentView();

            if (!string.IsNullOrEmpty(helpText) && CurrentView != null)
            {
                // Open the modal Help Window, passing the current view name and the help text
                var helpWindow = new HelpWindow(CurrentView.GetType().Name, helpText);
                helpWindow.ShowDialog();
            }
            else
            {
                MessageBox.Show("No active page or help content found for the current page.", "Help Not Available", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }



        private string GetHelpTextForCurrentView()
        {
            if (CurrentView == null) return "No active view is currently loaded. Please select a page from the side menu.";

            // Get the name of the current UserControl
            string viewName = CurrentView.GetType().Name;

            switch (viewName)
            {
                case nameof(TourSearchView):
                    return "\n\n" +
                           "This screen allows you to find available tours. Use the search parameters (Location, Duration, Language, Number of Guests) to filter the list. " +
                           "Click 'Search' to view results. You can click on any tour in the list to view its details and reserve it.";

                case nameof(MyTours):
                    return "\n\n" +
                           "Here you can manage your reserved tours. The list includes upcoming, active, and past tours. " +
                           "For completed tours, you can click the **'Review'** button to submit your feedback for the tour and the guide (available for 5 days after completion). " +
                           "Use the filters at the top to quickly navigate through different reservation statuses.";

                case nameof(TourRequestView):
                    return "\n\n" +
                           "This page is dedicated to custom tour requests, including **Simple** and **Complex** requests. " +
                           "Click **'Create New Request'** to define a new tour based on your specific needs (location, date range, language, etc.). " +
                           "You can track the status of your requests ('Pending', 'Accepted', 'Invalid') and view detailed information, including proposals from guides, by clicking on a request. " +
                           "The **'Statistics'** option provides an overview of your request history.";

                case nameof(TourNotificationsView):
                    return "\n\n" +
                           "This screen lists all important updates and alerts related to your reservations and requests. " +
                           "Notifications include status changes for tour requests (accepted/invalid), new tour suggestions based on your invalid requests, and other system messages. " +
                           "The notifications are crucial for tracking guide's response to your custom tours.";

                case "AlternativeTours": // Use hardcoded string if it's not a direct class name in 'nameof'
                    return ":\n\n" +
                           "Since the tour you selected was full, this page offers alternative tours available on the same or a nearby location. " +
                           "Review the list, and if you find a suitable option, click to reserve it. You may need to adjust the number of guests.";

                case "TourReservations":
                    return "\n\n" +
                           "This detail view shows all reservations made for a specific tour date. This is typically viewed after selecting a tour from your main 'My Reservations' list.";

                case "SeeTourDetails":
                    return "\n\n" +
                           "View comprehensive information about the selected tour, including key checkpoints, duration, language, and the maximum number of guests. " +
                           "You can make a **reservation** from this page if there are available spots. The page also shows the current number of free spots.";

                case "TourReviewView":
                    return "\n\n" +
                           "Use this form to rate the tour and the guide after your reservation is complete. Your feedback helps improve the service. " +
                           "You must provide a score (1-5) for Guide Knowledge, Guide Language, and Tour Interest. You can also add comments and upload images.";

                case "TourTrackingView":
                    return "\n\n" +
                           "This view allows you to follow the live progress of an active tour you have reserved. " +
                           "You can see which **Key Point** the guide has currently reached. This is especially useful if you are joining the tour late or need to know the current location.";

                case "CreateTourRequestView":
                    return "\n\n" +
                           "Fill out the form with your desired tour criteria (Location, Language, Description, number of people, and preferred date range). " +
                           "A simple request is for a single tour. Once submitted, guides will receive a notification and may propose a tour date.";

                case "CreateComplexTourRequestView":
                    return "\n\n" +
                           "Use this option to plan a trip that consists of **multiple sequential tours** in different locations or covering different themes. " +
                           "You need to specify details for *each part* of the complex tour. All parts must be accepted by guides for the complex request to be fulfilled.";

                case "ComplexTourRequestDetailsView":
                    return "\n\n" +
                           "View the breakdown of a complex tour request, showing the status (Pending/Accepted) and proposed dates for each individual tour segment. " +
                           "This is where you monitor the progress of guides accepting different parts of your requested itinerary.";

                case "TourRequestStatisticsView":
                    return "\n\n" +
                           "This dashboard provides an overview of your simple tour request history. You can see the acceptance rate (Accepted vs. Invalid), and statistics based on requested Language and Location.";

                case nameof(TourWizardStartView):
                    return "\n\n" +
                           "This is the introductory screen for the Tour Wizard. Use the numbered buttons to learn about the application's key functionalities in an interactive, step-by-step manner. " +
                           "It's highly recommended for new users!";

                // Add more views as needed
                default:
                    return $"**Contextual help for {viewName} is not yet implemented.**\nPlease check the Shortcuts menu (Ctrl+S) for general hotkeys or contact support.";
            }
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


        public void OpenComplexTourRequestDetails(ComplexTourRequestDTO complexRequest)
        {
            try
            {
                if (complexRequest == null)
                {
                    MessageBox.Show("Request data is not available.", "Error",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                var detailsView = new ComplexTourRequestDetailsView(complexRequest, this);
                CurrentView = detailsView;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error opening complex tour request details: {ex.Message}");
                MessageBox.Show($"Error opening details: {ex.Message}", "Error",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }



        // Nova metoda za kreiranje kompleksne ture
        public void OpenCreateComplexTourRequest()
        {
            try
            {
                Console.WriteLine("OpenCreateComplexTourRequest called");
                CurrentView = new CreateComplexTourRequestView(this);
                Console.WriteLine("CreateComplexTourRequestView opened successfully");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error opening CreateComplexTourRequestView: {ex.Message}");
                MessageBox.Show($"Error opening create complex request: {ex.Message}", "Error",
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