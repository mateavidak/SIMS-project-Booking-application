using BookingApp.Domain.Models;
using BookingApp.Services;
using BookingApp.ViewModel.Guest;
using System.Windows.Controls;
using System.Windows;

namespace BookingApp.View.Guest
{
    public partial class SearchForumsPage : Page
    {
        public SearchForumsPage(string query, ForumService forumService, User currentUser)
        {
            InitializeComponent();
            var vm = new SearchForumsViewModel(query, forumService, currentUser);
            DataContext = vm;

            vm.GoBackRequested += () =>
            {
                var mainFrame = ((MobileAppWindow)System.Windows.Application.Current.MainWindow).MainFrame;
                mainFrame.Navigate(new ForumPage(currentUser, forumService));
            };

            vm.DrawerRequested += () =>
            {
                var mainWindow = Window.GetWindow(this) as MobileAppWindow;
                mainWindow?.OpenDrawer();
            };
        }
    }


}
