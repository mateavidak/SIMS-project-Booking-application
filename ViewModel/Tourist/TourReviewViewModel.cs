using BookingApp.Domain.Models;
using BookingApp.Repositories;
using Microsoft.Win32;
using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Input;

namespace BookingApp.ViewModel.Tourist
{
    public class TourReviewViewModel : BaseViewModel
    {
        private readonly TourReservation _reservation;
        private readonly TourReviewRepository _reviewRepo = new();
        private readonly ImageRepository _imageRepo = new();

        public string TourName => _reservation.TourName;
        public string Location => _reservation.Tour.Location?.ToString() ?? "Unknown";
        public string Duration => $"{_reservation.Tour.DurationHours}h";
        public string MaxPeople => _reservation.Tour.MaxTourists.ToString();

        private int _guideKnowledge = 1;
        public int GuideKnowledge
        {
            get => _guideKnowledge;
            set { _guideKnowledge = value; OnPropertyChanged(); }
        }

        private int _guideLanguage = 1;
        public int GuideLanguage
        {
            get => _guideLanguage;
            set { _guideLanguage = value; OnPropertyChanged(); }
        }

        private int _tourInterest = 1;
        public int TourInterest
        {
            get => _tourInterest;
            set { _tourInterest = value; OnPropertyChanged(); }
        }

        private string _comment;
        public string Comment
        {
            get => _comment;
            set { _comment = value; OnPropertyChanged(); }
        }

        public ObservableCollection<int> ImageIds { get; } = new();

        public ICommand AddPhotoCommand { get; }
        public ICommand FinishReviewCommand { get; }
        public Action CloseAction { get; set; }

        public TourReviewViewModel(TourReservation reservation)
        {
            _reservation = reservation ?? throw new ArgumentNullException(nameof(reservation));

            AddPhotoCommand = new RelayCommand(_ => AddPhoto());
            FinishReviewCommand = new RelayCommand(_ => FinishReview());
        }

        private void AddPhoto()
        {
            var dialog = new OpenFileDialog();
            dialog.Filter = "Images (*.jpg;*.png)|*.jpg;*.png";

            if (dialog.ShowDialog() == true)
            {
                var image = _imageRepo.AddTouristImage(dialog.FileName);
                ImageIds.Add(image.Id);
            }
        }

        private void FinishReview()
        {
            if (_reviewRepo.HasReview(_reservation.TourReservationId))
            {
                MessageBox.Show("You have already reviewed this tour.");
                return;
            }

            var review = new TourReview
            {
                TourReservationId = _reservation.TourReservationId,
                GuideKnowledge = GuideKnowledge,
                GuideLanguage = GuideLanguage,
                TourInterest = TourInterest,
                Comment = Comment,
                ImageIds = ImageIds.ToList()
            };

            _reviewRepo.Save(review);
            MessageBox.Show("Review saved successfully.");
            CloseAction?.Invoke();
        }
    }
}
