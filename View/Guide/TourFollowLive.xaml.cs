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
        public Tour Tour { get; set; }
        public TourStartTime TourStartTime { get; set; }
        public ObservableCollection<KeyPoint> Keypoints { get; set; }
        public ObservableCollection<Tourists> Tourists { get; set; }
        private readonly TourService _tourService;
        private readonly KeyPointService _keyPointService;
        private readonly TouristService _touristService;
        public TourFollowLive(Tour tour, TourStartTime tourStartTime)
        {
            InitializeComponent();
            _tourService = new TourService(Injector.Injector.CreateInstance<ITourRepository>());
            _keyPointService = new KeyPointService(Injector.Injector.CreateInstance<IKeyPointRepository>());
            _touristService=new TouristService(Injector.Injector.CreateInstance<ITouristRepository>()); 

            Tour = tour;
            TourStartTime = tourStartTime;

            Keypoints = _keyPointService.LoadKeypoints(Tour);
            Tourists = _touristService.LoadTourists(Tour, tourStartTime);

            DataContext = this;
        }


        private void KeypointCheckBox_Checked(object sender, RoutedEventArgs e)
        {
            var checkBox = sender as CheckBox;
            var item = (KeyPoint)checkBox.DataContext;

           _keyPointService.MarkVisitKeypoint(item);    

        }

        private void TouristCheckBox_Checked(object sender, RoutedEventArgs e)
        {
            var checkBox = sender as CheckBox;
            var tourist = (Tourists)checkBox.DataContext;

            _touristService.MarkTouristArrived(tourist, Keypoints);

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
                MessageBox.Show("This is not an emergency", "Warning",
                                MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (MessageBox.Show("Do you want to end tour in emergency?", "Ending tour",
                                MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes)
                return;

            _tourService.EndTour(TourStartTime);
            MessageBox.Show("Tour ended.", "Notification",
                            MessageBoxButton.OK, MessageBoxImage.Information);
            Close();
        }

    }
}
