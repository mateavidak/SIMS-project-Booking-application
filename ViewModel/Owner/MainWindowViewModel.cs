using BookingApp.Domain.Models;
using BookingApp.Services;
using BookingApp.ViewModel.Guide;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Input;

namespace BookingApp.ViewModel.Owner
{
    public class MainWindowViewModel : INotifyPropertyChanged
    {
        public OwnerMainService _mainService;
        private readonly User _currentUser;
        public int CurrentOwnerId => _currentUser.Id;
        public string CurrentOwnerUsername => _currentUser.Username;

        public ObservableCollection<Notification> Notifications { get; set; }

        private object _currentView;
        public object CurrentView
        {
            get => _currentView;
            set { _currentView = value; OnPropertyChanged(); }
        }

        private string _currentUserText;
        public string CurrentUserText
        {
            get => _currentUserText;
            set { _currentUserText = value; OnPropertyChanged(); }
        }
        private bool _isNotificationsVisible;
        public bool IsNotificationsVisible
        {
            get => _isNotificationsVisible;
            set { _isNotificationsVisible = value; OnPropertyChanged(); }
        }
        
        public ICommand ShowAccommodationsCommand { get; }
        public ICommand AccommodationRegistrationCommand { get; }
        public ICommand RateGuestsCommand { get; }
        public ICommand GuestReviewsCommand { get; }
        public ICommand ReservationReschedulingCommand { get; }
        public ICommand ShowStatisticsCommand { get; }
        public ICommand ShowSuggestionsCommand { get; }
        public ICommand ShowForumsCommand { get; }
        public ICommand NotificationsCommand { get; }
        public ICommand LogoutCommand { get; }
        public ICommand ShowNotificationsCommand { get; }
        public ICommand CloseNotificationsCommand { get; }
        public ICommand ShowHelpCommand { get; }

        public MainWindowViewModel(User currentUser, OwnerMainService mainService)
        {
            _currentUser = currentUser;
            _mainService = mainService;

            Notifications = new ObservableCollection<Notification>();

            CurrentUserText = $"{_currentUser.Username}(Owner)";
            RefreshNotifications();

            CurrentView = new MyAccommodationsViewModel(_currentUser.Id, _mainService, vm => CurrentView = vm);

            ShowAccommodationsCommand = new RelayCommand(_ => CurrentView = new MyAccommodationsViewModel(_currentUser.Id, _mainService, vm => CurrentView = vm));
                AccommodationRegistrationCommand = new RelayCommand(_ => CurrentView = new AccommodationRegistrationViewModel(_currentUser.Id,
                    _mainService.GetAccommodationService(),
                    _mainService.GetLocationService(),
                    _mainService.GetImageService()
                ));

            RateGuestsCommand = new RelayCommand(_ => CurrentView = new GuestRatingViewModel(_currentUser.Id,
                _mainService.GetRatingService(),
                onSaved: () =>
                {
                    RefreshNotifications();
                }));

            GuestReviewsCommand = new RelayCommand(_ => CurrentView = new GuestReviewsViewModel(_currentUser.Id,
                _mainService.GetReviewService(),
                () => ShowGuestReviewsCharts()
            ));

            ReservationReschedulingCommand = new RelayCommand(_ => CurrentView = new ReservationReschedulingViewModel(_currentUser.Id,
                _mainService.GetReschedulingService(),
                this));

            ShowStatisticsCommand = new RelayCommand(_ => CurrentView = new AccommodationStatisticsViewModel(_currentUser.Id,
                new StatisticsService(
                    _mainService.GetReservationService(),
                    _mainService.GetAccommodationService(),
                    _mainService.GetReschedulingService()
                ),
             vm => CurrentView = vm
        ));

            ShowSuggestionsCommand = new RelayCommand(_ =>
                CurrentView = new SuggestionsViewModel(
                    _currentUser.Id,
                    new SuggestionsService(
                        _mainService.GetReservationService(),
                        _mainService.GetAccommodationService()
                    ),
                    _mainService.GetAccommodationService(),
                    vm => CurrentView = vm
                )
            );

            ShowForumsCommand = new RelayCommand(_ =>
            {
                CurrentView = BuildForumListViewModel();
            });


            ShowNotificationsCommand = new RelayCommand(_ =>
            {
                var vm = new NotificationsViewModel(
                    _mainService.GetNotificationService(),
                    _currentUser.Id,
                    new RelayCommand(__ =>
                    {
                        CurrentView = new MyAccommodationsViewModel(_currentUser.Id, _mainService, vm2 => CurrentView = vm2);
                    })
                );
                vm.Refresh(); // <-- dodaj osvežavanje
                CurrentView = vm;
                HasNewNotifications = false;
            });


            CloseNotificationsCommand = new RelayCommand(_ => IsNotificationsVisible = false);

            ShowHelpCommand = new RelayCommand(_ =>
            {
                CurrentView = new HelpViewModel(() =>
                {
                    IsNotificationsVisible = false;
                    CurrentView = new MyAccommodationsViewModel(_currentUser.Id, _mainService, vm => CurrentView = vm);
                });
            });


            LogoutCommand = new RelayCommand(_ => Logout());
        }
        private ForumListViewModel BuildForumListViewModel()
        {
            var vm = new ForumListViewModel(_mainService.GetForumService());

            vm.NavigateToForumRequested += forumId =>
            {
                CurrentView = new ForumDetailViewModel(
                    _mainService.GetForumService(),
                    forumId,
                    _currentUser.Id,
                    _currentUser.Username,
                    () => CurrentView = BuildForumListViewModel()
                );
            };

            return vm;
        }

        private void Logout()
        {
            App.CurrentUser = null;

            Application.Current.Dispatcher.Invoke(() =>
            {
                var signIn = new BookingApp.View.SignInForm();
                signIn.Show();

                foreach (Window window in Application.Current.Windows)
                {
                    if (window is BookingApp.View.Owner.MainWindow)
                    {
                        window.Close();
                        break;
                    }
                }
            });
        }
        private bool _hasNewNotifications;
        public bool HasNewNotifications
        {
            get => _hasNewNotifications;
            set { _hasNewNotifications = value; OnPropertyChanged(); }
        }

        private void RefreshNotifications()
        {
            var notifications = _mainService.GetNotificationService().GetNotificationsForOwner(_currentUser.Id);

            Notifications.Clear();

            foreach (var n in notifications)
                Notifications.Add(n);

            if (!IsNotificationsVisible)
                HasNewNotifications = Notifications.Count > 0;
        }

        public void ShowGuestReviewsCharts()
        {
            CurrentView = new GuestReviewsChartsViewModel(
                _currentUser.Id,
                _mainService.GetReviewService(),
                () => ShowGuestReviews()
            );
        }
        public void ShowGuestReviews()
        {
            CurrentView = new GuestReviewsViewModel(
                _currentUser.Id,
                _mainService.GetReviewService(),
                () => ShowGuestReviewsCharts()
            );
        }
        public void ShowAccommodationStatisticsCharts()
        {
            CurrentView = new AccommodationStatisticsChartsViewModel(
                _currentUser.Id,
                _mainService.GetStatisticsService(),
                () => CurrentView = new AccommodationStatisticsViewModel(_currentUser.Id,
                    _mainService.GetStatisticsService(),
                    vm => CurrentView = vm)
            );
        }


        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string propertyName = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}
