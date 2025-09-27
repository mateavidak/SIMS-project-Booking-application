using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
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
            {
                try
                {
                    var (reviews, _, _, reservations) = _tourReviewService.GetTourReviewsData(t);

                    var myReservationIds = new HashSet<int>(
                        reservations?.Where(r => r.TourId == t.Id)
                                     .Select(r => r.TourReservationId)
                        ?? Enumerable.Empty<int>()
                    );

                    var myReviews = reviews?
                        .Where(rv => rv != null && myReservationIds.Contains(rv.TourReservationId))
                        .ToList()
                        ?? new List<TourReviewDTO>();

                    int count = myReviews.Count;
                    double sum = 0;

                    foreach (var r in myReviews)
                    {
                        double fused = r.Rating > 0
                            ? r.Rating
                            : (r.GuideKnowledge + r.GuideLanguage + r.TourInterest) / 3.0;

                        sum += fused;
                    }

                    t.ReviewCount = count;
                    t.AverageRating = count > 0 ? Math.Round(sum / count, 1) : 0.0;
                }
                catch
                {
                    t.ReviewCount = 0;
                    t.AverageRating = 0.0;
                }

                FinishedTours.Add(t);
            }

            ShowInfo?.RaiseCanExecuteChanged();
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
