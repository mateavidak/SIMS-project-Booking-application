using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using BookingApp.Domain.IRepositories;
using BookingApp.Domain.Models;
using BookingApp.Repositories;
using BookingApp.Services;

namespace BookingApp.View.Guide
{
    /// <summary>
    /// Interaction logic for MainWindowGuide.xaml
    /// </summary>
    public partial class MainWindowGuide : Window
    {
        private readonly TourService _tourService;
        public User LoggedInUser { get; set; }

        public MainWindowGuide(User user)
        {
            InitializeComponent();
            LoggedInUser = user;

            _tourService = new TourService(Injector.Injector.CreateInstance<ITourRepository>());
            MainContent.Content = new TodaysToursWindow(this);

        }


        private void SidebarNav_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (SidebarNav.SelectedItem is ListBoxItem item)
            {
                switch (item.Content.ToString())
                {
                    case "📅  Today's Schedule":
                        MainContent.Content = new TodaysToursWindow(this);
                        break;
                    case "📋  All Tours":
                        MainContent.Content = new UpcomingToursWindow(this);
                        break;
                    case "📈  Statistics":
                        MainContent.Content = new TourStatistics();
                        break;
                }
            }
        }

        private void Logout_Click(object sender, RoutedEventArgs e)
        {
            App.CurrentUser = null;
            var signIn = new SignInForm();
            signIn.Show();
            Close();
        }
    }
}
