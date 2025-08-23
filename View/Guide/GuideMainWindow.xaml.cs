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
using BookingApp.Domain.Models;
using BookingApp.Repositories;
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

        private readonly TourRepository _tourRepository;

        public ObservableCollection<Tour> FinishedTours { get; set; }
        public Tour SelectedFinishedTour { get; set; }


        public GuideMainWindow(User user)
        {
            InitializeComponent();
            DataContext = this;
            LoggedInUser = user;
            _tourRepository = new TourRepository();
            Tours = new ObservableCollection<Tour>(_tourRepository.GetByUser(user));
            TodayTours = new ObservableCollection<Tour>(
    Tours.Where(t => t.TourStartTimes.Any(d => d.DateStart == DateTime.Today)));
            FinishedTours = new ObservableCollection<Tour>();
            Update();

        }



        void Update()
        {
            Tours.Clear();
            foreach (var tour in _tourRepository.GetByUser(LoggedInUser))
            {
                Tours.Add(tour);
            }

            TodayTours.Clear();
            foreach (var tour in Tours.Where(t => t.TourStartTimes.Any(d => d.DateStart == DateTime.Today)))
            {
                TodayTours.Add(tour);
            }

            FinishedTours.Clear();
            foreach (var tour in Tours)
            {
                if (tour.TourStartTimes.Any(st => st.Finished))
                {
                    FinishedTours.Add(tour);
                }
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
                    _tourRepository.Delete(SelectedTour);
                    Tours.Remove(SelectedTour);
                    Update();
                }
            }
        }

        private void StartTour_Click(object sender, RoutedEventArgs e)
        {
            if (SelectedTodayTour == null)
            {
                MessageBox.Show("Please select tour.");
                return;
            }
            TourStartTime todayStartTime = SelectedTodayTour.TourStartTimes
        .First(t => t.DateStart.Date == DateTime.Today);

            var tourStartTimeRepository = new TourStartTimeRepository();
            var allStartTimes = tourStartTimeRepository.GetAll();

            bool guideAlreadyActive = allStartTimes.Any(t =>
                t.TourId != todayStartTime.TourId &&
                t.Started && !t.Finished &&
                _tourRepository.GetById(t.TourId)?.GuideId == LoggedInUser.Id);

            if (guideAlreadyActive)
            {
                MessageBox.Show("You can't start two tours at the same time.");
                return;
            }



            if (todayStartTime.Finished)
            {

                MessageBox.Show("Tour already finished");
                return;
            }

            if (todayStartTime.EmptySpots == SelectedTodayTour.MaxTourists)
            {
                MessageBox.Show("You have no reservations");
                return;
            }

            todayStartTime.Started = true;
            tourStartTimeRepository.Update(todayStartTime);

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

            var reviewRepo = new TourReviewRepository();
            var touristRepo = new TouristRepository();
            var reservRepo = new TourReservationRepository();

            var allReviews = reviewRepo.GetAll();
            var allTourists = touristRepo.GetAll(); 

            var keypoints = SelectedFinishedTour.Keypoints.ToList();
            var allReservations = reservRepo.GetAll();

            int currentTourId = SelectedFinishedTour.Id;


            var reviewWindow = new TourReviewGuide(allReviews, allTourists,keypoints,allReservations,currentTourId);
            reviewWindow.ShowDialog();
            Update();

        }

        private void Statistics_Click(object sender, RoutedEventArgs e)
        {
            TourStatistics t = new TourStatistics();
            t.Show();
        }
    }
}
