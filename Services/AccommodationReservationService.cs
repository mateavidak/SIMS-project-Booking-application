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
                .ToList();

            List<DateTime> availableDates = new List<DateTime>();

            for (DateTime date = startDate; date <= endDate.AddDays(-requestedDays + 1); date = date.AddDays(1))
            {
                bool isFree = true;
                for (int i = 0; i < requestedDays; i++)
                {
                    DateTime checkDate = date.AddDays(i);
                    if (reservations.Any(r => checkDate >= r.StartDate && checkDate <= r.EndDate))
                    {
                        isFree = false;
                        break;
                    }
                }
                if (isFree)
                    availableDates.Add(date);
            }

            return availableDates;
        }

        public AccommodationReservation CreateReservation(Accommodation accommodation, User user, DateTime startDate, int days, int guests)
        {
            int newId = _reservationRepository.GetAll().Count + 1;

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

        public bool CheckAvailability(AccommodationReservation reservation, DateTime newStart, DateTime newEnd)
        {
            var reservations = _reservationRepository.GetAll()
                .Where(r => r.Accommodation.Id == reservation.Accommodation.Id && r.Id != reservation.Id)
                .ToList();

            for (DateTime d = newStart; d <= newEnd; d = d.AddDays(1))
            {
                if (reservations.Any(r => d >= r.StartDate && d <= r.EndDate))
                    return false;
            }
            return true;
        }

        public void UpdateReservationDates(AccommodationReservation reservation, DateTime newStart, DateTime newEnd)
        {
            var existing = _reservationRepository.GetById(reservation.Id);
            if (existing != null)
            {
                existing.StartDate = newStart;
                existing.EndDate = newEnd;
                _reservationRepository.Update(existing);
                _reservationRepository.Save();
            }
        }

    }
}
