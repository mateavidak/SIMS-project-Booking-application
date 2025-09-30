using BookingApp.Domain.Models;
using BookingApp.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using BookingApp.Domain.IRepositories;

namespace BookingApp.Services
{
    public class AccommodationReservationService
    {
        private readonly IAccommodationReservationRepository _reservationRepository;

        public AccommodationReservationService(IAccommodationReservationRepository reservationRepository)
        {
            _reservationRepository = reservationRepository;
        }

        public List<DateTime> GetAvailableStartDates(Accommodation accommodation, DateTime startDate, DateTime endDate, int requestedDays)
        {
            var reservations = _reservationRepository.GetAll()
               .Where(r => r.Accommodation.Id == accommodation.Id)
               .Where(r => r.Status == ReservationStatus.Active || r.Status == ReservationStatus.Approved)
               .ToList();

            List<DateTime> availableDates = new List<DateTime>();

            for (DateTime date = startDate; date <= endDate.AddDays(-requestedDays + 1); date = date.AddDays(1))
            {
                if (IsRangeFree(date, requestedDays, reservations))
                {
                    availableDates.Add(date);
                }
            }

            return availableDates;
        }

        private bool IsRangeFree(DateTime start, int requestedDays, List<AccommodationReservation> reservations)
        {
            for (int i = 0; i < requestedDays; i++)
            {
                DateTime checkDate = start.AddDays(i);
                if (reservations.Any(r => IsDateWithinReservation(checkDate, r)))
                {
                    return false;
                }
            }
            return true;
        }

        private bool IsDateWithinReservation(DateTime date, AccommodationReservation reservation)
        {
            return date >= reservation.StartDate && date <= reservation.EndDate;
        }

        public AccommodationReservation CreateReservation(Accommodation accommodation, User user, DateTime startDate, int days, int guests)
        {
            int newId = _reservationRepository.GetAll().Any()
                ? _reservationRepository.GetAll().Max(r => r.Id) + 1
                : 1;


            var reservation = new AccommodationReservation(
                newId,
                accommodation,
                user,
                startDate,
                startDate.AddDays(days - 1),
                guests,
                ReservationStatus.Active
            );

            _reservationRepository.Add(reservation);
            _reservationRepository.Save();

            return reservation;
        }

        public AccommodationReservation? GetById(int id)
        {
            return _reservationRepository.GetById(id);
        }

        public List<AccommodationReservation> GetReservationsByGuest(User guest)
        {
            return _reservationRepository.GetAll()
                .Where(r => r.Guest.Id == guest.Id)
                .ToList();
        }

        public void UpdateReservationStatus(AccommodationReservation reservation)
        {
            var existingReservation = _reservationRepository.GetById(reservation.Id);
            if (existingReservation != null)
            {
                existingReservation.Status = reservation.Status;
                _reservationRepository.Update(existingReservation);
                _reservationRepository.Save();
            }
        }
        public List<AccommodationReservation> GetAllReservations()
        {
            return _reservationRepository.GetAll();
        }
        public List<AccommodationReservation> GetReservationsByOwner(int ownerId)
        {
            return _reservationRepository.GetAll()
                        .Where(r => r.Accommodation.OwnerId == ownerId)
                        .ToList();
        }

    }
}
