using BookingApp.Domain.Models;
using BookingApp.Repositories;
using BookingApp.Domain.IRepositories;
using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows.Input;

namespace BookingApp.ViewModel.Tourist
{
    public class TourRequestViewModel : BaseViewModel
    {
        private readonly ITourRequestRepository _tourRequestRepository;

        public ObservableCollection<TourRequest> Requests { get; set; } = new();

        private TourRequest? _selectedRequest;
        public TourRequest? SelectedRequest
        {
            get => _selectedRequest;
            set
            {
                _selectedRequest = value;
                OnPropertyChanged();
            }
        }


        public ICommand CreateNewCommand { get; }

        public TourRequestViewModel()
        {
            _tourRequestRepository = new TourRequestRepository();

            LoadRequests();

            CreateNewCommand = new RelayCommand(_ => CreateNew());
        }

        private void LoadRequests()
        {
            Requests.Clear();
            var requests = _tourRequestRepository.GetAll();
            foreach (var req in requests)
            {
                Requests.Add(req);
            }
        }

        private void CreateNew()
        {
       
            var createPage = new BookingApp.View.Tourist.CreateTourRequestView();
            createPage.ShowDialog();

           
            LoadRequests();
        }

      
        public void DeleteRequest(TourRequest request)
        {
            _tourRequestRepository.Delete(request);
            LoadRequests();
        }

        public void UpdateRequest(TourRequest request)
        {
            _tourRequestRepository.Update(request);
            LoadRequests();
        }
    }
}
