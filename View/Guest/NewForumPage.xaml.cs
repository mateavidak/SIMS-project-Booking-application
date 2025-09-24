using BookingApp.Domain.Models;
using BookingApp.Services;
using BookingApp.ViewModel.Guest;
using System.Windows;
using System.Windows.Controls;

namespace BookingApp.View.Guest
{
    public partial class NewForumPage : Page
    {
        public NewForumPage(User user, ForumService forumService, LocationService locationService)
        {
            InitializeComponent();
            var vm = new NewForumViewModel(user, forumService, locationService);
            DataContext = vm;

            vm.GoBackRequested += () =>
            {
                var mainFrame = ((MobileAppWindow)Application.Current.MainWindow).MainFrame;
                mainFrame.Navigate(new ForumPage(user, forumService));
            };

            vm.DrawerRequested += () =>
            {
                var mainWindow = Window.GetWindow(this) as MobileAppWindow;
                mainWindow?.OpenDrawer();
            };
        }


    }
}
