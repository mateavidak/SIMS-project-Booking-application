using System;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Linq;
using System.Windows;
using BookingApp.Domain.IRepositories;
using BookingApp.Services;
using BookingApp.Services.DTO;

namespace BookingApp.ViewModel.Guide
{
    public class TourFollowLiveViewModel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler PropertyChanged;

        private readonly TourService _tourService;
        private readonly KeyPointService _keyPointService;
        private readonly TouristService _touristService;

        public TourDTO Tour { get; }
        public TourStartTimeDTO TourStartTime { get; }

        public ObservableCollection<KeyPointDTO> Keypoints { get; }
        public ObservableCollection<TouristDTO> Tourists { get; }

        public RelayCommand<KeyPointDTO> VisitKeypointCommand { get; }
        public RelayCommand<TouristDTO> ToggleTouristArrivedCommand { get; }
        public RelayCommand EndTourCommand { get; }
        public RelayCommand EndTourEmergencyCommand { get; }

        public TourFollowLiveViewModel(TourDTO tour, TourStartTimeDTO tourStartTime)
        {
            Tour = tour ?? throw new ArgumentNullException(nameof(tour));
            TourStartTime = tourStartTime ?? throw new ArgumentNullException(nameof(tourStartTime));

            _tourService = new TourService(Injector.Injector.CreateInstance<ITourRepository>());
            _keyPointService = new KeyPointService(Injector.Injector.CreateInstance<IKeyPointRepository>());
            _touristService = new TouristService(Injector.Injector.CreateInstance<ITouristRepository>());

            Keypoints = _keyPointService.LoadKeypointsDTO(Tour);
            Tourists = _touristService.LoadTouristsDTO(Tour, TourStartTime);

            VisitKeypointCommand = new RelayCommand<KeyPointDTO>(OnVisitKeypoint);
            ToggleTouristArrivedCommand = new RelayCommand<TouristDTO>(OnToggleTourist);
            EndTourCommand = new RelayCommand(EndTour_Execute, Can_EndTour);
            EndTourEmergencyCommand = new RelayCommand(EndTourEmergency_Execute, Can_EndTourEmergency);

            HookKeypointsChanged();
            Update();
        }
        public void Update()
        {
            Keypoints.Clear();
            foreach (var kp in _keyPointService.LoadKeypointsDTO(Tour))
                Keypoints.Add(kp);

            Tourists.Clear();
            foreach (var t in _touristService.LoadTouristsDTO(Tour, TourStartTime))
                Tourists.Add(t);

            RaiseEndTourCanExec();
        }



        private void HookKeypointsChanged()
        {
            Keypoints.CollectionChanged += Keypoints_CollectionChanged;
            foreach (var kp in Keypoints.OfType<INotifyPropertyChanged>())
                kp.PropertyChanged += KpChanged;
        }

        private void Keypoints_CollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
        {
            if (e.OldItems != null)
                foreach (var kp in e.OldItems.OfType<INotifyPropertyChanged>())
                    kp.PropertyChanged -= KpChanged;

            if (e.NewItems != null)
                foreach (var kp in e.NewItems.OfType<INotifyPropertyChanged>())
                    kp.PropertyChanged += KpChanged;

            RaiseEndTourCanExec();
        }

        private void KpChanged(object _, PropertyChangedEventArgs __) => RaiseEndTourCanExec();

        private void RaiseEndTourCanExec()
        {
            EndTourCommand.RaiseCanExecuteChanged();
            EndTourEmergencyCommand.RaiseCanExecuteChanged();
        }

        private void OnVisitKeypoint(KeyPointDTO keyPoint)
        {
            if (keyPoint == null) return;
            _keyPointService.MarkVisitKeypointDTO(keyPoint);
            RaiseEndTourCanExec();
        }

        private void OnToggleTourist(TouristDTO tourist)
        {
            if (tourist == null) return;
            _touristService.MarkTouristArrivedDTO(tourist, Keypoints);

        }


        private bool Can_EndTour() => _tourService.CanEndTourDTO(Keypoints);

        private void EndTour_Execute()
        {
            if (!Can_EndTour())
            {
                MessageBox.Show("Not all keypoints are visited.", "Warning",
                                MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            _tourService.EndTourDTO(TourStartTime);
            MessageBox.Show("Tour ended.", "Notification",
                            MessageBoxButton.OK, MessageBoxImage.Information);

            RequestClose?.Invoke();
        }

        private bool Can_EndTourEmergency() => !_tourService.CanEndTourDTO(Keypoints);

        private void EndTourEmergency_Execute()
        {
            if (Can_EndTour())
            {
                MessageBox.Show("This is not an emergency", "Warning",
                                MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var result = MessageBox.Show("Do you want to end tour in emergency?",
                                         "Ending tour", MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (result == MessageBoxResult.Yes)
            {
                _tourService.EndTourDTO(TourStartTime);
                MessageBox.Show("Tour ended.", "Notification",
                                MessageBoxButton.OK, MessageBoxImage.Information);
                RequestClose?.Invoke();
            }
        }

        public event Action RequestClose;

        protected void OnPropertyChanged(string name)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}
