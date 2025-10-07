// ComplexTourRequestDetailsViewModel.cs (IZMENJENO)
using BookingApp.Services.DTO;
using BookingApp.ViewModel.Tourist;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using BookingApp.ViewModel;
using System.Collections.Generic;

namespace BookingApp.ViewModel.Tourist
{
    public class ComplexTourRequestDetailsViewModel : INotifyPropertyChanged
    {
        private readonly NavigationWindowTouristViewModel _navigationViewModel;
        private ComplexTourRequestDTO _complexRequest;

        public ComplexTourRequestDTO ComplexRequest
        {
            get => _complexRequest;
            set
            {
                _complexRequest = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(Description));
                OnPropertyChanged(nameof(StatusText));
                OnPropertyChanged(nameof(CreatedAtText));
                OnPropertyChanged(nameof(ProgressText));
                OnPropertyChanged(nameof(TourRequests)); // IZMENJENO
                OnPropertyChanged(nameof(Status));
            }
        }

        public string Description => ComplexRequest?.Description ?? "No Description";
        public string StatusText => ComplexRequest?.StatusText ?? "Unknown";
        public string CreatedAtText => ComplexRequest?.CreatedAtText ?? "Unknown";
        public string ProgressText => ComplexRequest?.ProgressText ?? "0/0 parts accepted";

        // IZMENJENO: Sada vraća TourRequestDTO umesto ComplexTourPartDTO
        public List<TourRequestDTO> TourRequests => ComplexRequest?.TourRequests ?? new List<TourRequestDTO>();

        public Domain.Models.ComplexTourRequestStatus Status => ComplexRequest?.Status ?? Domain.Models.ComplexTourRequestStatus.Pending;

        public ICommand BackCommand { get; }

        public ComplexTourRequestDetailsViewModel(ComplexTourRequestDTO complexRequest, NavigationWindowTouristViewModel navigationViewModel)
        {
            _navigationViewModel = navigationViewModel;
            ComplexRequest = complexRequest;
            BackCommand = new RelayCommand(_ => GoBack());
        }

        private void GoBack()
        {
            _navigationViewModel?.RequestsCommand.Execute(null);
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}