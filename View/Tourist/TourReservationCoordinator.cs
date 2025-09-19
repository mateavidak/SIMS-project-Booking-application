using BookingApp.Domain.Models;
using BookingApp.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace BookingApp.View.Tourist
{
    public class TourReservationCoordinator
    {
        private readonly Tour selectedTour;
        private readonly TourReservationViewService _service;
        private readonly TourReservationValidationService _validationService;
        private readonly TouristInputService _touristInputService;
        private readonly TourReservationUIHandler _ui;
        private readonly Window _owner;

        public int NumberOfPeople { get; private set; }
        public List<Tourists> EnteredTourists { get; } = new();

        public TourReservationCoordinator(Tour tour,
                                          TourReservationViewService service,
                                          TourReservationValidationService validationService,
                                          TouristInputService touristInputService,
                                          TourReservationUIHandler ui,
                                          Window owner)
        {
            selectedTour = tour;
            _service = service;
            _validationService = validationService;
            _touristInputService = touristInputService;
            _ui = ui;
            _owner = owner;
        }

        public bool TrySetNumberOfPeople(string input)
        {
            if (_validationService.ValidatePeopleCount(input, out int count, out string msg))
            {
                NumberOfPeople = count;
                return true;
            }

            _ui.ShowMessage(msg);
            return false;
        }

        public bool TryAddTourist(string firstName, string lastName, string ageText)
        {
            if (EnteredTourists.Count >= NumberOfPeople)
            {
                _ui.ShowMessage("You have already entered all people.");
                return false;
            }

            var (success, turist, msg) = _touristInputService.TryCreateTourist(firstName, lastName, ageText);
            if (!success)
            {
                _ui.ShowMessage(msg);
                return false;
            }

            EnteredTourists.Add(turist);
            _ui.RefreshPersonList(EnteredTourists);
            _ui.ResetInputFields();
            return true;
        }

        public bool ValidateBeforeConfirmation()
        {
            if (!_validationService.ValidateEnteredTourists(EnteredTourists.Count, NumberOfPeople, out string msg))
            {
                _ui.ShowMessage(msg);
                return false;
            }
            return true;
        }

        public bool ValidateTourStartTime(TourStartTime tourStartTime)
        {
            if (!_validationService.ValidateTourStartTime(tourStartTime, out string msg))
            {
                _ui.ShowMessage(msg);
                return false;
            }
            return true;
        }

        public bool HandleCapacity(TourStartTime tourStartTime)
        {
            if (_validationService.ValidateCapacity(tourStartTime, NumberOfPeople, out string msg, out bool shouldClose))
                return true;

            var izbor = MessageBox.Show(msg, "Limited capacity", MessageBoxButton.YesNo, MessageBoxImage.Warning);
            if (izbor == MessageBoxResult.Yes) return false;

            if (shouldClose) _ui.CloseWindow();
            return false;
        }

        public bool HandleFullyBooked(TourStartTime tourStartTime)
        {
            var alternatives = _service.GetAlternativeTours(selectedTour.Location, selectedTour, NumberOfPeople);
            if (!alternatives.Any())
            {
                _ui.ShowMessage("Tour is fully booked. No available alternatives for this destination.",
                                "Fully booked", MessageBoxImage.Information);
                return false;
            }

            var altWindow = new AlternativeTours(_service, selectedTour.Location, selectedTour, NumberOfPeople)
            {
                Owner = _owner,
                WindowStartupLocation = WindowStartupLocation.CenterOwner
            };

            bool? result = altWindow.ShowDialog();

            if (result == true && altWindow.SelectedAlternativeTour != null)
            {
                var newRes = new TourReservations(altWindow.SelectedAlternativeTour, _service, new List<Tour>())
                {
                    Owner = _owner,
                    WindowStartupLocation = WindowStartupLocation.CenterOwner
                };

                newRes.ShowDialog(); 
                _ui.CloseWindow();   
                return false;       
            }

            return true; 
        }
        public void ConfirmReservation(TourStartTime tourStartTime)
        {
            var (success, message) = _service.ConfirmReservation(selectedTour, EnteredTourists, NumberOfPeople, tourStartTime);
            _ui.ShowMessage(message, success ? "Confirmation" : "Error", success ? MessageBoxImage.Information : MessageBoxImage.Warning);

            if (success) _ui.CloseWindow();
        }

        public void RemoveTouristAt(int index)
        {
            if (index >= 0 && index < EnteredTourists.Count)
            {
                EnteredTourists.RemoveAt(index);
                _ui.RefreshPersonList(EnteredTourists);
            }
            else
            {
                _ui.ShowMessage("Please select a person to remove.");
            }
        }
    }
}