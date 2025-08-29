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
using System.Windows.Navigation;
using System.Windows.Shapes;
using BookingApp.Domain.IRepositories;
using BookingApp.Domain.Models;
using BookingApp.Services;

namespace BookingApp.View.Guide
{
    /// <summary>
    /// Interaction logic for FinishedTours.xaml
    /// </summary>
    public partial class FinishedToursWindow : UserControl
    {


        public User LoggedInUser { get; set; }

        private readonly TourService _tourService;
        private MainWindowGuide _mainWindow;

        public ObservableCollection<Tour> FinishedTours { get; set; }
        public Tour SelectedFinishedTour { get; set; }
        private readonly TourReviewService _tourReviewService;

        public FinishedToursWindow(MainWindowGuide mainWindow)
        {
            InitializeComponent();
            DataContext = this;
            _mainWindow = mainWindow;   
            LoggedInUser = _mainWindow.LoggedInUser;

            _tourService = new TourService(Injector.Injector.CreateInstance<ITourRepository>());
            _tourReviewService = new TourReviewService(Injector.Injector.CreateInstance<ITourReviewRepository>());


            FinishedTours = _tourService.GetFinishedTours(LoggedInUser);

        }



        void Update()
        {

            FinishedTours.Clear();
            foreach (var tour in _tourService.GetFinishedTours(LoggedInUser))
            {
                FinishedTours.Add(tour);
            }
        }

        private void ShowReviews_Click(object sender, RoutedEventArgs e)
        {

            if (SelectedFinishedTour == null)
            {
                MessageBox.Show("Please select a finished tour first.");
                return;
            }

            var (allReviews, allTourists, keypoints, allReservations) =
                _tourReviewService.GetTourReviewsData(SelectedFinishedTour);

            var reviewWindow = new TourReviewGuide(
                allReviews, allTourists, keypoints, allReservations, SelectedFinishedTour.Id);

            reviewWindow.ShowDialog();
            Update();

        }

        private void UpcomingTours_Click(object sender, RoutedEventArgs e)
        {
            _mainWindow.MainContent.Content = new UpcomingToursWindow(_mainWindow);

        }
    }
}
