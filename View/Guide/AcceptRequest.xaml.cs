using System;
using System.Linq;
using System.Windows;
using BookingApp.Services;
using BookingApp.Services.DTO;
using BookingApp.ViewModel.Guide;

namespace BookingApp.View.Guide
{
    public partial class AcceptRequest : Window
    {
        public AcceptRequest(TourRequestDTO request, Action<DateTime> onConfirm)
        {
            InitializeComponent();
            var vm = new AcceptRequestViewModel(request, onConfirm);
            vm.RequestClose += () => { DialogResult = true; Close(); };
            DataContext = vm;
            this.Owner = Application.Current.Windows
                .OfType<MainWindowGuide>()
                .FirstOrDefault();
            GuideThemeService.ApplyFromOwner(this);

        }
    }
}
