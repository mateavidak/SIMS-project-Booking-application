using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Windows.Controls;
using System.Windows.Input;
using BookingApp.Domain.Models;
using BookingApp.Localization;
using BookingApp.View.Guide;
using FontAwesome.WPF;
using static BookingApp.Services.GuideThemeService;

namespace BookingApp.ViewModel.Guide
{
    public class MainWindowGuideViewModel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler PropertyChanged;

        public User LoggedInUser { get; }
        public string Username { get; }

        public ObservableCollection<NavItemViewModel> NavItemsFlat { get; } = new();

        private NavItemViewModel _selectedNavItem;
        public NavItemViewModel SelectedNavItem
        {
            get => _selectedNavItem;
            set
            {
                if (!ReferenceEquals(_selectedNavItem, value))
                {
                    _selectedNavItem = value;
                    OnPropertyChanged(nameof(SelectedNavItem));
                    if (_selectedNavItem != null) SwitchView(_selectedNavItem.Key);
                }
            }
        }

        private UserControl _currentView;
        public UserControl CurrentView
        {
            get => _currentView;
            private set
            {
                if (!ReferenceEquals(_currentView, value))
                {
                    _currentView = value;
                    OnPropertyChanged(nameof(CurrentView));
                }
            }
        }

        public ICommand LogoutCommand { get; }
        public ICommand EnglishCommand { get; }
        public ICommand SerbianCommand { get; }
        public ICommand ThemeDarkCommand { get; }
        public ICommand ThemeLightCommand { get; }

        public ICommand GoToday { get; }
        public ICommand GoUpcoming { get; }
        public ICommand GoFinished { get; }
        public ICommand GoTourStats { get; }
        public ICommand GoTourReqStats { get; }
        public ICommand GoComplexReq { get; }
        public ICommand GoTourReq { get; }
        public ICommand ShortcutsCommand { get; }

        public ICommand ToggleLanguageCommand { get; }
        public ICommand ToggleThemeCommand { get; }

        private bool _isDark;

        private readonly Action<string> _changeLanguage;
        private readonly Action<Theme> _applyTheme;
        private readonly Action _logout;

        public MainWindowGuideViewModel(User user, Action<string> changeLanguage, Action<Theme> applyTheme, Action logout)
        {
            LoggedInUser = user ?? throw new ArgumentNullException(nameof(user));
            _changeLanguage = changeLanguage;
            _applyTheme = applyTheme;
            _logout = logout;

            BuildNavFlat();
            Username = user.Username ?? "(user)";
            CurrentView = new TodaysToursView(LoggedInUser);
            SelectedNavItem = FindByKey("tours.today");

            LogoutCommand = new RelayCommand(_ => _logout());
            EnglishCommand = new RelayCommand(_ => _changeLanguage("en-US"));
            SerbianCommand = new RelayCommand(_ => _changeLanguage("sr-Latn-RS"));
            ThemeDarkCommand = new RelayCommand(_ => _applyTheme(Theme.Dark));
            ThemeLightCommand = new RelayCommand(_ => _applyTheme(Theme.Light));

            GoToday = new RelayCommand(_ => SelectedNavItem = FindByKey("tours.today"));
            GoUpcoming = new RelayCommand(_ => SelectedNavItem = FindByKey("tours.upcoming"));
            GoFinished = new RelayCommand(_ => SelectedNavItem = FindByKey("tours.finished"));
            GoTourStats = new RelayCommand(_ => SelectedNavItem = FindByKey("stats.tour"));
            GoTourReqStats = new RelayCommand(_ => SelectedNavItem = FindByKey("stats.tourRequests"));
            GoComplexReq = new RelayCommand(_ => SelectedNavItem = FindByKey("req.complex"));
            GoTourReq = new RelayCommand(_ => SelectedNavItem = FindByKey("req.tour"));
            ShortcutsCommand = new RelayCommand(_ =>
            {
                var win = new Shortcuts();
                win.ShowDialog();
            });
            ToggleLanguageCommand = new RelayCommand(_ =>
            {
                var ts = TranslationSource.Instance;
                var cur = ts.CurrentCulture?.Name ?? System.Globalization.CultureInfo.CurrentUICulture.Name;
                var next = cur.StartsWith("sr", StringComparison.OrdinalIgnoreCase) ? "en-US" : "sr-Latn-RS";
                _changeLanguage(next);
            });
            ToggleThemeCommand = new RelayCommand(_ =>
            {
                _applyTheme(_isDark ? Theme.Light : Theme.Dark);
                _isDark = !_isDark;
            });
        }

        private void BuildNavFlat()
        {
            NavItemsFlat.Clear();
            NavItemsFlat.Add(new NavItemViewModel("tours.today", "Nav.TodaysTours", "Nav.Group.Tours", FontAwesomeIcon.CalendarOutline));
            NavItemsFlat.Add(new NavItemViewModel("tours.upcoming", "Nav.UpcomingTours", "Nav.Group.Tours", FontAwesomeIcon.CalendarPlusOutline));
            NavItemsFlat.Add(new NavItemViewModel("tours.finished", "Nav.FinishedTours", "Nav.Group.Tours", FontAwesomeIcon.CheckCircle));
            NavItemsFlat.Add(new NavItemViewModel("stats.tour", "Nav.TourStatistics", "Nav.Group.Statistics", FontAwesomeIcon.BarChart));
            NavItemsFlat.Add(new NavItemViewModel("stats.tourRequests", "Nav.TourRequestStatistics", "Nav.Group.Statistics", FontAwesomeIcon.LineChart));
            NavItemsFlat.Add(new NavItemViewModel("req.tour", "Nav.TourRequests", "Nav.Group.Requests", FontAwesomeIcon.ListAlt));
            NavItemsFlat.Add(new NavItemViewModel("req.complex", "Nav.ComplexRequests", "Nav.Group.Requests", FontAwesomeIcon.Cogs));
        }

        private NavItemViewModel FindByKey(string key) => NavItemsFlat.FirstOrDefault(i => i.Key == key);

        private void SwitchView(string key)
        {
            switch (key)
            {
                case "tours.today":
                    CurrentView = new TodaysToursView(LoggedInUser);
                    break;
                case "tours.upcoming":
                    CurrentView = new UpcomingToursView(LoggedInUser);
                    break;
                case "tours.finished":
                    CurrentView = new FinishedToursView(LoggedInUser);
                    break;
                case "stats.tour":
                    CurrentView = new TourStatistics(LoggedInUser);
                    break;
                case "stats.tourRequests":
                    CurrentView = new TourRequestsStatistics(LoggedInUser);

                    break;
                case "req.complex":
                    CurrentView = new ComplexTourAccept(LoggedInUser);

                    break;
                case "req.tour":
                    CurrentView = new TourRequests(LoggedInUser);
                    break;
                default:
                    CurrentView = new TodaysToursView(LoggedInUser);
                    break;
            }
        }

        protected void OnPropertyChanged(string name) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}
