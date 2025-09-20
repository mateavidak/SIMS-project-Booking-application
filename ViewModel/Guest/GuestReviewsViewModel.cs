using BookingApp.Domain.Models;
using BookingApp.Services;
using BookingApp.ViewModel.Tourist;
using System;
using System.Collections.ObjectModel;
using System.Windows;

namespace BookingApp.View.Guest
{
    public class GuestReviewsViewModel : BaseViewModel
    {
        private readonly User _currentUser;
        private readonly GuestReviewsService _guestReviewService;
        private readonly Window _window;

        public ObservableCollection<object> Reviews { get; set; } = new();

        private Visibility _infoVisibility = Visibility.Collapsed;
        public Visibility InfoVisibility
        {
            get => _infoVisibility;
            set { _infoVisibility = value; OnPropertyChanged(); }
        }

        public GuestReviewsViewModel(User user, GuestReviewsService service, Window window)
        {
            _currentUser = user ?? throw new ArgumentNullException(nameof(user));
            _guestReviewService = service ?? throw new ArgumentNullException(nameof(service));
            _window = window;

            LoadGuestReviews();
        }

        private void LoadGuestReviews()
        {
            var displayList = _guestReviewService.GetGuestReviews(_currentUser);

            Reviews.Clear();

            if (displayList.Count > 0)
            {
                foreach (var review in displayList)
                    Reviews.Add(review);

                InfoVisibility = Visibility.Collapsed;
            }
            else
            {
                InfoVisibility = Visibility.Visible;
            }
        }
    }
}
