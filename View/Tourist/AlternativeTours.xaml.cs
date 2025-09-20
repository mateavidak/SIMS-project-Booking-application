using BookingApp.Domain.Models;
using BookingApp.Services;
using BookingApp.Services.DTO;
using BookingApp.ViewModel;
using global::BookingApp.ViewModel.Tourist;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;

namespace BookingApp.View.Tourist
{
    public partial class AlternativeTours : Window
    {
        public AlternativeTours(TourReservationViewService service, Location lokacija, Tour originalTour, int numberOfPeople)
        {
            InitializeComponent();
            var viewModel = new AlternativeToursViewModel(service, lokacija, originalTour, numberOfPeople);
            DataContext = viewModel;

            viewModel.CloseAction = Close;
            viewModel.SetDialogResult = (result) => DialogResult = result;
        }

        public AlternativeTours()
        {
            InitializeComponent();
        }
    }
}

   
