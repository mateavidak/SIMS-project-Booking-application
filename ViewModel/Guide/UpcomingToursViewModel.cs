using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Windows;
using BookingApp.Domain.IRepositories;
using BookingApp.Domain.Models;
using BookingApp.Services;
using BookingApp.View.Guide; 
using BookingApp.ViewModel.Guide; 

namespace BookingApp.ViewModel.Guide
{
    public class UpcomingToursViewModel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler PropertyChanged;

        public User LoggedInUser { get; }

        private readonly TourService _tourService;
        private readonly TourStartTimeService _tourStartTimeService;

        private ObservableCollection<Tour> _upcomingTours;
        public ObservableCollection<Tour> UpcomingTours
        {
            get => _upcomingTours;
            set { _upcomingTours = value; OnPropertyChanged(nameof(UpcomingTours)); }
        }

        private Tour _selectedUpcomingTour;
        public Tour SelectedUpcomingTour
        {
            get => _selectedUpcomingTour;
            set
            {
                if (_selectedUpcomingTour != value)
                {
                    _selectedUpcomingTour = value;
                    OnPropertyChanged(nameof(SelectedUpcomingTour));
                    CancelTourCommand?.RaiseCanExecuteChanged();
                    ShowInfo?.RaiseCanExecuteChanged();
                }
            }
        }

        public RelayCommand AddTourCommand { get; }
        public RelayCommand CancelTourCommand { get; }
        public RelayCommand ShowInfo { get; }

        public UpcomingToursViewModel(User user)
        {
            LoggedInUser = user ?? throw new ArgumentNullException(nameof(user));

            _tourService = new TourService(Injector.Injector.CreateInstance<ITourRepository>());
            _tourStartTimeService = new TourStartTimeService(
                Injector.Injector.CreateInstance<ITourStartTimeRepository>(),
                Injector.Injector.CreateInstance<ITourRepository>());

            UpcomingTours = _tourService.GetUpcomingTours(LoggedInUser);

            AddTourCommand = new RelayCommand(AddTour_Execute);
            CancelTourCommand = new RelayCommand(CancelTour_Execute, () => SelectedUpcomingTour != null);
            ShowInfo = new RelayCommand(ShowInfo_Execute, Can_ShowInfo);

        }

        private void AddTour_Execute()
        {
            var dlg = new CreateTour(LoggedInUser);
            dlg.ShowDialog();
            Refresh();
        }

        private void CancelTour_Execute()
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

                var picker = new CancelTour(upcomingStarts.ToList());
                var ok = picker.ShowDialog() == true;
                if (!ok || picker.SelectedStart == null) return;

                var deleted = _tourService.CancelUpcomingTour(SelectedUpcomingTour, picker.SelectedStart);
                Refresh();

                MessageBox.Show(
                    deleted ? "Tour cancelled successfully." : "Tour could not be cancelled.",
                    "Cancel tour",
                    MessageBoxButton.OK,
                    deleted ? MessageBoxImage.Information : MessageBoxImage.Warning
                );
            
        }
        private bool Can_ShowInfo() => SelectedUpcomingTour != null;

        private void ShowInfo_Execute()
        {
            if (SelectedUpcomingTour == null)
            {
                MessageBox.Show("Select a tour first.");
                return;
            }

            try
            {
                var win = new TourDetailsView(SelectedUpcomingTour);
                win.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString(), "ShowInfo error");
            }
        }

        public void Refresh()
        {
            UpcomingTours.Clear();
            foreach (var t in _tourService.GetUpcomingTours(LoggedInUser))
                UpcomingTours.Add(t);

            CancelTourCommand?.RaiseCanExecuteChanged();
            ShowInfo?.RaiseCanExecuteChanged();
        }

        protected void OnPropertyChanged(string name)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}
