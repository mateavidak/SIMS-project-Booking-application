using BookingApp.Domain.Models;
using BookingApp.Repositories;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using BookingApp.View.Tourist;
using System.Collections.Generic;

namespace BookingApp.View
{
    public partial class MyTours : Window
    {
        public MyTours()
        {
            InitializeComponent();
            LoadMyTours();
        }

        private void LoadMyTours()
        {
            var repository = new TourReservationRepository();
            var allReservations = repository.GetAll();

            var tourCards = allReservations.Select(r => new MyTourCard
            {
                TourName = r.TourName,
                ReservationDate = r.DatumRezervacije.ToString("dd.MM.yyyy HH:mm"),
                TouristName = r.Turisti.FirstOrDefault() is Tourists t
                    ? $"{t.FirstName} {t.LastName}"
                    : "Unknown",
                ImagePath = r.Tour.Images.FirstOrDefault()?.Path ?? "",
                OriginalReservation = r,
                IsFinished = r.Tour?.TourStartTimes.Any(ts => ts.Finished) == true
            }).ToList();

            MyToursList.ItemsSource = tourCards;
        }

        private void Review_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as FrameworkElement;
            var selectedCard = button?.DataContext as MyTourCard;

            if (selectedCard?.OriginalReservation != null && selectedCard.IsFinished)
            {
                var reviewWindow = new TourReviewView(selectedCard.OriginalReservation);
                reviewWindow.Owner = this;
                reviewWindow.WindowStartupLocation = WindowStartupLocation.CenterOwner;
                reviewWindow.ShowDialog();
            }
        }


        private void Track_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as FrameworkElement;
            var selectedCard = button?.DataContext as MyTourCard;

            if (selectedCard?.OriginalReservation?.Tour != null)
            {
                var trackingWindow = new TourTrackingView(selectedCard.OriginalReservation.Tour);
                trackingWindow.Owner = this;
                trackingWindow.WindowStartupLocation = WindowStartupLocation.CenterOwner;
                trackingWindow.ShowDialog();
            }
        }

       
        private void Close_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}