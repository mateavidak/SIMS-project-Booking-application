using BookingApp.Domain.Models;
using BookingApp.Services;
using BookingApp.ViewModel.Guide;
using BookingApp.ViewModel.Tourist;
using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace BookingApp.View.Guest
{
    public class ReservationCancellationViewModel : BaseViewModel
    {
        private readonly AccommodationReservation _reservation;
        private readonly AccommodationReservationService _reservationService;
        private readonly NotificationService _notificationService;
        private readonly Page _page;

        public AccommodationReservation Reservation => _reservation;

        public string DatesInfo => $"{_reservation.StartDate:dd.MM.yyyy} - {_reservation.EndDate:dd.MM.yyyy}";

        public ICommand ConfirmCancelCommand { get; }
        public ICommand GoBackCommand { get; }

        public ReservationCancellationViewModel(
            AccommodationReservation reservation,
            AccommodationReservationService reservationService,
            NotificationService notificationService,
            Page page)
        {
            _reservation = reservation;
            _reservationService = reservationService;
            _notificationService = notificationService;
            _page = page;

            ConfirmCancelCommand = new RelayCommand<object?>(_ => ConfirmCancel());
            GoBackCommand = new RelayCommand<object?>(_ => GoBack());

        }

        private void ConfirmCancel()
        {
            var result = MessageBox.Show(
                "Are you sure you want to cancel this reservation?",
                "Confirm Cancel",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                _reservation.Status = ReservationStatus.Cancelled;
                _reservationService.UpdateReservationStatus(_reservation);

                var ownerId = _reservation.Accommodation.OwnerId;
                string message = $"Reservation for accommodation {_reservation.Accommodation.Name} " +
                                 $"({_reservation.StartDate:dd.MM.yyyy} - {_reservation.EndDate:dd.MM.yyyy}) " +
                                 $"was cancelled by guest {_reservation.Guest.Username}.";

                _notificationService.AddCancellationNotification(ownerId, message);


                MessageBox.Show("Reservation canceled successfully.", "Canceled",
                                MessageBoxButton.OK, MessageBoxImage.Information);

                var mainFrame = ((MobileAppWindow)Application.Current.MainWindow).MainFrame;

                if (mainFrame.CanGoBack)
                    mainFrame.GoBack();

                Application.Current.Dispatcher.BeginInvoke(new Action(() =>
                {
                    if (mainFrame.Content is GuestReservationsPage guestPage &&
                        guestPage.DataContext is GuestReservationsViewModel vm)
                    {
                        vm.RefreshData();
                    }
                }));
            }
        }

        private void GoBack()
        {
            var mainFrame = ((MobileAppWindow)Application.Current.MainWindow).MainFrame;

            if (mainFrame.CanGoBack)
                mainFrame.GoBack();

            Application.Current.Dispatcher.BeginInvoke(new Action(() =>
            {
                if (mainFrame.Content is GuestReservationsPage guestPage &&
                    guestPage.DataContext is GuestReservationsViewModel vm)
                {
                    vm.RefreshData();
                }
            }));
        }


    }
}
