using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows;
using BookingApp.Domain.IRepositories;
using BookingApp.Domain.Models;
using BookingApp.Services;
using BookingApp.View.Guide;

namespace BookingApp.ViewModel.Guide
{
    public class TodaysToursViewModel : INotifyPropertyChanged
    {
        private readonly TourService _tourService;
        public User Guide { get; private set; }

        private ObservableCollection<Tour> _todaysTours;
        public ObservableCollection<Tour> TodaysTours
        {
            get => _todaysTours;
            set { _todaysTours = value; OnPropertyChanged(nameof(TodaysTours)); }
        }

        private Tour _selectedTodayTour;
        public Tour SelectedTodayTour
        {
            get => _selectedTodayTour;
            set
            {
                _selectedTodayTour = value;
                OnPropertyChanged(nameof(SelectedTodayTour));
                StartTour?.RaiseCanExecuteChanged();
                ShowInfo?.RaiseCanExecuteChanged();
            }
        }

        public MyICommand StartTour { get; }
        public MyICommand ShowInfo { get; }

        public event PropertyChangedEventHandler PropertyChanged;

        public TodaysToursViewModel(User guide)
        {
            Guide = guide ?? throw new ArgumentNullException(nameof(guide));
            _tourService = new TourService(Injector.Injector.CreateInstance<ITourRepository>());
            TodaysTours = new ObservableCollection<Tour>(_tourService.GetTodayTours(Guide));

            StartTour = new MyICommand(StartTour_Execute, Can_StartTour);
            ShowInfo = new MyICommand(ShowInfo_Execute, Can_ShowInfo);
        }

        private bool Can_StartTour() => SelectedTodayTour != null;

        private void StartTour_Execute()
        {
            if (SelectedTodayTour == null) return;

            if (!_tourService.CanStartTour(Guide, SelectedTodayTour, out string message))
            {
                MessageBox.Show(message);
                return;
            }

            var todayStartTime = _tourService.StartTour(SelectedTodayTour);
            var follow = new TourFollowLive(SelectedTodayTour, todayStartTime);
            follow.Show();
            Refresh();
        }

        private bool Can_ShowInfo() => SelectedTodayTour != null;

        private void ShowInfo_Execute()
        {
            if (SelectedTodayTour == null)
            {
                MessageBox.Show("Select a tour first.");
                return;
            }

            try
            {
                var win = new BookingApp.View.Guide.TourDetailsView(SelectedTodayTour);
                win.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString(), "ShowInfo error");
            }
        }


        public void Refresh()
        {
            var fresh = _tourService.GetTodayTours(Guide);
            TodaysTours.Clear();
            foreach (var t in fresh) TodaysTours.Add(t);
            StartTour?.RaiseCanExecuteChanged();
            ShowInfo?.RaiseCanExecuteChanged();
        }

        protected virtual void OnPropertyChanged(string prop)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(prop));
    }
}
