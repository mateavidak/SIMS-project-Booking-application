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
using BookingApp.Services;
using BookingApp.View.Owner;

namespace BookingApp.View.Guide
{
    /// <summary>
    /// Interaction logic for TodaysTours.xaml
    /// </summary>
    public partial class TodaysToursWindow : UserControl
    {
        public ObservableCollection<Tour> TodaysTours { get; set; }


        public User LoggedInUser { get; set; }

        public Tour SelectedTodayTour { get; set; }


        private readonly TourService _tourService;
        private MainWindowGuide _mainWindow;

        public TodaysToursWindow(MainWindowGuide mainWindow)
        {
            InitializeComponent();
            DataContext = this;
            _mainWindow = mainWindow;   
            LoggedInUser = _mainWindow.LoggedInUser;

            _tourService = new TourService(Injector.Injector.CreateInstance<ITourRepository>());

            TodaysTours = _tourService.GetTodayTours(LoggedInUser);

        }

        void Update()
        {
            TodaysTours.Clear();
            foreach (var tour in _tourService.GetTodayTours(LoggedInUser))
            {
                TodaysTours.Add(tour);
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
    }
}
