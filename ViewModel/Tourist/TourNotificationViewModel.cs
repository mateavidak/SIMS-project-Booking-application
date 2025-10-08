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
        private const string NotificationsPath = "../../../Resources/Data/tour_notifications.csv";
        private readonly User _currentUser;
        private readonly NavigationWindowTouristViewModel _navigationViewModel;
        private readonly TourReservationViewService _reservationService;
        private readonly TourRepository _tourRepo;

        public ObservableCollection<TourNotificationDTO> Notifications { get; } = new();

        private TourNotificationDTO _selectedNotification;
        public TourNotificationDTO SelectedNotification
        {
            get => _selectedNotification;
            set { _selectedNotification = value; OnPropertyChanged(); }
        }

        private bool _isDetailViewOpen;
        public bool IsDetailViewOpen
        {
            get => _isDetailViewOpen;
            set { _isDetailViewOpen = value; OnPropertyChanged(); }
        }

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
            _tourRepo = new TourRepository();
            _reservationService = new TourReservationViewService(
                new TourReservationRepository(),
                new TourStartTimeRepository(),
                _tourRepo
            );

            ViewNotificationCommand = new RelayCommand(param => ViewNotification(param as TourNotificationDTO));
            DeleteNotificationCommand = new RelayCommand(param => DeleteNotification(param as TourNotificationDTO));
            BackToListCommand = new RelayCommand(_ => BackToList());
            NextImageCommand = new RelayCommand(param => (param as TourNotificationDTO)?.NextImage());
            PreviousImageCommand = new RelayCommand(param => (param as TourNotificationDTO)?.PreviousImage());
            BookTourCommand = new RelayCommand(_ => BookTour());
            RefreshNotificationsCommand = new RelayCommand(_ => RefreshNotifications());

            LoadNotifications();
        }

        private void RefreshNotifications()
        {
            try
            {
                TourNotificationHelper.CheckAllExistingTours();
                LoadNotifications();

                System.Windows.MessageBox.Show(
                    $"Notifications refreshed! You now have {Notifications.Count} notifications.",
                    "Success",
                    System.Windows.MessageBoxButton.OK,
                    System.Windows.MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                ShowError($"Error refreshing: {ex.Message}");
            }
        }

        private void LoadNotifications()
        {
            Notifications.Clear();

            try
            {
                if (!File.Exists(NotificationsPath)) return;

                var lines = File.ReadAllLines(NotificationsPath);
                foreach (var line in lines)
                {
                    var notification = ParseNotification(line);
                    if (notification != null && notification.TouristId == _currentUser.Id)
                    {
                        var tour = _tourRepo.GetById(notification.TourId);
                        if (tour != null)
                        {
                            notification.Tour = tour;
                            Notifications.Add(new TourNotificationDTO(notification));
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error loading notifications: {ex.Message}");
            }
        }

        private TourNotification ParseNotification(string line)
        {
            if (string.IsNullOrWhiteSpace(line)) return null;

            var parts = line.Split('|');
            if (parts.Length < 7) return null;

            try
            {
                return new TourNotification
                {
                    NotificationId = int.Parse(parts[0]),
                    TouristId = int.Parse(parts[1]),
                    TourId = int.Parse(parts[2]),
                    Title = parts[3],
                    Message = parts[4],
                    DateCreated = DateTime.Parse(parts[5]),
                    IsRead = bool.Parse(parts[6])
                };
            }
            catch
            {
                return null;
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
                UpdateNotificationStatus(notification.NotificationId, true);
            }
        }

        private void DeleteNotification(TourNotificationDTO notification)
        {
            if (notification == null) return;

            var result = System.Windows.MessageBox.Show(
                $"Delete notification for '{notification.TourName}'?",
                "Confirm Delete",
                System.Windows.MessageBoxButton.YesNo,
                System.Windows.MessageBoxImage.Question);

            if (result == System.Windows.MessageBoxResult.Yes)
            {
                Notifications.Remove(notification);
                RemoveFromFile(notification.NotificationId);

                if (IsDetailViewOpen && SelectedNotification?.NotificationId == notification.NotificationId)
                    BackToList();
            }
        }

        private void UpdateNotificationStatus(int notificationId, bool isRead)
        {
            try
            {
                if (!File.Exists(NotificationsPath)) return;

                var lines = File.ReadAllLines(NotificationsPath).ToList();
                for (int i = 0; i < lines.Count; i++)
                {
                    var parts = lines[i].Split('|');
                    if (parts.Length >= 7 && int.Parse(parts[0]) == notificationId)
                    {
                        parts[6] = isRead.ToString();
                        lines[i] = string.Join("|", parts);
                        break;
                    }
                }
                File.WriteAllLines(NotificationsPath, lines);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error updating notification: {ex.Message}");
            }
        }

        private void RemoveFromFile(int notificationId)
        {
            try
            {
                if (!File.Exists(NotificationsPath)) return;

                var lines = File.ReadAllLines(NotificationsPath)
                    .Where(line => {
                        var parts = line.Split('|');
                        return parts.Length < 1 || !int.TryParse(parts[0], out int id) || id != notificationId;
                    })
                    .ToList();

                File.WriteAllLines(NotificationsPath, lines);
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

        private void BookTour()
        {
            if (SelectedNotification?.TourId == null) return;

            try
            {
                var tour = _tourRepo.GetById(SelectedNotification.TourId);
                if (tour != null)
                    _navigationViewModel.OpenTourReservations(tour, _reservationService);
                else
                    ShowError("Tour not found.");
            }
            catch (Exception ex)
            {
                ShowError($"Error booking tour: {ex.Message}");
            }
        }

        private void ShowError(string message)
        {
            System.Windows.MessageBox.Show(message, "Error",
                System.Windows.MessageBoxButton.OK,
                System.Windows.MessageBoxImage.Error);
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}