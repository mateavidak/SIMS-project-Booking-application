using BookingApp.Domain.Models;
using BookingApp.Services;
using BookingApp.ViewModel.Guide;
using BookingApp.ViewModel.Tourist;
using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace BookingApp.View.Guest
{
    public class ReservationReschedulingRequestViewModel : BaseViewModel
    {
        private readonly AccommodationReservation _reservation;
        private readonly ReservationReschedulingRequestService _service;
        private readonly AccommodationReservationService _reservationService;
        private readonly Page _page;

        private DateTime? _newStartDate;
        public DateTime? NewStartDate
        {
            get => _newStartDate;
            set
            {
                if (_newStartDate != value)
                {
                    _newStartDate = value;
                    OnPropertyChanged();
                    OnPropertyChanged(nameof(MinEndDate));
                }
            }
        }

        private DateTime? _newEndDate;
        public DateTime? NewEndDate
        {
            get => _newEndDate;
            set
            {
                if (_newEndDate != value)
                {
                    _newEndDate = value;
                    OnPropertyChanged();
                }
            }
        }

        public DateTime MinEndDate => NewStartDate?.AddDays(1) ?? DateTime.Today;
        public string AccommodationName => _reservation.Accommodation.Name;
        public string OldStartDate => _reservation.StartDate.ToString("dd.MM.yyyy");
        public string OldEndDate => _reservation.EndDate.ToString("dd.MM.yyyy");

        private string _errorMessage;
        public string ErrorMessage
        {
            get => _errorMessage;
            set { _errorMessage = value; OnPropertyChanged(); }
        }

        public ICommand SendRequestCommand { get; }
        public ICommand CancelCommand { get; }

        public ReservationReschedulingRequestViewModel(AccommodationReservation reservation,
                                                       ReservationReschedulingRequestService service,
                                                       AccommodationReservationService reservationService,
                                                       Page page)
        {
            _reservation = reservation ?? throw new ArgumentNullException(nameof(reservation));
            _service = service ?? throw new ArgumentNullException(nameof(service));
            _reservationService = reservationService ?? throw new ArgumentNullException(nameof(reservationService));
            _page = page ?? throw new ArgumentNullException(nameof(page));

            SendRequestCommand = new RelayCommand<object?>(_ => SendRequest());
            CancelCommand = new RelayCommand<object?>(_ => Cancel());
        }

        private void SendRequest()
        {
            if (!AreDatesSelected()) return;

            var newStart = NewStartDate!.Value;
            var newEnd = NewEndDate!.Value;

            if (!IsDateRangeValid(newStart, newEnd)) return;
            if (!MeetsMinDaysRequirement(newStart, newEnd)) return;

            TrySendRequest(newStart, newEnd);
        }

        private bool AreDatesSelected()
        {
            if (!NewStartDate.HasValue || !NewEndDate.HasValue)
            {
                ErrorMessage = "Please select both start and end dates.";
                return false;
            }
            ErrorMessage = "";
            return true;
        }

        private bool IsDateRangeValid(DateTime newStart, DateTime newEnd)
        {
            if (newStart >= newEnd)
            {
                ErrorMessage = "Start date must be before end date.";
                return false;
            }
            ErrorMessage = "";
            return true;
        }

        private bool MeetsMinDaysRequirement(DateTime newStart, DateTime newEnd)
        {
            int days = (newEnd - newStart).Days;
            if (days < _reservation.Accommodation.MinReservationDays)
            {
                ErrorMessage = $"This accommodation requires a minimum stay of {_reservation.Accommodation.MinReservationDays} days.";
                return false;
            }
            ErrorMessage = "";
            return true;
        }

        private void TrySendRequest(DateTime newStart, DateTime newEnd)
        {
            var result = MessageBox.Show(
                $"Are you sure you want to send a rescheduling request?\n\nNew dates: {newStart:dd.MM.yyyy} - {newEnd:dd.MM.yyyy}",
                "Confirm Request",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (result != MessageBoxResult.Yes)
                return;

            try
            {
                _reservation.Status = ReservationStatus.Requested;
                _reservationService.UpdateReservationStatus(_reservation);
                _service.CreateRequest(_reservation.Id, newStart, newEnd);

                MessageBox.Show("Your request has been sent to the owner.",
                                "Request Sent",
                                MessageBoxButton.OK,
                                MessageBoxImage.Information);

                if (_page.NavigationService != null && _page.NavigationService.CanGoBack)
                    _page.NavigationService.GoBack();

                Application.Current.Dispatcher.BeginInvoke(new Action(() =>
                {
                    if (((MobileAppWindow)Application.Current.MainWindow).MainFrame.Content is GuestReservationsPage guestPage &&
                        guestPage.DataContext is GuestReservationsViewModel vm)
                    {
                        vm.RefreshData();
                    }
                }));
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error sending request: {ex.Message}",
                                "Error",
                                MessageBoxButton.OK,
                                MessageBoxImage.Error);
            }
        }



        private void Cancel()
        {
            if (_page.NavigationService != null && _page.NavigationService.CanGoBack)
                _page.NavigationService.GoBack();
        }
    }
}
