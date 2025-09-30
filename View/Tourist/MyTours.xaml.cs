using BookingApp.ViewModel.Tourist;
using System;
using System.Windows.Controls;

namespace BookingApp.View.Tourist
{
    public partial class MyTours : UserControl
    {
        public MyTours(NavigationWindowTouristViewModel navigationViewModel = null)
        {
            Console.WriteLine($"MyTours constructor called with navigationViewModel: {navigationViewModel != null}");
            InitializeComponent();
            DataContext = new MyToursViewModel(navigationViewModel);
            Console.WriteLine("MyTours initialized successfully");
        }
    }
}