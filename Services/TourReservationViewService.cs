using BookingApp.Domain.Models;
using BookingApp.Domain.IRepositories;
using System;
using System.Collections.Generic;
using System.Linq;

namespace BookingApp.Services
{
    public class TourReservationViewService
    {
        private readonly ITourReservationRepository _reservationRepo;
        private readonly ITourStartTimeRepository _tourStartRepo;
        private readonly ITourRepository _tourRepo;

        private int currentReservationId;
        private int currentTouristId;

        public TourReservationViewService(ITourReservationRepository reservationRepo,
                                          ITourStartTimeRepository tourStartRepo,
                                          ITourRepository tourRepo)
        {
            _reservationRepo = reservationRepo;
            _tourStartRepo = tourStartRepo;
            _tourRepo = tourRepo;

            currentReservationId = _reservationRepo.GetAll().Count > 0 ?
                                   _reservationRepo.GetAll().Max(r => r.TourReservationId) + 1 : 1;

            currentTouristId = _reservationRepo.GetAll()
                                   .SelectMany(r => r.Tourists)
                                   .DefaultIfEmpty(new Tourists { TouristId = 0 })
                                   .Max(t => t.TouristId) + 1;
        }

        public int GenerateUniqueReservationId() => currentReservationId++;
        public int GenerateUniqueTouristId() => currentTouristId++;

        public bool ValidatePeopleCount(string text, out int numberOfPeople)
        {
            if (int.TryParse(text, out numberOfPeople) && numberOfPeople > 0)
                return true;
            numberOfPeople = 0;
            return false;
        }

        public (bool success, string message) ConfirmReservation(Tour selectedTour, List<Tourists> enteredTourists, int numberOfPeople, TourStartTime tourStartTime)
        {
            if (!CheckTourStartTimeCapacity(tourStartTime, numberOfPeople, out string msg))
                return (false, msg);

            UpdateTourStartTime(tourStartTime, numberOfPeople);
            var newReservation = CreateReservation(selectedTour, enteredTourists, tourStartTime);

            foreach (var t in enteredTourists)
            {
                t.TourStartTimeId = tourStartTime.Id;
                t.ReservationId = newReservation.TourReservationId;
            }

            _reservationRepo.Save(newReservation);
            return (true, "Reservation successful!");
        }

        private bool CheckTourStartTimeCapacity(TourStartTime tourStartTime, int numberOfPeople, out string message)
        {
            if (tourStartTime.EmptySpots == 0)
            {
                message = "The tour is fully booked.";
                return false;
            }

            if (numberOfPeople > tourStartTime.EmptySpots)
            {
                message = $"Unfortunately, there are only {tourStartTime.EmptySpots} available spots.";
                return false;
            }

            message = null;
            return true;
        }

        private void UpdateTourStartTime(TourStartTime tourStartTime, int numberOfPeople)
        {
            tourStartTime.EmptySpots -= numberOfPeople;
            _tourStartRepo.Update(tourStartTime);
        }

        private TourReservation CreateReservation(Tour selectedTour, List<Tourists> enteredTourists, TourStartTime tourStartTime)
        {
            return new TourReservation
            {
                TourReservationId = 0, // Biće postavljen u Save()
                TourId = selectedTour.Id,
                TourStartTimeId = tourStartTime.Id,
                TourName = selectedTour.Name,
                ReservationDate = DateTime.Now,
                Tour = selectedTour,
                Tourists = new List<Tourists>(enteredTourists)
            };
        }

        public List<Tour> GetAllTours()
        {
            var tours = _tourRepo.GetAll();
            foreach (var tour in tours)
                tour.TourStartTimes = _tourStartRepo.GetByTourId(tour.Id);
            return tours;
        }

        public List<Tour> GetAlternativeTours(Location location, Tour originalTour, int numberOfPeople)
        {
            var allTours = GetAllTours();

            var city = location.City?.Trim().ToLower();
            var country = location.Country?.Trim().ToLower();

            return allTours
                .Where(t =>
                    t.Id != originalTour.Id &&
                    t.Location != null &&
                    string.Equals(t.Location.City?.Trim().ToLower(), city) &&
                    string.Equals(t.Location.Country?.Trim().ToLower(), country) &&
                    t.TourStartTimes != null &&
                    t.TourStartTimes.Any(st => st.EmptySpots >= numberOfPeople)
                )
                .ToList();
        }

    }
}