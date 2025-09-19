using BookingApp.Domain.Models;
using BookingApp.Services;
using BookingApp.ViewModel.Tourist.Interfaces;
using BookingApp.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;

namespace BookingApp.ViewModel.Tourist
{
    public class TourReservationCoordinator
    {
        private readonly Tour selectedTour;
        private readonly TourReservationViewService _service;
        private readonly TourReservationValidationService _validationService;
        private readonly TouristInputService _touristInputService;
        private readonly ITourReservationUIHandler _ui;

        public int NumberOfPeople { get; private set; }
        public List<Tourists> EnteredTourists { get; } = new();

        public TourReservationCoordinator(Tour tour,
                                          TourReservationViewService service,
                                          TourReservationValidationService validationService,
                                          TouristInputService touristInputService,
                                          ITourReservationUIHandler ui)
        {
            selectedTour = tour ?? throw new ArgumentNullException(nameof(tour));
            _service = service ?? throw new ArgumentNullException(nameof(service));
            _validationService = validationService ?? throw new ArgumentNullException(nameof(validationService));
            _touristInputService = touristInputService ?? throw new ArgumentNullException(nameof(touristInputService));
            _ui = ui ?? throw new ArgumentNullException(nameof(ui));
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

            var (success, tourist, msg) = _touristInputService.TryCreateTourist(firstName, lastName, ageText);
            if (!success)
            {
                _ui.ShowMessage(msg);
                return false;
            }

            EnteredTourists.Add(tourist);
            _ui.RefreshTouristList(EnteredTourists);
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

            var choice = MessageBox.Show(msg, "Limited capacity", MessageBoxButton.YesNo, MessageBoxImage.Warning);
            if (choice == MessageBoxResult.Yes) return false;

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

            var altVM = new AlternativeToursViewModel(_service, selectedTour.Location, selectedTour, NumberOfPeople);
            _ui.ShowAlternativeToursWindow(altVM);

            if (altVM.ChosenTour != null)
            {
                var newResVM = new TourReservationsViewModel(altVM.ChosenTour, _service);
                _ui.ShowTourReservationsWindow(newResVM);
                _ui.CloseWindow();
                return false;
            }

            return true;
        }


        public void ConfirmReservation(TourStartTime tourStartTime)
        {
            var (success, message) = _service.ConfirmReservation(selectedTour, EnteredTourists, NumberOfPeople, tourStartTime);

            _ui.ShowMessage(message, success ? "Confirmation" : "Error",
                success ? MessageBoxImage.Information : MessageBoxImage.Warning);

            if (success)
                _ui.CloseWindow();
        }

        public void RemoveTouristAt(int index)
        {
            if (index >= 0 && index < EnteredTourists.Count)
            {
                EnteredTourists.RemoveAt(index);
                _ui.RefreshTouristList(EnteredTourists);
            }
            else
            {
                _ui.ShowMessage("Please select a person to remove.");
            }
        }
    }
}
