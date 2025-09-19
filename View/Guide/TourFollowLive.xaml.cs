using System.Linq;
using System.Windows;
using BookingApp.Domain.Models;
using BookingApp.Services;
using BookingApp.ViewModel.Guide;
using BookingApp.Services.DTO;

namespace BookingApp.View.Guide
{
    public partial class TourFollowLive : Window
    {
        private readonly TourFollowLiveViewModel _vm;

        public TourFollowLive(TourDTO tour, TourStartTimeDTO tourStartTime)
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
