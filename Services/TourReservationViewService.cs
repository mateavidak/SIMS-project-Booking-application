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

        private int _currentReservationId;
        private int _currentTouristId;

        public TourReservationViewService(ITourReservationRepository reservationRepo,
                                          ITourStartTimeRepository tourStartRepo,
                                          ITourRepository tourRepo)
        {
            _reservationRepo = reservationRepo;
            _tourStartRepo = tourStartRepo;
            _tourRepo = tourRepo;

            InitializeIds();
        }

        private void InitializeIds()
        {
            var allReservations = _reservationRepo.GetAll().ToList();
            _currentReservationId = allReservations.Any() ? allReservations.Max(r => r.TourReservationId) + 1 : 1;

            _currentTouristId = allReservations
                .SelectMany(r => r.Tourists)
                .DefaultIfEmpty(new Tourists { TouristId = 0 })
                .Max(t => t.TouristId) + 1;
        }

        public int GenerateUniqueReservationId() => _currentReservationId++;
        public int GenerateUniqueTouristId() => _currentTouristId++;

        public bool ValidatePeopleCount(string text, out int numberOfPeople)
        {
            if (int.TryParse(text, out numberOfPeople) && numberOfPeople > 0)
                return true;
            numberOfPeople = 0;
            return false;
        }

        public (bool success, string message) ConfirmReservation(Tour selectedTour, List<Tourists> enteredTourists, int numberOfPeople, TourStartTime tourStartTime)
        {
            if (!HasAvailableSpots(tourStartTime, numberOfPeople, out string msg))
                return (false, msg);

            ReserveSpots(tourStartTime, numberOfPeople);

            var reservation = BuildReservation(selectedTour, enteredTourists, tourStartTime);
            AssignTouristsToReservation(enteredTourists, reservation, tourStartTime);

            _reservationRepo.Save(reservation);
            return (true, "Reservation successful!");
        }

        private bool HasAvailableSpots(TourStartTime tourStartTime, int numberOfPeople, out string message)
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

        private void ReserveSpots(TourStartTime tourStartTime, int numberOfPeople)
        {
            tourStartTime.EmptySpots -= numberOfPeople;
            _tourStartRepo.Update(tourStartTime);
        }

        private TourReservation BuildReservation(Tour selectedTour, List<Tourists> tourists, TourStartTime tourStartTime)
        {
            return new TourReservation
            {
                TourReservationId = 0,
                TourId = selectedTour.Id,
                TourStartTimeId = tourStartTime.Id,
                TourName = selectedTour.Name,
                ReservationDate = DateTime.Now,
                Tour = selectedTour,
                Tourists = new List<Tourists>(tourists)
            };
        }

        private void AssignTouristsToReservation(List<Tourists> tourists, TourReservation reservation, TourStartTime tourStartTime)
        {
            foreach (var t in tourists)
            {
                t.TourStartTimeId = tourStartTime.Id;
                t.ReservationId = reservation.TourReservationId;
            }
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
            return GetAllTours()
                .Where(t => IsAlternativeTour(t, originalTour, location, numberOfPeople))
                .ToList();
        }

        private bool IsAlternativeTour(Tour tour, Tour originalTour, Location location, int numberOfPeople)
        {
            if (tour.Id == originalTour.Id || tour.Location == null || tour.TourStartTimes == null)
                return false;

            var city = location.City?.Trim().ToLower();
            var country = location.Country?.Trim().ToLower();

            return string.Equals(tour.Location.City?.Trim().ToLower(), city) &&
                   string.Equals(tour.Location.Country?.Trim().ToLower(), country) &&
                   tour.TourStartTimes.Any(st => st.EmptySpots >= numberOfPeople);
        }
    }
}
