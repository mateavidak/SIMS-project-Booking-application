using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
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
using BookingApp.DTO;
using BookingApp.Model;
using BookingApp.Repository;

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

        public GuideMainWindow(User user)
        {
            InitializeComponent();
            DataContext = this;
            LoggedInUser = user;
            _tourRepository = new TourRepository();
            Tours = new ObservableCollection<Tour>(_tourRepository.GetByUser(user));
            TodayTours = new ObservableCollection<Tour>(
    Tours.Where(t => t.TourStartTimes.Any(d => d.DateStart == DateTime.Today)));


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

            if (todayStartTime.Started)
            {
                MessageBox.Show("Tour already started");
                return;
            }

            if(todayStartTime.Finished) {
               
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
        }
    }
}
