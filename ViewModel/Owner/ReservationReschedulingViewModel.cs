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
            set { _isActionEnabled = value; OnPropertyChanged(); }
        }

        public RelayCommand AcceptCommand { get; }
        public RelayCommand DeclineCommand { get; }
        public RelayCommand RefreshCommand { get; }

        public event PropertyChangedEventHandler PropertyChanged;
        private void OnPropertyChanged([CallerMemberName] string p = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(p));

        public ReservationReschedulingViewModel(
            int ownerId,
            ReservationReschedulingRequestService reschedulingService)
        {
            _ownerId = ownerId;
            _reschedulingService = reschedulingService;

            AcceptCommand = new RelayCommand(Accept, () => IsActionEnabled);
            DeclineCommand = new RelayCommand(Decline, () => IsActionEnabled);
            RefreshCommand = new RelayCommand(Load);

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

            var parent = Window.GetWindow(Application.Current.Windows
                  .OfType<BookingApp.View.Owner.MainWindow>()
                  .FirstOrDefault());

            var win = new DeclineCommentWindow
            {
                Owner = parent,
                WindowStartupLocation = WindowStartupLocation.CenterOwner
            };

            if (win.ShowDialog() == true)
            {
                try
                {
                    _reschedulingService.RejectRequest(req, win.Comment);
                    MessageBox.Show("Request successfully declined.", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
                    Load();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error while declining: {ex.Message}");
                }
            }
        }
    }
}