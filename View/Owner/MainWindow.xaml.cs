using BookingApp.Domain.Models;
using BookingApp.Services;
using BookingApp.ViewModel.Owner;
using System.Windows;

namespace BookingApp.View.Owner
{
    public partial class MainWindow : Window
    {
        public MainWindow(User currentUser, OwnerMainService mainService)
        {
            InitializeComponent();
            DataContext = new MainWindowViewModel(currentUser, mainService);
        }
    }
}