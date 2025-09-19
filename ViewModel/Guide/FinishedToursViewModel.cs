using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Input;
using BookingApp.Domain.IRepositories;
using BookingApp.Domain.Models; 
using BookingApp.Services;
using BookingApp.Services.DTO;
using BookingApp.View.Guide;

namespace BookingApp.ViewModel.Guide
{
    public class FinishedToursViewModel : INotifyPropertyChanged
    {
        private readonly User _guide;
        private readonly TourService _tourService;
        private readonly TourReviewService _tourReviewService;

        private readonly RelayCommand _showReviewsCommand;

        public ICommand ShowReviewsCommand => _showReviewsCommand;
        public RelayCommand ShowInfo { get; }

        public ObservableCollection<TourDTO> FinishedTours { get; } = new();

        private TourDTO _selectedFinishedTour;
        public TourDTO SelectedFinishedTour
        {
            get => _selectedFinishedTour;
            set
            {
                if (_selectedFinishedTour != value)
                {
                    _selectedFinishedTour = value;
                    OnPropertyChanged();
                    _showReviewsCommand.RaiseCanExecuteChanged();
                    ShowInfo?.RaiseCanExecuteChanged();
                }
            }
        }

        public event Action<(IEnumerable<TourReviewDTO> reviews,
                             IEnumerable<TouristDTO> tourists,
                             IEnumerable<KeyPointDTO> keypoints,
                             IEnumerable<TourReservationDTO> reservations,
                             int tourId)> ShowReviewsRequested;

        public FinishedToursViewModel(User guide) 
        {
            _guide = guide ?? throw new ArgumentNullException(nameof(guide));

            _tourService = new TourService(Injector.Injector.CreateInstance<ITourRepository>());
            _tourReviewService = new TourReviewService(Injector.Injector.CreateInstance<ITourReviewRepository>());

            _showReviewsCommand = new RelayCommand(
                _ => ExecuteShowReviews(),
                _ => SelectedFinishedTour != null
            );

            ShowInfo = new RelayCommand(ShowInfo_Execute, Can_ShowInfo);

            LoadFinishedTours();
        }

        private void LoadFinishedTours()
        {
            FinishedTours.Clear();
            foreach (var t in _tourService.GetFinishedToursDTO(_guide)) 
                FinishedTours.Add(t);
        }

        public void Refresh()
        {
            LoadFinishedTours();
            ShowInfo?.RaiseCanExecuteChanged();
        }

        private void ExecuteShowReviews()
        {
            if (SelectedFinishedTour == null)
            {
                MessageBox.Show("Please select a finished tour first.", "Show reviews",
                    MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            var (reviews, tourists, keypoints, reservations) =
                _tourReviewService.GetTourReviewsData(SelectedFinishedTour);

            ShowReviewsRequested?.Invoke((reviews, tourists, keypoints, reservations, SelectedFinishedTour.Id));
        }

        private bool Can_ShowInfo() => SelectedFinishedTour != null;

        private void ShowInfo_Execute()
        {
            if (SelectedFinishedTour == null)
            {
                MessageBox.Show("Select a tour first.");
                return;
            }

            try
            {
                 var win = new TourDetailsView(SelectedFinishedTour);
                 win.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString(), "ShowInfo error");
            }
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        private void OnPropertyChanged([CallerMemberName] string name = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}
