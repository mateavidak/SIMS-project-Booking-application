using BookingApp.Domain.IRepositories;
using BookingApp.Domain.Models;
using BookingApp.Repositories;
using BookingApp.Services;
using BookingApp.ViewModel.Guest;
using System.Text.RegularExpressions;
using System.Windows.Controls;
using System.Windows.Input;

namespace BookingApp.View.Guest
{
    public partial class AccommodationOverviewPage : Page
    {
        public AccommodationOverviewPage(User user, AccommodationService accommodationService)
        {
            InitializeComponent();

            IAccommodationReservationRepository reservationRepo = new AccommodationReservationRepository();
            IReservationReschedulingRequestRepository resRepo = new ReservationReschedulingRequestRepository();
            var reschedulingService = new ReservationReschedulingRequestService(resRepo, reservationRepo);

            DataContext = new AccommodationOverviewViewModel(user, accommodationService, reschedulingService);
        }
        
    }
}
