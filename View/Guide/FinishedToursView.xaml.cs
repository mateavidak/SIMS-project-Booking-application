using System.Windows.Controls;
using BookingApp.Domain.Models;
using BookingApp.ViewModel.Guide;
using System.Linq;
namespace BookingApp.View.Guide
{
    public partial class FinishedToursView : UserControl
    {
        private readonly FinishedToursViewModel _viewModel;

        public FinishedToursView(User guide)
        {
            InitializeComponent();
            _viewModel = new FinishedToursViewModel(guide);
            DataContext = _viewModel;

            _viewModel.ShowReviewsRequested += payload =>
            {
                var (reviews, tourists, keypoints, reservations, tourId) = payload;

                new TourReviewGuide(
                    reviews.ToList(),
                    tourists.ToList(),
                    keypoints.ToList(),
                    reservations.ToList(),
                    tourId
                ).ShowDialog();

                _viewModel.Refresh();
            };


        }
    }
}
