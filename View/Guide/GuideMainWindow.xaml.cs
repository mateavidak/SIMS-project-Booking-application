using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Net.WebSockets;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using BookingApp.Domain.IRepositories;
using BookingApp.Domain.Models;
using BookingApp.Repositories;
using BookingApp.Services;
using BookingApp.Services.DTO;


namespace BookingApp.View.Guide
{
    /// <summary>
    /// Interaction logic for GuideMainWindow.xaml
    /// </summary>
    public partial class GuideMainWindow : Window
    {
        public static ObservableCollection<Tour> Tours { get; set; }
        public ObservableCollection<Tour> TodayTours { get; set; }


        public Tour SelectedTour { get; set; }

        public Tour SelectedTodayTour { get; set; }

        public User LoggedInUser { get; set; }

        private readonly TourService _tourService;

        public ObservableCollection<Tour> FinishedTours { get; set; }
        public Tour SelectedFinishedTour { get; set; }


        public GuideMainWindow(User user)
        {
            InitializeComponent();
            DataContext = this;
            LoggedInUser = user;

            _tourService = new TourService(Injector.Injector.CreateInstance<ITourRepository>());

            Tours = _tourService.GetToursByGuide(user);
            TodayTours = _tourService.GetTodayTours(user);
            FinishedTours = _tourService.GetFinishedTours(user);

        }



        void Update()
        {
            Tours.Clear();
            foreach (var tour in _tourService.GetToursByGuide(LoggedInUser))
            {
                Tours.Add(tour);
            }

            TodayTours.Clear();
            foreach (var tour in _tourService.GetTodayTours(LoggedInUser))
            {
                TodayTours.Add(tour);
            }

            FinishedTours.Clear();
            foreach (var tour in _tourService.GetFinishedTours(LoggedInUser))
            {
                FinishedTours.Add(tour);
            }
        }


        private void AddTour_Click(object sender, RoutedEventArgs e)
        {
            CreateTour createTourForm = new CreateTour(LoggedInUser);
            createTourForm.ShowDialog();
            Update();

        }


        private void DeleteTour_Click(object sender, RoutedEventArgs e)
        {
            if (SelectedTour != null)
            {
                MessageBoxResult result = MessageBox.Show("Are you sure?", "Delete tour",
                    MessageBoxButton.YesNo, MessageBoxImage.Question);
                if (result == MessageBoxResult.Yes)
                {
                    _tourService.DeleteTour(SelectedTour);
                    Update();
                }
            }
        }

        private void StartTour_Click(object sender, RoutedEventArgs e)
        {
            if (!_tourService.CanStartTour(LoggedInUser, SelectedTodayTour, out string message))
            {
                MessageBox.Show(message);
                return;
            }

            var todayStartTime = _tourService.StartTour(SelectedTodayTour);

            TourFollowLive tourFollow = new TourFollowLive(SelectedTodayTour, todayStartTime);
            tourFollow.Show();
            Update();
        }

        private void ShowReviews_Click(object sender, RoutedEventArgs e)
        {

            if (SelectedFinishedTour == null)
            {
                MessageBox.Show("Please select a finished tour first.");
                return;
            }

            var (allReviews, allTourists, keypoints, allReservations) =
                _tourService.GetTourReviewsData(SelectedFinishedTour);

            var reviewWindow = new TourReviewGuide(
                allReviews, allTourists, keypoints, allReservations, SelectedFinishedTour.Id);

            reviewWindow.ShowDialog();
            Update();

        }

        private void Statistics_Click(object sender, RoutedEventArgs e)
        {
            TourStatistics t = new TourStatistics();
            t.Show();
        }

        private void Logout_Click(object sender, RoutedEventArgs e)
        {
            App.CurrentUser = null;
            var signIn = new SignInForm();
            signIn.Show();
            Close();
        }
    }
}
