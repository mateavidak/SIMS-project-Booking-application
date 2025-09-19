using System.Collections.Generic;
using System.Linq;
using System.Windows;
using BookingApp.Domain.Models;
using BookingApp.ViewModel.Guide;
using BookingApp.Services.DTO;

namespace BookingApp.View.Guide
{
    public partial class CancelTour : Window
    {
        private readonly CancelTourViewModel _vm;

        public TourStartTimeDTO SelectedStart => _vm.SelectedStart;

        public CancelTour(List<TourStartTimeDTO> startTimes)
        {
            InitializeComponent();

            _vm = new CancelTourViewModel(startTimes);
            _vm.RequestClose += dialogResult =>
            {
                this.DialogResult = dialogResult;
                this.Close();
            };

            DataContext = _vm;
            this.Owner = Application.Current.Windows
                .OfType<MainWindowGuide>()
                .FirstOrDefault();
        }
    }
}
