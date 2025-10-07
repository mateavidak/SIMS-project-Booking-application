using BookingApp.Domain.Models;
using BookingApp.Services;
using BookingApp.Services.DTO;
using BookingApp.View.Owner;
using BookingApp.ViewModel.Guide;
using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;

namespace BookingApp.ViewModel.Owner
{
    public class ReservationReschedulingViewModel : INotifyPropertyChanged
    {
        private readonly int _ownerId;
        private readonly ReservationReschedulingRequestService _reschedulingService;

        private readonly System.Collections.Generic.Dictionary<int, ReservationReschedulingRequest> _byId
            = new System.Collections.Generic.Dictionary<int, ReservationReschedulingRequest>();

        public ObservableCollection<ReservationReschedulingRequestDTO> Requests { get; } =
            new ObservableCollection<ReservationReschedulingRequestDTO>();

        private ReservationReschedulingRequestDTO _selectedRequest;
        public ReservationReschedulingRequestDTO SelectedRequest
        {
            get => _selectedRequest;
            set
            {
                _selectedRequest = value;
                OnPropertyChanged();
                IsActionEnabled = _selectedRequest != null && _selectedRequest.Status == "Pending";
                AcceptCommand.RaiseCanExecuteChanged();
                DeclineCommand.RaiseCanExecuteChanged();
            }
        }

        private bool _isActionEnabled;
        public bool IsActionEnabled
        {
            get => _isActionEnabled;
            set
            {
                if (_isActionEnabled == value) return;
                _isActionEnabled = value;
                OnPropertyChanged();
                AcceptCommand?.RaiseCanExecuteChanged();
                DeclineCommand?.RaiseCanExecuteChanged();
                System.Windows.Input.CommandManager.InvalidateRequerySuggested();
            }
        }

        public BookingApp.ViewModel.Guide.RelayCommand AcceptCommand { get; }
        public BookingApp.ViewModel.Guide.RelayCommand DeclineCommand { get; }
        public BookingApp.ViewModel.Guide.RelayCommand RefreshCommand { get; }
        public BookingApp.ViewModel.Guide.RelayCommand OpenReportCommand { get; }

        public event PropertyChangedEventHandler PropertyChanged;
        private void OnPropertyChanged([CallerMemberName] string p = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(p));
        private readonly MainWindowViewModel _mainVm;

        public ReservationReschedulingViewModel(
            int ownerId,
            ReservationReschedulingRequestService reschedulingService,
            MainWindowViewModel mainVm)
        {
            _ownerId = ownerId;
            _reschedulingService = reschedulingService;
            _mainVm = mainVm;

            AcceptCommand = new BookingApp.ViewModel.Guide.RelayCommand(Accept, () => IsActionEnabled);
            DeclineCommand = new BookingApp.ViewModel.Guide.RelayCommand(Decline, () => IsActionEnabled);
            RefreshCommand = new BookingApp.ViewModel.Guide.RelayCommand(Load);
            OpenReportCommand = new BookingApp.ViewModel.Guide.RelayCommand(OpenReport);

            Load();
        }

        private void Load()
        {
            Requests.Clear();
            _byId.Clear();

            var monthAgo = DateTime.Now.AddMonths(-1);

            var reqs = _reschedulingService.GetRequestsForOwner(_ownerId)
                                           .Where(r => r.CreatedAt >= monthAgo);

            foreach (var r in reqs)
            {
                _byId[r.Id] = r;

                Requests.Add(new ReservationReschedulingRequestDTO
                {
                    Id = r.Id,
                    ReservationId = r.Reservation.Id,
                    GuestUsername = r.Reservation.Guest.Username,
                    AccommodationName = r.Reservation.Accommodation.Name,
                    StartDate = r.Reservation.StartDate,
                    EndDate = r.Reservation.EndDate,
                    NewStartDate = r.NewStartDate,
                    NewEndDate = r.NewEndDate,
                    Status = r.Status,
                    Availability = _reschedulingService.CheckAvailability(r)
                });
            }

            SelectedRequest = null;
        }

        private void Accept()
        {
            if (SelectedRequest == null) return;
            if (!_byId.TryGetValue(SelectedRequest.Id, out var req)) return;

            if (!SelectedRequest.Availability)
            {
                MessageBox.Show(
                    "Reservation is not available for the requested dates. Please decline the request.",
                    "Not Available",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
                return;
            }

            try
            {
                _reschedulingService.ApproveRequest(req);
                MessageBox.Show("Request successfully accepted.", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
                Load();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error while approving: {ex.Message}");
            }
        }

        private void Decline()
        {
            if (SelectedRequest == null) return;
            if (!_byId.TryGetValue(SelectedRequest.Id, out var req)) return;

            var declineVm = new DeclineCommentViewModel(
                comment =>
                {
                    try
                    {
                        _reschedulingService.RejectRequest(req, comment);
                        MessageBox.Show("Request successfully declined.", "Success", MessageBoxButton.OK, MessageBoxImage.Information);

                        _mainVm.CurrentView = new ReservationReschedulingViewModel(_ownerId, _reschedulingService, _mainVm);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Error while declining: {ex.Message}");
                    }
                },
                () =>
                {
                    _mainVm.CurrentView = new ReservationReschedulingViewModel(_ownerId, _reschedulingService, _mainVm);
                });

            _mainVm.CurrentView = declineVm;
        }
        private void OpenReport()
        {
            _mainVm.CurrentView = new BookingApp.ViewModel.Owner.GenerateReportViewModel(
                _ownerId, _reschedulingService, _mainVm);
        }

    }
}