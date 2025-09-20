
using BookingApp.ViewModel.Tourist;
using BookingApp.ViewModel;
using BookingApp.Domain.Models;
using BookingApp.Repositories;
using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;

namespace BookingApp.View.Tourist
{
    public partial class CreateTourRequestView : Window
    {
        public CreateTourRequestView()
        {
            InitializeComponent();

            var viewModel = new CreateTourRequestViewModel();
            DataContext = viewModel;

            viewModel.CloseAction = Close;

        }


    }
}
