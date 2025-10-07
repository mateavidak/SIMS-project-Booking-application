using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using BookingApp.Domain.Models;
using BookingApp.Repositories;
using BookingApp.Services;
using BookingApp.Services.DTO;
using BookingApp.View.Guide;

namespace BookingApp.ViewModel.Guide
{
    public sealed class ComplexTourAcceptViewModel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler PropertyChanged;
        void OnPropertyChanged([CallerMemberName] string n = null) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(n));

        public User Guide { get; }

        public ObservableCollection<ComplexTourRequestDTO> ComplexRequests { get; } = new();

        ComplexTourRequestDTO _selectedComplex;
        public ComplexTourRequestDTO SelectedComplex
        {
            get => _selectedComplex;
            set { if (_selectedComplex == value) return; _selectedComplex = value; OnPropertyChanged(); }
        }

        public ICommand AcceptPartCommand { get; }

        private readonly ComplexTourService _service;
        private readonly TourRequestService tourRequestService;

        public ComplexTourAcceptViewModel(User guide)
        {
            Guide = guide ?? throw new ArgumentNullException(nameof(guide));

            _service = new ComplexTourService();
            tourRequestService= new TourRequestService(new TourRequestRepository());



            AcceptPartCommand = new RelayCommand<TourRequestDTO>(
                execute: AcceptPart,
                canExecute: part => part != null && part.Status == TourRequestStatus.Pending
            );
            Load();
        }

        void Load()
        {
            ComplexRequests.Clear();
            foreach (var c in _service.GetAll())
                ComplexRequests.Add(c);

            SelectedComplex = ComplexRequests.FirstOrDefault();
        }

        bool CanAccept(TourRequestDTO part)
            => SelectedComplex != null && part != null && part.StartDate <= part.EndDate;

        void AcceptPart(TourRequestDTO part)
        {
            if (part == null) return;
            if (part.Status != TourRequestStatus.Pending) return;

            var win = new AcceptRequest(part, chosenDateTime =>
            {
                var result = tourRequestService.Accept(part.Id, chosenDateTime, Guide.Id);
                if (!result.success)
                {
                    System.Windows.MessageBox.Show(result.message, "Accept failed", System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Warning);
                    return;
                }

                System.Windows.MessageBox.Show("Tour request accepted!", "Success", System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Information);
                Load();
            });

            win.ShowDialog();
        }




    }
}
