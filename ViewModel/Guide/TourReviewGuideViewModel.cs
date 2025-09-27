using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using BookingApp.Domain.IRepositories;
using BookingApp.Domain.Models;
using BookingApp.Services;
using BookingApp.Services.DTO;
using BookingApp.Properties;

namespace BookingApp.ViewModel.Guide
{
    public class TourReviewGuideViewModel : INotifyPropertyChanged
    {
        private readonly TourReviewService _tourReviewService;

        public ObservableCollection<TourReviewDTO> Reviews { get; }

        public TourReviewGuideViewModel(
            List<TourReviewDTO> allReviews,
            List<TouristDTO> allTourists,
            List<KeyPointDTO> keyPoints,
            List<TourReservationDTO> allReservations,
            int currentTourId)
        {
            _tourReviewService = new TourReviewService(Injector.Injector.CreateInstance<ITourReviewRepository>());

            var reservationIds = allReservations
                .Where(r => r.TourId == currentTourId)
                .Select(r => r.TourReservationId)
                .ToHashSet();

            var dtos = TourReviewService.MapToDtos(allReviews, allTourists, keyPoints, reservationIds);
            Reviews = new ObservableCollection<TourReviewDTO>(dtos);
        }

        public void Report(IEnumerable<TourReviewDTO> selected)
        {
            var list = selected?.ToList() ?? new List<TourReviewDTO>();
            if (!list.Any())
            {
                MessageBox.Show("Choose review to report!");
                return;
            }

            try
            {
                var ids = list.Select(r => r.Id).ToList();
                _tourReviewService.ReportReviews(ids);

                foreach (var dto in list)
                    dto.IsReported = true;

                MessageBox.Show(Resources.ReviewReportedMessage);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Reporting failed: " + ex.Message, "Error",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;
        private void OnPropertyChanged([CallerMemberName] string n = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(n));
    }
}
