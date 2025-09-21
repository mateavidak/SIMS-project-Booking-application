using BookingApp.Domain.Models;
using BookingApp.Services;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using BookingApp.ViewModel.Guide;
using System.Windows;

namespace BookingApp.ViewModel.Owner
{
    public class MainWindowViewModel : INotifyPropertyChanged
    {
        private readonly OwnerMainService _mainService;
        private readonly User _currentUser;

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

        public ICommand ShowAccommodationsCommand { get; }
        public ICommand AccommodationRegistrationCommand { get; }
        public ICommand RateGuestsCommand { get; }
        public ICommand GuestReviewsCommand { get; }
        public ICommand ReservationReschedulingCommand { get; }
        public ICommand ShowStatisticsCommand { get; }
        public ICommand ShowSuggestionsCommand { get; }
        public ICommand ShowForumsCommand { get; }
        public ICommand ShowCommentsCommand { get; }
        public ICommand NotificationsCommand { get; }
        public ICommand LogoutCommand { get; }

        public MainWindowViewModel(User currentUser, OwnerMainService mainService)
        {
            _currentUser = currentUser;
            _mainService = mainService;

            CurrentUserText = $"{_currentUser.Username}(Owner)";

            CurrentView = new MyAccommodationsViewModel(_currentUser.Id, _mainService, vm => CurrentView = vm);

            ShowAccommodationsCommand = new RelayCommand(_ => CurrentView = new MyAccommodationsViewModel(_currentUser.Id, _mainService, vm => CurrentView = vm));
            AccommodationRegistrationCommand = new RelayCommand(_ => CurrentView = new AccommodationRegistrationViewModel(_currentUser.Id,
                _mainService.GetAccommodationService(),
                _mainService.GetLocationService(),
                _mainService.GetImageService()
            ));
            RateGuestsCommand = new RelayCommand(_ => CurrentView = new GuestRatingViewModel());
            GuestReviewsCommand = new RelayCommand(_ => CurrentView = new GuestReviewsViewModel());
            ReservationReschedulingCommand = new RelayCommand(_ => CurrentView = new ReservationReschedulingViewModel());
            ShowStatisticsCommand = new RelayCommand(_ => CurrentView = new AccommodationStatisticsViewModel());
            ShowSuggestionsCommand = new RelayCommand(_ => CurrentView = new SuggestionsViewModel());
            ShowForumsCommand = new RelayCommand(_ => CurrentView = new ForumsViewModel());
            ShowCommentsCommand = new RelayCommand(_ => CurrentView = new CommentsViewModel());
            NotificationsCommand = new RelayCommand(_ => CurrentView = new NotificationsViewModel());

            LogoutCommand = new RelayCommand(_ => Logout());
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

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string propertyName = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}
