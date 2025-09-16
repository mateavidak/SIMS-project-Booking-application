using System;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Linq;
using System.Windows;
using BookingApp.Domain.IRepositories;
using BookingApp.Domain.Models;
using BookingApp.Services;
using BookingApp.ViewModel.Guide;

namespace BookingApp.ViewModel.Guide
{
    public class TourFollowLiveViewModel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler PropertyChanged;

        private readonly TourService _tourService;
        private readonly KeyPointService _keyPointService;
        private readonly TouristService _touristService;

        public Tour Tour { get; }
        public TourStartTime TourStartTime { get; }

        public ObservableCollection<KeyPoint> Keypoints { get; }
        public ObservableCollection<Tourists> Tourists { get; }

        // Komande
        public MyICommand<KeyPoint> VisitKeypointCommand { get; }
        public MyICommand<Tourists> ToggleTouristArrivedCommand { get; }
        public MyICommand EndTourCommand { get; }
        public MyICommand EndTourEmergencyCommand { get; }

        public TourFollowLiveViewModel(Tour tour, TourStartTime tourStartTime)
        {
            Tour = tour ?? throw new ArgumentNullException(nameof(tour));
            TourStartTime = tourStartTime ?? throw new ArgumentNullException(nameof(tourStartTime));

            _tourService = new TourService(Injector.Injector.CreateInstance<ITourRepository>());
            _keyPointService = new KeyPointService(Injector.Injector.CreateInstance<IKeyPointRepository>());
            _touristService = new TouristService(Injector.Injector.CreateInstance<ITouristRepository>());

            Keypoints = _keyPointService.LoadKeypoints(Tour);
            Tourists = _touristService.LoadTourists(Tour, TourStartTime);

            // Komande
            VisitKeypointCommand = new MyICommand<KeyPoint>(OnVisitKeypoint);
            ToggleTouristArrivedCommand = new MyICommand<Tourists>(OnToggleTourist);
            EndTourCommand = new MyICommand(EndTour_Execute, Can_EndTour);
            EndTourEmergencyCommand = new MyICommand(EndTourEmergency_Execute, Can_EndTourEmergency);

            // Reaguj na promene da bi se CanExecute osvežavao
            HookKeypointsChanged();
        }

        private void HookKeypointsChanged()
        {
            Keypoints.CollectionChanged += (_, e) =>
            {
                if (e.NewItems != null)
                    foreach (var kp in e.NewItems.OfType<INotifyPropertyChanged>())
                        kp.PropertyChanged += (_, __) => RaiseEndTourCanExec();
                if (e.OldItems != null)
                    foreach (var kp in e.OldItems.OfType<INotifyPropertyChanged>())
                        kp.PropertyChanged -= (_, __) => RaiseEndTourCanExec();

                RaiseEndTourCanExec();
            };

            foreach (var kp in Keypoints.OfType<INotifyPropertyChanged>())
                kp.PropertyChanged += (_, __) => RaiseEndTourCanExec();
        }

        private void RaiseEndTourCanExec()
        {
            EndTourCommand.RaiseCanExecuteChanged();
            EndTourEmergencyCommand.RaiseCanExecuteChanged();
        }

        // --- Handleri komandi ---

        private void OnVisitKeypoint(KeyPoint keyPoint)
        {
            if (keyPoint == null) return;
            _keyPointService.MarkVisitKeypoint(keyPoint);
            RaiseEndTourCanExec();
        }

        private void OnToggleTourist(Tourists tourist)
        {
            if (tourist == null) return;
            _touristService.MarkTouristArrived(tourist, Keypoints);
            // Ako se po dolasku vezuje za KeyPoint, UI će to prikazati kroz binding
        }

        private bool Can_EndTour()
            => _tourService.CanEndTour(Keypoints);

        private void EndTour_Execute()
        {
            if (!Can_EndTour())
            {
                MessageBox.Show("Not all keypoints are visited.", "Warning",
                                MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            _tourService.EndTour(TourStartTime);
            MessageBox.Show("Tour ended.", "Notification",
                            MessageBoxButton.OK, MessageBoxImage.Information);

            RequestClose?.Invoke(); 
        }

        private bool Can_EndTourEmergency()
            => !_tourService.CanEndTour(Keypoints); 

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
                _tourService.EndTour(TourStartTime);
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
