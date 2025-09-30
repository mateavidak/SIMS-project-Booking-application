using BookingApp.Domain.Models;
using BookingApp.Services;
using System.Windows.Controls;

namespace BookingApp.View.Guest
{
    public partial class GuestReviewsPage : Page
    {
        public GuestReviewsPage(User user, GuestReviewsService service)
        {
            InitializeComponent();
            DataContext = new GuestReviewsViewModel(user, service, this);
        }
    }
}
