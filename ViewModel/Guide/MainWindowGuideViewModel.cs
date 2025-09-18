using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Windows.Controls;
using BookingApp.Domain.Models;
using BookingApp.Localization;
using BookingApp.View.Guide;
using FontAwesome.WPF;

namespace BookingApp.ViewModel.Guide
{
    public class NavItem : INotifyPropertyChanged
    {
        public string Key { get; set; }
        public string TitleKey { get; set; }
        public string GroupKey { get; set; }
        public FontAwesomeIcon Icon { get; set; }
        public string Title => TranslationSource.Instance[TitleKey];
        public string Group => TranslationSource.Instance[GroupKey];
        public override string ToString() => Title;
        public event PropertyChangedEventHandler PropertyChanged;
        public NavItem()
        {
            TranslationSource.Instance.PropertyChanged += (_, __) =>
            {
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Title)));
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Group)));
            };
        }
    }

    public class MainWindowGuideViewModel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler PropertyChanged;

        public User LoggedInUser { get; }
        public string Username { get; }

        public ObservableCollection<NavItem> NavItemsFlat { get; } = new();

        private NavItem _selectedNavItem;
        public NavItem SelectedNavItem
        {
            get => _selectedNavItem;
            set
            {
                if (!ReferenceEquals(_selectedNavItem, value))
                {
                    _selectedNavItem = value;
                    OnPropertyChanged(nameof(SelectedNavItem));
                    if (_selectedNavItem != null)
                        SwitchView(_selectedNavItem.Key);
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

        public RelayCommand GoToday { get; }
        public RelayCommand GoUpcoming { get; }
        public RelayCommand GoFinished { get; }
        public RelayCommand GoTourStats { get; }
        public RelayCommand GoTourReqStats { get; }
        public RelayCommand GoComplexReq { get; }
        public RelayCommand GoTourReq { get; }

        public MainWindowGuideViewModel(User user)
        {
            LoggedInUser = user ?? throw new ArgumentNullException(nameof(user));
            BuildNavFlat();
            Username = user?.Username ?? "(user)";
            CurrentView = new TodaysToursView(LoggedInUser);
            SelectedNavItem = FindByKey("tours.today");
            GoToday = new RelayCommand(() => SelectedNavItem = FindByKey("tours.today"));
            GoUpcoming = new RelayCommand(() => SelectedNavItem = FindByKey("tours.upcoming"));
            GoFinished = new RelayCommand(() => SelectedNavItem = FindByKey("tours.finished"));
            GoTourStats = new RelayCommand(() => SelectedNavItem = FindByKey("stats.tour"));
            GoTourReqStats = new RelayCommand(() => SelectedNavItem = FindByKey("stats.tourRequests"));
            GoComplexReq = new RelayCommand(() => SelectedNavItem = FindByKey("req.complex"));
            GoTourReq = new RelayCommand(() => SelectedNavItem = FindByKey("req.tour"));
        }

        private void BuildNavFlat()
        {
            NavItemsFlat.Clear();

            NavItemsFlat.Add(new NavItem { Key = "tours.today", TitleKey = "Nav.TodaysTours", GroupKey = "Nav.Group.Tours", Icon = FontAwesomeIcon.CalendarOutline });
            NavItemsFlat.Add(new NavItem { Key = "tours.upcoming", TitleKey = "Nav.UpcomingTours", GroupKey = "Nav.Group.Tours", Icon = FontAwesomeIcon.CalendarPlusOutline });
            NavItemsFlat.Add(new NavItem { Key = "tours.finished", TitleKey = "Nav.FinishedTours", GroupKey = "Nav.Group.Tours", Icon = FontAwesomeIcon.CheckCircle });

            NavItemsFlat.Add(new NavItem { Key = "stats.tour", TitleKey = "Nav.TourStatistics", GroupKey = "Nav.Group.Statistics", Icon = FontAwesomeIcon.BarChart });
            NavItemsFlat.Add(new NavItem { Key = "stats.tourRequests", TitleKey = "Nav.TourRequestStatistics", GroupKey = "Nav.Group.Statistics", Icon = FontAwesomeIcon.LineChart });

            NavItemsFlat.Add(new NavItem { Key = "req.tour", TitleKey = "Nav.TourRequests", GroupKey = "Nav.Group.Requests", Icon = FontAwesomeIcon.ListAlt });
            NavItemsFlat.Add(new NavItem { Key = "req.complex", TitleKey = "Nav.ComplexRequests", GroupKey = "Nav.Group.Requests", Icon = FontAwesomeIcon.Cogs });
        }

        private NavItem FindByKey(string key)
            => NavItemsFlat.FirstOrDefault(i => i.Key == key);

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
                    break;
                case "req.complex":
                    break;
                case "req.tour":
                    break;
                default:
                    CurrentView = new TodaysToursView(LoggedInUser);
                    break;
            }
        }

        protected void OnPropertyChanged(string name)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}
