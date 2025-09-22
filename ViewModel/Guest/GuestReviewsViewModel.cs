using BookingApp.Domain.Models;
using BookingApp.Services;
using BookingApp.Services.DTO;
using BookingApp.ViewModel.Guide;
using BookingApp.ViewModel.Tourist;
using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace BookingApp.View.Guest
{
    public class GuestReviewsViewModel : BaseViewModel
    {
        private readonly User _currentUser;
        private readonly GuestReviewsService _guestReviewService;
        private readonly Page _page;
        public User CurrentUser => _currentUser;
        public ObservableCollection<GuestReviewsDTO> Reviews { get; set; } = new();

        private Visibility _infoVisibility = Visibility.Collapsed;
        public Visibility InfoVisibility
        {
            get => _infoVisibility;
            set { _infoVisibility = value; OnPropertyChanged(); }
        }

        private double _averageRating;
        public double AverageRating
        {
            get => _averageRating;
            set { _averageRating = value; OnPropertyChanged(); }
        }

        private int _totalReviews;
        public int TotalReviews
        {
            get => _totalReviews;
            set { _totalReviews = value; OnPropertyChanged(); }
        }

        public ICommand GenerateReportCommand { get; }
        public ICommand OpenDrawerCommand { get; }

        public GuestReviewsViewModel(User user, GuestReviewsService service, Page page)
        {
            _currentUser = user ?? throw new ArgumentNullException(nameof(user));
            _guestReviewService = service ?? throw new ArgumentNullException(nameof(service));
            _page = page ?? throw new ArgumentNullException(nameof(page));

            GenerateReportCommand = new RelayCommand<object?>(_ => MessageBox.Show("TODO: Generate PDF report"));


            OpenDrawerCommand = new RelayCommand<object?>(_ =>
            {
                var window = Application.Current.MainWindow as MobileAppWindow;
                if (window != null)
                    window.OpenDrawer();
            });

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

                AverageRating = Reviews.Average(r => (r.Cleanliness + r.RuleCompliance) / 2.0);
                TotalReviews = Reviews.Count;

                InfoVisibility = Visibility.Collapsed;
            }
            else
            {
                AverageRating = 0;
                TotalReviews = 0;
                InfoVisibility = Visibility.Visible;
            }
        }
    }
}
