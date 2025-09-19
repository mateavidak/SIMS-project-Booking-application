using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using BookingApp.Domain.Models;
using BookingApp.Services;
using BookingApp.Services.DTO;
using BookingApp.ViewModel.Guide;

namespace BookingApp.View.Guide
{
    public partial class TourReviewGuide : Window
    {
        private readonly TourReviewGuideViewModel _vm;

        public TourReviewGuide(
            List<TourReviewDTO> allReviews,
            List<TouristDTO> allTourists,
            List<KeyPointDTO> keyPoints,
            List<TourReservationDTO> allReservations,
            int currentTourId)
        {
            InitializeComponent();

            _vm = new TourReviewGuideViewModel(allReviews, allTourists, keyPoints, allReservations, currentTourId);
            DataContext = _vm;
            this.Owner = Application.Current.Windows
                .OfType<MainWindowGuide>()
                .FirstOrDefault();
            GuideThemeService.ApplyFromOwner(this);


        }

        private void Report_Click(object sender, RoutedEventArgs e)
        {
            var selected = ReviewsListBox.SelectedItems.Cast<TourReviewDTO>().ToList();
            _vm.Report(selected); 
        }

        private void Close_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }

        private void PrevImage_Click(object sender, RoutedEventArgs e)
        {
            if ((sender as FrameworkElement)?.DataContext is TourReviewDTO r && r.ImagesCount > 0)
            {
                int n = r.ImagesCount;
                r.ImageIndex = (r.ImageIndex - 2 + n) % n + 1;
            }
        }

        private void NextImage_Click(object sender, RoutedEventArgs e)
        {
            if ((sender as FrameworkElement)?.DataContext is TourReviewDTO r && r.ImagesCount > 0)
            {
                int n = r.ImagesCount;
                r.ImageIndex = (r.ImageIndex % n) + 1;
            }
        }
    }
}

