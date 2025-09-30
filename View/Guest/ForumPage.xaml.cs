using BookingApp.Domain.Models;
using BookingApp.Services;
using BookingApp.ViewModel.Guest;
using System.Windows;
using System.Windows.Controls;

namespace BookingApp.View.Guest
{
    public partial class ForumPage : Page
    {
        private readonly ForumViewModel _vm;
        private readonly User _currentUser;
        private readonly ForumService _forumService;

        public ForumPage(User user, ForumService forumService)
        {
            InitializeComponent();
            _currentUser = user;
            _forumService = forumService;

            _vm = new ForumViewModel(user, forumService);
            DataContext = _vm;

            _vm.StartNewForumRequested += () =>
            {
                var mainFrame = ((MobileAppWindow)Application.Current.MainWindow).MainFrame;
                var mainWindow = (MobileAppWindow)Application.Current.MainWindow;

                mainFrame.Navigate(new NewForumPage(_currentUser, _forumService, mainWindow.LocationService));
            };


            _vm.DrawerRequested += () =>
            {
                var mainWindow = Window.GetWindow(this) as MobileAppWindow;
                mainWindow?.OpenDrawer();
            };
        }

        public void Refresh() => _vm.RefreshForums();
    }
}
