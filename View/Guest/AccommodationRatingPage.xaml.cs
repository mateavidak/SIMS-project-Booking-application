using BookingApp.Domain.Models;
using BookingApp.Services;
using System.Windows.Controls;

namespace BookingApp.View.Guest
{
    public partial class AccommodationRatingPage : Page
    {
        public AccommodationRatingPage(AccommodationReservation reservation, AccommodationRatingService ratingService)
        {
            InitializeComponent();
            DataContext = new AccommodationRatingViewModel(reservation, ratingService, this);
        }
    }
}
