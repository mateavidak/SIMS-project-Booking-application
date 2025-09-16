using System.Windows;
using BookingApp.Domain.Models;
using BookingApp.ViewModel.Guide;

namespace BookingApp.View.Guide
{
    public partial class CreateTour : Window
    {
        private readonly CreateTourViewModel _vm;

        public CreateTour(User user)
        {
            InitializeComponent();
            _vm = new CreateTourViewModel(user);
            _vm.RequestClose += () => this.Close();
            DataContext = _vm;
        }
    }
}
