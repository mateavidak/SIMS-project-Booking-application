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
using BookingApp.Domain.IRepositories;
using BookingApp.Domain.Models;
using BookingApp.Repositories;
using BookingApp.Services;
using Microsoft.Win32;

namespace BookingApp.View.Guide
{
    /// <summary>
    /// Interaction logic for TourFollowLive.xaml
    /// </summary>
    /// 
    public partial class TourFollowLive : Window
    {
        public Tour Tour;
        public TourStartTime TourStartTime;
        public ObservableCollection<KeyPoint> Keypoints { get; set; }
        public ObservableCollection<Tourists> Tourists { get; set; }
        private int currentKeypointIndex = 1;
        private readonly TourService _tourService;
        public ObservableCollection<KeyPoint> TrackingKeypoints { get; set; }

        public TourFollowLive(Tour tour, TourStartTime tourStartTime)
        {
            InitializeComponent();
            _tourService = new TourService(Injector.Injector.CreateInstance<ITourRepository>());

            Tour = tour;
            TourStartTime = tourStartTime;

            Keypoints = _tourService.LoadKeypoints(Tour);
            Tourists = _tourService.LoadTourists(Tour);
           // TrackingKeypoints = _tourService.LoadTrackingKeypoints(Tour); 

            DataContext = this;
        }

        private void KeypointCheckBox_Click(object sender, RoutedEventArgs e)
        {
            var checkBox = sender as CheckBox;
            var item = (KeyPoint)checkBox.DataContext;

            if (!_tourService.TryVisitKeypoint(Keypoints, ref currentKeypointIndex, item))
            {
                MessageBox.Show("You have to follow the order!");
                checkBox.IsChecked = false;
            }

            /*var trackingPoint = TrackingKeypoints.FirstOrDefault(kp => kp.Id == item.Id);
            if (trackingPoint != null)
            {
                trackingPoint.IsVisited = true;
               
            }*/
            var trackingPoint = TrackingKeypoints.FirstOrDefault(kp => kp.Id == item.Id);
            if (trackingPoint != null)
            {
                trackingPoint.IsVisited = true;
                _tourService.SaveKeypointVisit(trackingPoint); 
            }
        }

        private void TouristCheckBox_Checked(object sender, RoutedEventArgs e)
        {
            var checkBox = sender as CheckBox;
            var tourist = (Tourists)checkBox.DataContext;

            _tourService.MarkTouristArrivedt(tourist, Keypoints);

        }


        private void EndTourButton_Click(object sender, RoutedEventArgs e)
        {
            if (!_tourService.CanEndTour(Keypoints))
            {
                MessageBox.Show("Not all keypoints are visited.", "Warning", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            _tourService.EndTour(TourStartTime);
            MessageBox.Show("Tour ended.", "Notification", MessageBoxButton.OK, MessageBoxImage.Information);
            Close();
        }

        private void EndTourEarlyButton_Click(object sender, RoutedEventArgs e)
        {
            if (_tourService.CanEndTour(Keypoints))
            {
                MessageBox.Show("This is not an emergency", "Warning", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var result = MessageBox.Show("Do you want to end tour in emergency?", "Ending tour", MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (result == MessageBoxResult.Yes)
            {
                _tourService.EndTour(TourStartTime);
                MessageBox.Show("Tour ended.", "Notification", MessageBoxButton.OK, MessageBoxImage.Information);
                Close();
            }
        }

    }
}
