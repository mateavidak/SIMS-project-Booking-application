using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Windows.Controls;
using BookingApp.Domain.Models;
using BookingApp.View.Guide;

namespace BookingApp.ViewModel.Guide
{

    public class NavItem
    {
        public string Key { get; set; }   
        public string Title { get; set; } 
        public string Group { get; set; }  
        public override string ToString() => Title;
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

        public MyICommand GoToday { get; }
        public MyICommand GoUpcoming { get; }
        public MyICommand GoFinished { get; }
        public MyICommand GoTourStats { get; }
        public MyICommand GoTourReqStats { get; }
        public MyICommand GoComplexReq { get; }
        public MyICommand GoTourReq { get; }

        public MainWindowGuideViewModel(User user)
        {
            LoggedInUser = user ?? throw new ArgumentNullException(nameof(user));

            BuildNavFlat();
            Username = user?.Username ?? "(user)";

            CurrentView = new TodaysToursView(LoggedInUser);
            SelectedNavItem = FindByKey("tours.today");

            GoToday = new MyICommand(() => SelectedNavItem = FindByKey("tours.today"));
            GoUpcoming = new MyICommand(() => SelectedNavItem = FindByKey("tours.upcoming"));
            GoFinished = new MyICommand(() => SelectedNavItem = FindByKey("tours.finished"));
            GoTourStats = new MyICommand(() => SelectedNavItem = FindByKey("stats.tour"));
            GoTourReqStats = new MyICommand(() => SelectedNavItem = FindByKey("stats.tourRequests"));
            GoComplexReq = new MyICommand(() => SelectedNavItem = FindByKey("req.complex"));
            GoTourReq = new MyICommand(() => SelectedNavItem = FindByKey("req.tour"));
        }

        private void BuildNavFlat()
        {
            NavItemsFlat.Clear();

            NavItemsFlat.Add(new NavItem { Key = "tours.today", Title = "📅 Today's Tours", Group = "Tours" });
            NavItemsFlat.Add(new NavItem { Key = "tours.upcoming", Title = "🗓️ Upcoming Tours", Group = "Tours" });
            NavItemsFlat.Add(new NavItem { Key = "tours.finished", Title = "✅ Finished Tours", Group = "Tours" });

            NavItemsFlat.Add(new NavItem { Key = "stats.tour", Title = "📈 Tour Statistics", Group = "Statistics" });
            NavItemsFlat.Add(new NavItem { Key = "stats.tourRequests", Title = "📊 Tour Request Statistics", Group = "Statistics" });

            NavItemsFlat.Add(new NavItem { Key = "req.tour", Title = "📝 Tour Requests", Group = "Requests" });
            NavItemsFlat.Add(new NavItem { Key = "req.complex", Title = "🧩 Complex Requests", Group = "Requests" });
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
                   // CurrentView = new TourRequestsStatisticsView(LoggedInUser);
                    break;

                case "req.complex":
                   // CurrentView = new ComplexRequestsView(LoggedInUser);
                    break;

                case "req.tour":
                   // CurrentView = new TourRequestsView(LoggedInUser);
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
