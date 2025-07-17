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
using BookingApp.Model;
using BookingApp.Repository;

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
        private int currentKeypointIndex = 0;

        public TourFollowLive(Tour tour, TourStartTime tourStartTime)
        {
            InitializeComponent();
            Tour = tour;
            TourStartTime = tourStartTime;


            Keypoints = new ObservableCollection<KeyPoint>(Tour.Keypoints);

            
            Tourists = new ObservableCollection<Tourists>(
                new TourReservationRepository().GetAll()
                    .Where(r => r.TourId == tour.Id)
                    .SelectMany(r => r.Turisti)
                    .Select(t =>
                    {
                        var keypoint = Tour.Keypoints.FirstOrDefault(k => k.Id == t.JoinedKeyPoint);
                        t.JoinedKeyPointName = keypoint != null ? keypoint.Name : "Unknown";
                        return t;
                    })
            );
            Keypoints[0].IsVisited = true;
            currentKeypointIndex = 1;

            DataContext = this;
        }

        private void KeypointCheckBox_Click(object sender, RoutedEventArgs e)
        {
            var checkBox = sender as CheckBox;
            var item = (KeyPoint)checkBox.DataContext;

            int index = Keypoints.IndexOf(item);

            if (item.IsVisited && checkBox.IsChecked == false)
            {
                checkBox.IsChecked = true;
                return;
            }

            if (index == currentKeypointIndex && checkBox.IsChecked == true)
            {
                item.IsVisited = true;
                currentKeypointIndex++;
            }

            else
            {
                MessageBox.Show("You have to follow the order!");
                checkBox.IsChecked = false;
            }
        }

        private void TouristCheckBox_Checked(object sender, RoutedEventArgs e)
        {
            var checkBox = sender as CheckBox;
            var tourist = (Tourists)checkBox.DataContext;

            if (checkBox.IsChecked == true)
            {
                tourist.HasArrived = true;

                var currentKeypoint = Keypoints[currentKeypointIndex - 1];
                tourist.JoinedKeyPoint = currentKeypoint.Id;
                tourist.JoinedKeyPointName = currentKeypoint.Name;
            }
        }

        private void Window_Closing(object sender, System.ComponentModel.CancelEventArgs e)
        {
            if (TourStartTime.Started == true)
            {
                MessageBox.Show("You must end tour first!", "Warning", MessageBoxButton.OK, MessageBoxImage.Warning);

                e.Cancel = true;
            }
        }

        private void EndTourButton_Click(object sender, RoutedEventArgs e)
        {
            if (!Keypoints.All(kp => kp.IsVisited))
            {
                MessageBox.Show("Not all keypoints are visited.", "Warning", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            EndTour();
        }

        private void EndTourEarlyButton_Click(object sender, RoutedEventArgs e)
        {
            
             if (Keypoints.All(kp => kp.IsVisited))
                {
                    MessageBox.Show("This is not an emergency", "Warning", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
             var result = MessageBox.Show("Do you want to end tour in emergency?", "Ending tour", MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (result == MessageBoxResult.Yes)
            {
                EndTour();
            }
        }

        private void EndTour()
        {
            TourStartTime.Finished = true;
            TourStartTime.Started = false;

            var tourStartTimeRepository = new TourStartTimeRepository();
            tourStartTimeRepository.Update(TourStartTime);

            MessageBox.Show("Tour ended.", "Notificiation", MessageBoxButton.OK, MessageBoxImage.Information);

            this.Close();
        }

    }
}
