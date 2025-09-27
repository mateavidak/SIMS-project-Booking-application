using BookingApp.Domain.Models;
using BookingApp.Services.DTO;
using BookingApp.Repositories;
using BookingApp.Services;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using BookingApp.ViewModel;
using System.IO;
using System.Linq;
using System;

namespace BookingApp.ViewModel.Tourist
{
    public class TourNotificationsViewModel : INotifyPropertyChanged
    {
        private readonly User _currentUser;
        private readonly NavigationWindowTouristViewModel _navigationViewModel;
        private readonly TourReservationViewService _reservationService;
        private const string NotificationsFilePath = "../../../Resources/Data/tour_notifications.csv";

        public ObservableCollection<TourNotificationDTO> Notifications { get; } = new();

        private TourNotificationDTO _selectedNotification;
        public TourNotificationDTO SelectedNotification
        {
            get => _selectedNotification;
            set
            {
                _selectedNotification = value;
                OnPropertyChanged();
            }
        }

        private bool _isDetailViewOpen;
        public bool IsDetailViewOpen
        {
            get => _isDetailViewOpen;
            set
            {
                _isDetailViewOpen = value;
                OnPropertyChanged();
            }
        }

        // Commands
        public ICommand ViewNotificationCommand { get; }
        public ICommand DeleteNotificationCommand { get; }
        public ICommand BackToListCommand { get; }
        public ICommand NextImageCommand { get; }
        public ICommand PreviousImageCommand { get; }
        public ICommand BookTourCommand { get; }
        public ICommand RefreshNotificationsCommand { get; }

        public TourNotificationsViewModel(User currentUser, NavigationWindowTouristViewModel navigationViewModel)
        {
            _currentUser = currentUser;
            _navigationViewModel = navigationViewModel;
            _reservationService = new TourReservationViewService(
                new TourReservationRepository(),
                new TourStartTimeRepository(),
                new TourRepository()
            );

            // Initialize commands
            ViewNotificationCommand = new RelayCommand(param => ViewNotification(param as TourNotificationDTO));
            DeleteNotificationCommand = new RelayCommand(param => DeleteNotification(param as TourNotificationDTO));
            BackToListCommand = new RelayCommand(_ => BackToList());
            NextImageCommand = new RelayCommand(param => NextImage(param as TourNotificationDTO));
            PreviousImageCommand = new RelayCommand(param => PreviousImage(param as TourNotificationDTO));
            BookTourCommand = new RelayCommand(_ => BookTour());
            RefreshNotificationsCommand = new RelayCommand(_ => RefreshAllNotifications());

            LoadNotifications();
        }

