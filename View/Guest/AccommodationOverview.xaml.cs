using BookingApp.Domain.IRepositories;
using BookingApp.Domain.Models;
using BookingApp.Repositories;
using BookingApp.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Xml.Linq;

namespace BookingApp.View.Guest
{
    public partial class AccommodationOverview : Window
    {
        private readonly User _currentUser;
        private readonly AccommodationService _accommodationService;
        private List<Accommodation> _allAccommodations;

        public AccommodationOverview(User user, AccommodationService service)
        {
            InitializeComponent();
            _currentUser = user ?? throw new ArgumentNullException(nameof(user));
            _accommodationService = service ?? throw new ArgumentNullException(nameof(service));

            CheckNotifications();

            LoadAccommodations();
        }

        private void CheckNotifications()
        {
            IAccommodationReservationRepository reservationRepo = new AccommodationReservationRepository();
            IReservationReschedulingRequestRepository resRepo = new ReservationReschedulingRequestRepository();
            var reschedulingService = new ReservationReschedulingRequestService(resRepo, reservationRepo);

            var requests = reschedulingService.GetRequestsForGuest(_currentUser.Id);

            bool hasNewResponse = requests.Any(r =>
                (r.Status == "Approved" || r.Status == "Declined") && !r.GuestNotified);

            if (hasNewResponse)
            {
                MessageBox.Show(
                    this,
                    "The owner has responded to your rescheduling request.\nYou can view details in the Reservations section.",
                    "Notification",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information
                );

                foreach (var req in requests.Where(r => (r.Status == "Approved" || r.Status == "Declined") && !r.GuestNotified))
                {
                    req.GuestNotified = true;
                    reschedulingService.UpdateRequest(req);
                }
            }
        }


        private void LoadAccommodations()
        {
            _allAccommodations = _accommodationService.GetAllAccommodations();
            ShowAccommodations(_allAccommodations);
        }

        private void ShowAccommodations(List<Accommodation> accommodations)
        {
            List<AccommodationCard> cards = new List<AccommodationCard>();

            foreach (Accommodation a in accommodations)
            {
                AccommodationCard card = new AccommodationCard();
                card.Name = a.Name;
                card.Location = a.Location.City + ", " + a.Location.Country;
                card.Type = a.Type.ToString();
                card.MaxGuests = a.MaxGuests;

                if (a.Images != null && a.Images.Any())
                {
                    card.ImagePath = "../../" + a.Images.First().Path;
                }
                else
                {
                    card.ImagePath = "../../placeholder.png";
                }

                cards.Add(card);
            }

            AccommodationList.ItemsSource = cards;
        }


        private void Search_Click(object sender, RoutedEventArgs e)
        {
            string name = txtName.Text;
            string city = txtCity.Text;
            string country = txtCountry.Text;
            string selectedType = (cbType.SelectedItem as ComboBoxItem)?.Content.ToString();

            if (selectedType == "Any")
                selectedType = null;

            int? guests = int.TryParse(txtGuestsNumber.Text, out var g) ? g : null;
            int? days = int.TryParse(txtReservationDays.Text, out var d) ? d : null;

            var filtered = _accommodationService.SearchAccommodations(name, city, country, selectedType, guests, days);
            ShowAccommodations(filtered);
        }


        private void Logout_Click(object sender, RoutedEventArgs e)
        {
            App.CurrentUser = null;
            var signIn = new SignInForm();
            signIn.Show();
            Close();
        }

        private class AccommodationCard
        {
            public string Name { get; set; }
            public string Location { get; set; }
            public string Type { get; set; }
            public int MaxGuests { get; set; }
            public string ImagePath { get; set; }
        }

        private void AccommodationCard_Click(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            
            var border = sender as Border;
            if (border == null) return;

            var card = border.DataContext as AccommodationCard;
            if (card == null) return;

            var accommodation = _allAccommodations.FirstOrDefault(a => a.Name == card.Name);
            if (accommodation == null) return;

            IAccommodationReservationRepository repo = new AccommodationReservationRepository();
            var service = new AccommodationReservationService(repo);
            var bookWindow = new AccommodationBooking(accommodation, _currentUser, service);
            bookWindow.ShowDialog();
        }

        private void Reservations_Click(object sender, RoutedEventArgs e)
        {
            IAccommodationReservationRepository repo = new AccommodationReservationRepository();
            var service = new AccommodationReservationService(repo);
            IAccommodationRatingRepository rateRepo = new AccommodationRatingRepository();
            var rateService = new AccommodationRatingService(rateRepo);
            IReservationReschedulingRequestRepository resRepo = new ReservationReschedulingRequestRepository();
            var resService= new ReservationReschedulingRequestService(resRepo, repo);
            var reservationsWindow = new GuestReservations(_currentUser, service, rateService, resService);
            reservationsWindow.ShowDialog();
        }

        private void Reviews_Click(object sender, RoutedEventArgs e)
        {
            IAccommodationRatingRepository accommodationRatingRepository = new AccommodationRatingRepository();
            IGuestRatingRepository guestRatingRepository = new GuestRatingRepository();
            IUserRepository userRepository = new UserRepository();
            IAccommodationRepository accommodationRepository = new AccommodationRepository();

            var service = new GuestReviewsService(accommodationRatingRepository, guestRatingRepository, userRepository, accommodationRepository);
            var reviewsWindow = new GuestReviews(_currentUser, service);
            reviewsWindow.ShowDialog();
            
        }
    }
}
