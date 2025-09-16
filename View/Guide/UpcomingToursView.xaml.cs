using System.Linq;                 // <— zbog OfType<T>()
using System.Windows;              // <— Window
using System.Windows.Controls;
using BookingApp.Domain.Models;
using BookingApp.ViewModel.Guide;

namespace BookingApp.View.Guide
{
    public partial class UpcomingToursView : UserControl
    {
        private readonly UpcomingToursViewModel _vm;

        public UpcomingToursView(User user)
        {
            InitializeComponent();
            _vm = new UpcomingToursViewModel(user);
            DataContext = _vm;

        }
    }
}
