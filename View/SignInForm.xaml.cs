using BookingApp.Domain.IRepositories;
using BookingApp.Domain.Models;
using BookingApp.Repositories;
using BookingApp.Services;
using BookingApp.View.Guest;
using BookingApp.View.Guide;
using BookingApp.View.Owner;
using BookingApp.View.Tourist;
using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows;

namespace BookingApp.View
{
    public partial class SignInForm : Window, INotifyPropertyChanged
    {
        private readonly UserService _userService;

        private string _username;
        public string Username
        {
            get => _username;
            set { if (value != _username) { _username = value; OnPropertyChanged(); } }
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));

        public SignInForm()
            : this(BuildUserService())
        { }

        public SignInForm(UserService userService)
        {
            InitializeComponent();
            DataContext = this;
            _userService = userService ?? throw new ArgumentNullException(nameof(userService));
        }

        private static UserService BuildUserService()
        {
            IUserRepository userRepo = new UserRepository();
            return new UserService(userRepo);
        }

        private void SignIn(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(Username) || string.IsNullOrWhiteSpace(txtPassword.Password))
            {
                MessageBox.Show("Please enter username and password.");
                return;
            }

            var user = _userService.GetByUsername(Username);
            if (user is null)
            {
                MessageBox.Show("Wrong username!");
                return;
            }

            if (!string.Equals(user.Password, txtPassword.Password))
            {
                MessageBox.Show("Wrong password!");
                return;
            }
            App.CurrentUser = user;
            NavigateTo(user);
        }

        private void NavigateTo(User user)
        {
            Window w = user.Type switch
            {
                UserType.Owner => BuildOwnerWindow(user),
                UserType.Guest => BuildGuestWindow(user),
                UserType.Guide => new MainWindowGuide(user),
                UserType.Tourist => new NavigationWindow(user),
                _ => new CommentsOverview(user)
            };

            Application.Current.MainWindow = w;
            w.Show();

            Close();
        }

        private static OwnerMainService BuildOwnerService()
        {
            var accommodationService = new AccommodationService(new AccommodationRepository());
            var locationService = new LocationService(new LocationRepository());
            var guestRatingService = new GuestRatingService(new GuestRatingRepository(), new AccommodationReservationRepository());
            var guestReviewService = new GuestReviewService(new AccommodationRatingRepository(), new AccommodationRepository(), new AccommodationReservationRepository());
            var reservationService = new AccommodationReservationService(new AccommodationReservationRepository());
            var reschedulingService = new ReservationReschedulingRequestService(new ReservationReschedulingRequestRepository(), new AccommodationReservationRepository());
            var imageService = new ImageService(new ImageRepository());
            var notificationService = new NotificationService(guestRatingService);
            var statisticsService = new StatisticsService(reservationService, accommodationService,reschedulingService);
            var forumService = new ForumService(new ForumRepository(), new ForumCommentRepository(), new AccommodationRepository(), new LocationRepository(), new AccommodationReservationRepository(), notificationService);
            notificationService.SetForumService(forumService);

            return new OwnerMainService(
                accommodationService,
                locationService,
                guestRatingService,
                guestReviewService,
                reschedulingService,
                reservationService,
                imageService,
                notificationService,
                statisticsService,
                forumService
            );
        }

        private static Window BuildOwnerWindow(User user)
        {
            return new MainWindow(user, BuildOwnerService());
        }

        private static Window BuildGuestWindow(User user)
        {
            var accommodationRepo = new AccommodationRepository();
            var reservationRepo = new AccommodationReservationRepository();
            var ratingRepo = new AccommodationRatingRepository();
            var reschedulingRepo = new ReservationReschedulingRequestRepository();
            var guestRatingRepo = new GuestRatingRepository();    
            var userRepo = new UserRepository();
            var forumRepo = new ForumRepository();
            var locationRepo = new LocationRepository();
            var forumCommentRepo = new ForumCommentRepository();

            var accommodationService = new AccommodationService(accommodationRepo);
            var reservationService = new AccommodationReservationService(reservationRepo);
            var ratingService = new AccommodationRatingService(ratingRepo);
            var reschedulingService = new ReservationReschedulingRequestService(reschedulingRepo, reservationRepo);

            var reviewsService = new GuestReviewsService(
                ratingRepo,        
                guestRatingRepo,  
                userRepo,         
                accommodationRepo  
            );
            var locationService = new LocationService(locationRepo);
            var guestRatingService = new GuestRatingService(guestRatingRepo, reservationRepo);
            var notificationService = new NotificationService(guestRatingService);

            var forumService = new ForumService(
                            forumRepo,
                            forumCommentRepo,
                            accommodationRepo,
                            locationRepo,
                            reservationRepo,
                            notificationService
                        );
            var forumCommentService = new ForumCommentService(forumCommentRepo);

            return new MobileAppWindow(
                user,
                accommodationService,
                reservationService,
                ratingService,
                reschedulingService,
                reviewsService,
                guestRatingService,
                forumService,
                locationService
            );
        }

        private void SignUpView(object sender, RoutedEventArgs e)
        {
            var signUpForm = new SignUpForm();
            signUpForm.Show();
            Close();
        }
    }
}
