using System.Linq;
using System.Windows;
using BookingApp.Domain.Models;
using BookingApp.Services;
using BookingApp.ViewModel.Guide;

namespace BookingApp.View.Guide
{
    public partial class TourFollowLive : Window
    {
        private readonly TourFollowLiveViewModel _vm;

        public TourFollowLive(Tour tour, TourStartTime tourStartTime)
        {
            InitializeComponent();
            _vm = new TourFollowLiveViewModel(tour, tourStartTime);
            _vm.RequestClose += () => this.Close();
            DataContext = _vm;
            this.Owner = Application.Current.Windows
                .OfType<MainWindowGuide>()
                .FirstOrDefault();
            GuideThemeService.ApplyFromOwner(this);

        }
    }
}
