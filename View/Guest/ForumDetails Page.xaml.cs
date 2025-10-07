using BookingApp.Domain.Models;
using BookingApp.Services;
using BookingApp.ViewModel.Guest;
using System.Windows;
using System.Windows.Controls;

namespace BookingApp.View.Guest
{
    public partial class ForumDetailsPage : Page
    {
        public ForumDetailsPage(int forumId, ForumService forumService, User currentUser)
        {
            InitializeComponent();
            var vm = new ForumDetailsViewModel(forumId, forumService, currentUser);
            DataContext = vm;

            vm.GoBackRequested += () =>
            {
                var frame = ((MobileAppWindow)Application.Current.MainWindow).MainFrame;
                frame.Navigate(new ForumPage(currentUser, forumService));
            };

            vm.DrawerRequested += () =>
            {
                var mainWindow = Window.GetWindow(this) as MobileAppWindow;
                mainWindow?.OpenDrawer();
            };
        }
    }
}
