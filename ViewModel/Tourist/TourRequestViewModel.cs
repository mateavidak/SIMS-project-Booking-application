using BookingApp.Domain.Models;
using BookingApp.Repositories;
using BookingApp.View.Tourist;
using BookingApp.ViewModel.Tourist;
using System;
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Input;

namespace BookingApp.ViewModels
{
    public class TourRequestViewModel : BaseViewModel
    {
        public ObservableCollection<TourRequest> Requests { get; } = new();

        public ICommand CreateNewCommand { get; }

       
        public Action CloseAction { get; set; }

        public TourRequestViewModel()
        {
            CreateNewCommand = new RelayCommand(_ => CreateNew());
            LoadRequests();
        }

        public void LoadRequests()
        {
            Requests.Clear();
            var requests = TourRequestRepository.GetRequestsForCurrentUser();
            foreach (var r in requests)
                Requests.Add(r);
        }

        private void CreateNew()
        {
            var createWindow = new CreateTourRequestView();
            createWindow.ShowDialog();

            
            LoadRequests();
        }
    }
}
