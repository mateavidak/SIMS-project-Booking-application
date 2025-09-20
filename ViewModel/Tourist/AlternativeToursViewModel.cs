using BookingApp.Domain.Models;
using BookingApp.Services;
using BookingApp.Services.DTO;
using BookingApp.ViewModel.Tourist;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;

namespace BookingApp.ViewModel.Tourist
{
    public class AlternativeToursViewModel : BaseViewModel
    {
        private readonly TourReservationViewService _service;
        private readonly Tour _originalTour;
        private readonly Location _lokacija;
        private readonly int _numberOfPeople;

        private TourDTO _selectedAlternativeTour;
        public TourDTO SelectedAlternativeTour
        {
            get => _selectedAlternativeTour;
            set
            {
                _selectedAlternativeTour = value;
                OnPropertyChanged();
            }
        }

        private List<TourDTO> _alternativeTours;
        public List<TourDTO> AlternativeTours
        {
            get => _alternativeTours;
            set
            {
                _alternativeTours = value;
                OnPropertyChanged();
            }
        }

        public Tour ChosenTour { get; private set; }

        public ICommand ChooseCommand { get; }
        public ICommand CancelCommand { get; }

        public Action CloseAction { get; set; }
        public Action<bool?> SetDialogResult { get; set; }

        public AlternativeToursViewModel(TourReservationViewService service, Location lokacija, Tour originalTour, int numberOfPeople)
        {
            _service = service;
            _originalTour = originalTour;
            _lokacija = lokacija;
            _numberOfPeople = numberOfPeople;

            ChooseCommand = new RelayCommand(Choose, CanChoose);
            CancelCommand = new RelayCommand(Cancel);

            LoadAlternativeTours();
        }

        private void LoadAlternativeTours()
        {
            if (_lokacija == null || _originalTour == null || _service == null)
            {
                MessageBox.Show("Invalid data for alternative tours.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                SetDialogResult?.Invoke(false);
                CloseAction?.Invoke();
                return;
            }

            var alternativeTours = _service.GetAlternativeTours(_lokacija, _originalTour, _numberOfPeople);

            if (!alternativeTours.Any())
            {
                MessageBox.Show(
                    "Tour is fully booked. No available alternatives for this destination.",
                    "Notice",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information
                );

                AlternativeTours = new List<TourDTO>();
                return;
            }

            AlternativeTours = alternativeTours.Select(t => new TourDTO(t)).ToList();
        }

        private bool CanChoose(object parameter)
        {
            return SelectedAlternativeTour != null;
        }

        private void Choose(object parameter)
        {
            if (SelectedAlternativeTour != null)
            {
                ChosenTour = SelectedAlternativeTour.ToTour();
                SetDialogResult?.Invoke(true);
                CloseAction?.Invoke();
            }
            else
            {
                MessageBox.Show("Please select an alternative tour.", "Warning", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void Cancel(object parameter)
        {
            ChosenTour = null;
            SetDialogResult?.Invoke(false);
            CloseAction?.Invoke();
        }
    }
}
