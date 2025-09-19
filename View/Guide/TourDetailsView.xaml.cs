using System.Linq;
using System.Windows;
using System.Windows.Controls;
using BookingApp.Domain.Models;
using BookingApp.Services;
using BookingApp.Services.DTO;
using BookingApp.ViewModel.Guide;

namespace BookingApp.View.Guide
{
    public partial class TourDetailsView : Window
    {
        private readonly TourDetailsViewModel _vm;

        public TourDetailsView(TourDTO tour)
        {
            InitializeComponent();
            _vm = new TourDetailsViewModel(tour);
            _vm.RequestClose += Close;
            DataContext = _vm;
            this.Owner = Application.Current.Windows
                .OfType<MainWindowGuide>()
                .FirstOrDefault();
            GuideThemeService.ApplyFromOwner(this);

        }

        private void Thumbnail_Click(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            if (DataContext is TourDetailsViewModel vm &&
                sender is ContentPresenter cp && cp.Content != null)
            {
                vm.SelectImage(cp.Content);
            }
        }
    }
}
