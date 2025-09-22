using BookingApp.Domain.Models;
using BookingApp.Services;
using BookingApp.Services.DTO;
using BookingApp.ViewModel.Guide;
using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Input;
using System.Xml.Linq;

namespace BookingApp.ViewModel.Owner
{
    public class GuestRatingViewModel : INotifyPropertyChanged
    {
        private readonly int _ownerId;
        private readonly GuestRatingService _guestRatingService;

        private GuestReservationsDTO _selectedReservation;
        public GuestReservationsDTO SelectedReservation
        {
            get => _selectedReservation;
            set { _selectedReservation = value; OnPropertyChanged(); }
        }

        public ObservableCollection<GuestReservationsDTO> Reservations { get; set; }

        public ObservableCollection<bool> CleanlinessStars { get; set; }
        public ObservableCollection<bool> RuleComplianceStars { get; set; }

        public ICommand SetCleanlinessCommand { get; }
        public ICommand SetRuleComplianceCommand { get; }
        public ICommand SaveCommand { get; }
        public ICommand CancelCommand { get; }

        private int _cleanliness = 1;
        public int Cleanliness
        {
            get => _cleanliness;
            set { _cleanliness = value; UpdateStars(CleanlinessStars, value); OnPropertyChanged(); }
        }

        private int _ruleCompliance = 1;
        public int RuleCompliance
        {
            get => _ruleCompliance;
            set { _ruleCompliance = value; UpdateStars(RuleComplianceStars, value); OnPropertyChanged(); }
        }

        private string _comment;
        public string Comment
        {
            get => _comment;
            set { _comment = value; OnPropertyChanged(); }
        }
        private readonly Action _onSaved;
        public GuestRatingViewModel(int ownerId, GuestRatingService guestRatingService, Action onSaved = null)
        {
            _onSaved = onSaved;
            _ownerId = ownerId;
            _guestRatingService = guestRatingService;

            Reservations = new ObservableCollection<GuestReservationsDTO>(
                _guestRatingService.GetPendingRatingsForOwner(_ownerId));

            CleanlinessStars = new ObservableCollection<bool>(Enumerable.Repeat(false, 5));
            RuleComplianceStars = new ObservableCollection<bool>(Enumerable.Repeat(false, 5));

            Cleanliness = 1;
            RuleCompliance = 1;

            SetCleanlinessCommand = new RelayCommand(p =>
            {
                if (p == null) return;
                int idx = p is int i ? i : int.Parse(p.ToString());
                Cleanliness = idx + 1;          // 0..4  ->  1..5
            });

            SetRuleComplianceCommand = new RelayCommand(p =>
            {
                if (p == null) return;
                int idx = p is int i ? i : int.Parse(p.ToString());
                RuleCompliance = idx + 1;       // 0..4  ->  1..5
            });

            SaveCommand = new RelayCommand(SaveRating);
            CancelCommand = new RelayCommand(CancelRating);
        }

        private void UpdateStars(ObservableCollection<bool> stars, int value)
        {
            for (int i = 0; i < stars.Count; i++)
                stars[i] = i < value;
        }

        private void SaveRating(object obj)
        {
            if (SelectedReservation == null || string.IsNullOrWhiteSpace(Comment))
            {
                MessageBox.Show("You must select a reservation and provide all ratings.", "Validation error",
                                MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var rating = new GuestRating(
                SelectedReservation.GuestId,
                _ownerId,
                SelectedReservation.AccommodationId,
                SelectedReservation.ReservationId,
                Cleanliness,
                RuleCompliance,
                Comment ?? string.Empty
            );

            _guestRatingService.SaveGuestRating(rating);

            MessageBox.Show("Guest successfully rated.", "Success",
                            MessageBoxButton.OK, MessageBoxImage.Information);

            Reservations.Remove(SelectedReservation);
            ResetForm();
            _onSaved?.Invoke();
        }

        private void CancelRating(object obj)
        {
            MessageBox.Show("Rating canceled.", "Canceled",
                            MessageBoxButton.OK, MessageBoxImage.Information);
            ResetForm();
        }

        private void ResetForm()
        {
            SelectedReservation = null;
            Cleanliness = 1;
            RuleCompliance = 1;
            Comment = string.Empty;
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string propertyName = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}