        private void RefreshAllNotifications()
        {
            try
            {
                Console.WriteLine("Refreshing all notifications...");

                // Pokreni skeniranje svih tura za notifikacije
                TourNotificationHelper.CheckAllExistingTours();

                // Ponovo učitaj notifikacije da pokažeš nove
                LoadNotifications();

                System.Windows.MessageBox.Show(
                    $"Notifications refreshed! You now have {Notifications.Count} notifications.\n\n" +
                    "The system has scanned all existing tours and created notifications for those matching your requests.",
                    "Notifications Refreshed",
                    System.Windows.MessageBoxButton.OK,
                    System.Windows.MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error refreshing notifications: {ex.Message}");
                System.Windows.MessageBox.Show(
                    $"Error refreshing notifications:\n{ex.Message}",
                    "Error",
                    System.Windows.MessageBoxButton.OK,
                    System.Windows.MessageBoxImage.Error);
            }
        }

        private void LoadNotifications()
        {
            Notifications.Clear();

            try
            {
                Console.WriteLine($"Loading notifications for user ID: {_currentUser.Id}");

                if (!File.Exists(NotificationsFilePath))
                {
                    Console.WriteLine("No notifications file found");
                    return;
                }

                var lines = File.ReadAllLines(NotificationsFilePath);
                if (lines.Length == 0)
                {
                    Console.WriteLine("Notifications file is empty");
                    return;
                }

                var tourRepo = new TourRepository();

                foreach (var line in lines)
                {
                    if (string.IsNullOrWhiteSpace(line)) continue;

                    var parts = line.Split('|');
                    if (parts.Length < 7) continue;

                    try
                    {
                        var notificationId = int.Parse(parts[0]);
                        var touristId = int.Parse(parts[1]);
                        var tourId = int.Parse(parts[2]);
                        var title = parts[3];
                        var message = parts[4];
                        var dateCreated = DateTime.Parse(parts[5]);
                        var isRead = bool.Parse(parts[6]);

                        // Only load notifications for current user
                        if (touristId != _currentUser.Id) continue;

                        // Load actual tour from repository
                        var tour = tourRepo.GetById(tourId);
                        if (tour == null)
                        {
                            Console.WriteLine($"Tour with ID {tourId} not found");
                            continue;
                        }

                        var notification = new TourNotification
                        {
                            NotificationId = notificationId,
                            TouristId = touristId,
                            TourId = tourId,
                            Title = title,
                            Message = message,
                            DateCreated = dateCreated,
                            IsRead = isRead,
                            Tour = tour
                        };

                        Notifications.Add(new TourNotificationDTO(notification));
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Error parsing notification: {ex.Message}");
                        continue;
                    }
                }

                Console.WriteLine($"Loaded {Notifications.Count} notifications");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error loading notifications: {ex.Message}");
            }
        }

        private void ViewNotification(TourNotificationDTO notification)
        {
            if (notification == null) return;

            SelectedNotification = notification;
            IsDetailViewOpen = true;

            if (!notification.IsRead)
            {
                notification.IsRead = true;
                UpdateNotificationInFile(notification);
            }
        }

        private void DeleteNotification(TourNotificationDTO notification)
        {
            if (notification == null) return;

            // Show confirmation dialog
            var messagePreview = string.IsNullOrEmpty(notification.Message)
                ? "No message"
                : notification.Message.Length > 100
                    ? notification.Message.Substring(0, 100) + "..."
                    : notification.Message;

            var result = System.Windows.MessageBox.Show(
                "Are you sure you want to delete this notification?\n\n" +
                $"Tour: {notification.TourName}\n" +
                $"Message: {messagePreview}",
                "Delete Notification",
                System.Windows.MessageBoxButton.YesNo,
                System.Windows.MessageBoxImage.Question,
                System.Windows.MessageBoxResult.No);

            // Only delete if user confirmed
            if (result == System.Windows.MessageBoxResult.Yes)
            {
                try
                {
                    Notifications.Remove(notification);
                    RemoveNotificationFromFile(notification.NotificationId);

                    // If this was the selected notification in detail view, go back to list
                    if (IsDetailViewOpen && SelectedNotification?.NotificationId == notification.NotificationId)
                    {
                        BackToList();
                    }

                    Console.WriteLine($"Notification {notification.NotificationId} deleted successfully");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error deleting notification: {ex.Message}");
                    System.Windows.MessageBox.Show(
                        $"Error deleting notification:\n{ex.Message}",
                        "Delete Error",
                        System.Windows.MessageBoxButton.OK,
                        System.Windows.MessageBoxImage.Error);
                }
            }
        }

        private void UpdateNotificationInFile(TourNotificationDTO notification)
        {
            try
            {
                if (!File.Exists(NotificationsFilePath)) return;

                var lines = File.ReadAllLines(NotificationsFilePath).ToList();

                for (int i = 0; i < lines.Count; i++)
                {
                    if (string.IsNullOrWhiteSpace(lines[i])) continue;

                    var parts = lines[i].Split('|');
                    if (parts.Length >= 7 && int.Parse(parts[0]) == notification.NotificationId)
                    {
                        parts[6] = "True";
                        lines[i] = string.Join("|", parts);
                        break;
                    }
                }

                File.WriteAllLines(NotificationsFilePath, lines);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error updating notification: {ex.Message}");
            }
        }

        private void RemoveNotificationFromFile(int notificationId)
        {
            try
            {
                if (!File.Exists(NotificationsFilePath)) return;

                var lines = File.ReadAllLines(NotificationsFilePath).ToList();
                lines.RemoveAll(line =>
                {
                    if (string.IsNullOrWhiteSpace(line)) return false;
                    var parts = line.Split('|');
                    return parts.Length >= 1 && int.TryParse(parts[0], out int id) && id == notificationId;
                });

                File.WriteAllLines(NotificationsFilePath, lines);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error removing notification: {ex.Message}");
            }
        }

        private void BackToList()
        {
            IsDetailViewOpen = false;
            SelectedNotification = null;
        }

        private void NextImage(TourNotificationDTO notification)
        {
            notification?.NextImage();
        }

        private void PreviousImage(TourNotificationDTO notification)
        {
            notification?.PreviousImage();
        }

        private void BookTour()
        {
            if (SelectedNotification?.TourId == null) return;

            try
            {
                var tourRepo = new TourRepository();
                var tour = tourRepo.GetById(SelectedNotification.TourId);

                if (tour != null)
                {
                    _navigationViewModel.OpenTourReservations(tour, _reservationService);
                }
                else
                {
                    System.Windows.MessageBox.Show("Tour not found.", "Error",
                        System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Error);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error booking tour: {ex.Message}");
                System.Windows.MessageBox.Show("Error opening tour booking.", "Error",
                    System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Error);
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}