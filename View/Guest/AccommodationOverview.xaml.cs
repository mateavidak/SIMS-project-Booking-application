using BookingApp.Domain.IRepositories;
using BookingApp.Domain.Models;
using BookingApp.Repositories;
using BookingApp.Services;
using BookingApp.ViewModel.Guest;
using System.Windows;

namespace BookingApp.View.Guest
{
    public partial class AccommodationOverview : Window
    {
        public AccommodationOverview(User user, AccommodationService accommodationService)
        {
            InitializeComponent();

            IAccommodationReservationRepository reservationRepo = new AccommodationReservationRepository();
            IReservationReschedulingRequestRepository resRepo = new ReservationReschedulingRequestRepository();
            var reschedulingService = new ReservationReschedulingRequestService(resRepo, reservationRepo);

            DataContext = new AccommodationOverviewViewModel(user, accommodationService, reschedulingService);
        }
    }
}
