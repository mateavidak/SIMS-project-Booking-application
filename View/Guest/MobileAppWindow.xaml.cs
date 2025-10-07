using System.Windows;
using BookingApp.Domain.Models;
using BookingApp.Services;

namespace BookingApp.View.Guest
{
    public partial class MobileAppWindow : Window
    {
        private readonly User _currentUser;
        private readonly AccommodationService _accommodationService;
        private readonly AccommodationReservationService _reservationService;
        private readonly GuestRatingService _guestRatingService;
        private readonly AccommodationRatingService _ratingService;
        private readonly ReservationReschedulingRequestService _reschedulingService;
        private readonly GuestReviewsService _reviewsService;
        private readonly ForumService _forumService;
        private readonly LocationService _locationService;
        private readonly NotificationService _notificationService;

        public LocationService LocationService => _locationService;

        public MobileAppWindow(
            User user,
            AccommodationService accommodationService,
            AccommodationReservationService reservationService,
            AccommodationRatingService ratingService,
            ReservationReschedulingRequestService reschedulingService, 
            GuestReviewsService reviewsService,
            GuestRatingService guestRatingService,
            ForumService forumService,
            LocationService locationService)

        {
            InitializeComponent();

            _currentUser = user;
            _accommodationService = accommodationService;
            _reservationService = reservationService;
            _ratingService = ratingService;
            _reschedulingService = reschedulingService;
            _reviewsService = reviewsService;
            _forumService = forumService;
            _locationService = locationService;
            _guestRatingService = guestRatingService;
            _notificationService = new NotificationService(_guestRatingService, _forumService);

            DrawerMenu.CurrentUser = _currentUser;

            MainFrame.Navigate(new AccommodationOverviewPage(_currentUser, _accommodationService));

            DrawerMenu.HomeClicked += () =>
            {
                MainFrame.Navigate(new AccommodationOverviewPage(_currentUser, _accommodationService));
                CloseDrawer();
            };

            DrawerMenu.ReservationsClicked += () =>
            {
                MainFrame.Navigate(new GuestReservationsPage(
                    _currentUser,
                    _reservationService,
                    _ratingService,
                    _reschedulingService,
                     _notificationService));
                CloseDrawer();
            };

            DrawerMenu.FlexibleClicked += () =>
            {
                MainFrame.Navigate(new FlexibleSearchPage(_currentUser, _accommodationService, _reservationService));
                CloseDrawer();
            };


            DrawerMenu.ReviewsClicked += () =>
            {
                MainFrame.Navigate(new GuestReviewsPage(
                    _currentUser,
                    _reviewsService));   
                CloseDrawer();
            };


            DrawerMenu.ForumsClicked += () =>
            {
                MainFrame.Navigate(new ForumPage(_currentUser, _forumService));
                CloseDrawer();
            };



            DrawerMenu.LogoutClicked += () =>
            {
                App.CurrentUser = null;
                var signIn = new BookingApp.View.SignInForm();
                signIn.Show();
                this.Close();
            };

        }

        public void OpenDrawer()
        {
            DrawerMenu.Visibility = Visibility.Visible;
            DrawerOverlay.Visibility = Visibility.Visible;
        }

        public void CloseDrawer()
        {
            DrawerMenu.Visibility = Visibility.Collapsed;
            DrawerOverlay.Visibility = Visibility.Collapsed;
        }

        private void CloseDrawer_Click(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            CloseDrawer();
        }
    }
}
