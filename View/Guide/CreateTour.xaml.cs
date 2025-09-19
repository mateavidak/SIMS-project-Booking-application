using System;
using System.Linq;
using System.Windows;
using BookingApp.Domain.Models;
using BookingApp.Services;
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
            this.Owner = Application.Current.Windows
                .OfType<MainWindowGuide>()
                .FirstOrDefault();
            GuideThemeService.ApplyFromOwner(this);

        }
    }
}
