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
                                   .SelectMany(r => r.Turisti)
                                   .DefaultIfEmpty(new Tourists { TouristId = 0 })
                                   .Max(t => t.TouristId) + 1;
        }

        public int GenerateUniqueReservationId() => currentReservationId++;
        public int GenerateUniqueTouristId() => currentTouristId++;

        public bool ValidatePeopleCount(string text, out int brojOsoba)
        {
            if (int.TryParse(text, out brojOsoba) && brojOsoba > 0)
                return true;
            brojOsoba = 0;
            return false;
        }

        public (bool success, string message) ConfirmReservation(Tour selektovanaTura, List<Tourists> uneseniTuristi, int brojOsoba, TourStartTime termin)
        {
            if (!CheckTerminCapacity(termin, brojOsoba, out string msg))
                return (false, msg);

            UpdateTermin(termin, brojOsoba);
            var novaRezervacija = KreirajRezervaciju(selektovanaTura, uneseniTuristi);

            foreach (var t in uneseniTuristi)
            {
                t.TourStartTimeId = termin.Id;
                t.ReservationId = novaRezervacija.TourReservationId;
            }

            _reservationRepo.Save(novaRezervacija);
            return (true, "Reservation successful!");
        }

        private bool CheckTerminCapacity(TourStartTime termin, int brojOsoba, out string message)
        {
            if (termin.EmptySpots == 0)
            {
                message = "The tour is fully booked.";
                return false;
            }

            if (brojOsoba > termin.EmptySpots)
            {
                message = $"Unfortunately, there are only {termin.EmptySpots} available spots.";
                return false;
            }

            message = null;
            return true;
        }

        private void UpdateTermin(TourStartTime termin, int brojOsoba)
        {
            termin.EmptySpots -= brojOsoba;
            _tourStartRepo.Update(termin);
        }

        private TourReservation KreirajRezervaciju(Tour selektovanaTura, List<Tourists> uneseniTuristi)
        {
            return new TourReservation
            {
                TourReservationId = GenerateUniqueReservationId(),
                TourId = selektovanaTura.Id,
                TourName = selektovanaTura.Name,
                DatumRezervacije = DateTime.Now,
                Turisti = new List<Tourists>(uneseniTuristi)
            };
        }

        public List<Tour> GetAllTours()
        {
            var tours = _tourRepo.GetAll();
            foreach (var tour in tours)
                tour.TourStartTimes = _tourStartRepo.GetByTourId(tour.Id);
            return tours;
        }

        public List<Tour> GetAlternativeTours(Location lokacija, Tour originalTour, int brojOsoba)
        {
            var allTours = GetAllTours();

            var city = lokacija.City?.Trim().ToLower();
            var country = lokacija.Country?.Trim().ToLower();

            return allTours
                .Where(t =>
                    t.Id != originalTour.Id &&
                    t.Location != null &&
                    string.Equals(t.Location.City?.Trim().ToLower(), city) &&
                    string.Equals(t.Location.Country?.Trim().ToLower(), country) &&
                    t.TourStartTimes != null &&
                    t.TourStartTimes.Any(st => st.EmptySpots >= brojOsoba)
                )
                .ToList();
        }
    }
}