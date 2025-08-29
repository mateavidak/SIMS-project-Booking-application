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
using BookingApp.View.Owner;

namespace BookingApp.View.Guide
{
    /// <summary>
    /// Interaction logic for UpcomingTours.xaml
    /// </summary>
    public partial class UpcomingToursWindow : UserControl
    {
        public ObservableCollection<Tour> UpcomingTours { get; set; }
        public Tour SelectedUpcomingTour { get; set; }
        private MainWindowGuide _mainWindow;
        private User LoggedInUser;
        private readonly TourService _tourService;
        private readonly TourStartTimeService _tourStartTimeService;
        public UpcomingToursWindow( MainWindowGuide mainWindow)
        {

            InitializeComponent();
            _mainWindow = mainWindow;

            LoggedInUser=_mainWindow.LoggedInUser;  
            DataContext = this;
            _tourService = new TourService(Injector.Injector.CreateInstance<ITourRepository>());

            UpcomingTours = _tourService.GetUpcomingTours(LoggedInUser);
            _tourStartTimeService = new TourStartTimeService(Injector.Injector.CreateInstance<ITourStartTimeRepository>(),Injector.Injector.CreateInstance<ITourRepository>());


        }

        void Update()
        {
            UpcomingTours.Clear();
            foreach (var tour in _tourService.GetUpcomingTours(LoggedInUser))
            {
                UpcomingTours.Add(tour);
            }
        }


        private void FinishedTours_Click(object sender, RoutedEventArgs e)
        {
            _mainWindow.MainContent.Content = new FinishedToursWindow(_mainWindow);


        }
        private void AddTour_Click(object sender, RoutedEventArgs e)
        {
            CreateTour createTourForm = new CreateTour(LoggedInUser);
            createTourForm.ShowDialog();
            Update();

        }

        private void TourDateTextBlock_Loaded(object sender, RoutedEventArgs e)
        {
            if (sender is TextBlock tb && tb.DataContext is Tour tour)
            {
                var dates = tour.TourStartTimes
                    .Where(st => st.DateStart >= DateTime.Today)
                    .OrderBy(st => st.DateStart)
                    .ToList();

                if (dates.Count == 0) return;

                var displayDate = dates[0].DateStart.Date == DateTime.Today && dates.Count > 1
                    ? dates[1].DateStart
                    : dates[0].DateStart;

                tb.Text = displayDate.ToString("dd.MM.yyyy");
            }
        }
        private void CancelTour_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (SelectedUpcomingTour == null)
                {
                    MessageBox.Show("Please select a tour first.", "Cancel tour",
                        MessageBoxButton.OK, MessageBoxImage.Information);
                    return;
                }

                var upcomingStarts = _tourStartTimeService
                    .GetUpcomingCancelableStarts(SelectedUpcomingTour, DateTime.Now);

                if (upcomingStarts.Count == 0)
                {
                    MessageBox.Show("This tour has no upcoming starts.", "Cancel tour",
                        MessageBoxButton.OK, MessageBoxImage.Information);
                    return;
                }

                var selectedStart = PickStartTime(upcomingStarts);
                if (selectedStart == null) return;

                var deleted = _tourService.CancelUpcomingTour(SelectedUpcomingTour, selectedStart);
                Update();

                MessageBox.Show(
                    deleted ? "Tour cancelled successfully." : "Tour could not be cancelled.",
                    "Cancel tour",
                    MessageBoxButton.OK,
                    deleted ? MessageBoxImage.Information : MessageBoxImage.Warning
                );
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(ex.Message, "Cannot cancel tour", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }


        private TourStartTime? PickStartTime(IReadOnlyList<TourStartTime> upcomingStarts)
        {
            var selectWindow = new CancelTour(upcomingStarts.ToList());
            return selectWindow.ShowDialog() == true ? selectWindow.SelectedStart : null;
        }
    }

}