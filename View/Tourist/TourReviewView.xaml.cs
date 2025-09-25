using BookingApp.Domain.Models;
using BookingApp.ViewModel.Tourist;
using System;
using System.Windows.Controls;

namespace BookingApp.View.Tourist
{
    public partial class TourReviewView : UserControl
    {
        public TourReviewView(TourReservation reservation, NavigationWindowTouristViewModel navigationViewModel = null)
        {
            Console.WriteLine($"Creating TourReviewView for reservation: {reservation?.TourReservationId ?? 0}");
            Console.WriteLine($"Tour name: {reservation?.TourName ?? "null"}");
            Console.WriteLine($"NavigationViewModel provided: {navigationViewModel != null}");

            InitializeComponent();
            DataContext = new TourReviewViewModel(reservation, navigationViewModel);

            Console.WriteLine("TourReviewView created successfully");
        }
    }
}