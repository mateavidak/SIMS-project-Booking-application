using BookingApp.Domain.IRepositories;
using BookingApp.Domain.Models;
using BookingApp.Serializer;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace BookingApp.Repositories
{
    public class TourReservationRepository :ITourReservationRepository
    {
        private const string ReservationPath = "../../../Resources/Data/tour_reservations.csv";
        private const string TouristsPath = "../../../Resources/Data/tourists.csv";

        private List<TourReservation> _reservations;

        public TourReservationRepository()
        {
            TourReservation.LoadFromTwoFiles(ReservationPath, TouristsPath);
            _reservations = TourReservation.GetAll();
        }

        public List<TourReservation> GetAll()
        {
            TourReservation.LoadFromTwoFiles(ReservationPath, TouristsPath);
            return TourReservation.GetAll();
        }

        public TourReservation Save(TourReservation reservation)
        {
            reservation.TourReservationId = NextId();
            TourReservation.DodajRezervaciju(reservation);
            TourReservation.SaveToTwoFiles(ReservationPath, TouristsPath);
            return reservation;
        }

        public int NextId()
        {
            _reservations = TourReservation.GetAll();
            if (_reservations.Count < 1)
            {
                return 1;
            }
            return _reservations.Max(r => r.TourReservationId) + 1;
        }

        public void Delete(TourReservation reservation)
        {
            _reservations = TourReservation.GetAll();
            TourReservation updated = _reservations.Find(r => r.TourReservationId == reservation.TourReservationId);
            if (updated != null)
            {
                _reservations.Remove(updated);
                TourReservation.Clear();
                foreach (var rez in _reservations)
                {
                    TourReservation.DodajRezervaciju(rez);
                }
                TourReservation.SaveToTwoFiles(ReservationPath, TouristsPath);
            }
        }

        public TourReservation Update(TourReservation reservation)
        {
            _reservations = TourReservation.GetAll();
            TourReservation current = _reservations.Find(r => r.TourReservationId == reservation.TourReservationId);
            int index = _reservations.IndexOf(current);
            _reservations.Remove(current);
            _reservations.Insert(index, reservation);
            TourReservation.Clear();
            foreach (var rez in _reservations)
            {
                TourReservation.DodajRezervaciju(rez);
            }
            TourReservation.SaveToTwoFiles(ReservationPath, TouristsPath);
            return reservation;
        }

        public List<TourReservation> GetByTourId(int tourId)
        {
            return TourReservation.GetAll().FindAll(r => r.TourId == tourId);
        }

        public List<TourReservation> GetReservationsByTouristId(int touristId)
        {
            TourReservation.LoadFromTwoFiles(ReservationPath, TouristsPath);
            return TourReservation.GetAll()
                .Where(r => r.Turisti.Any(t => t.TouristId == touristId))
                .ToList();
        }


        public void SaveAll(List<TourReservation> reservations)
        {
            TourReservation.Clear();
            foreach (var rez in reservations)
            {
                TourReservation.DodajRezervaciju(rez);
            }
            TourReservation.SaveToTwoFiles(ReservationPath, TouristsPath);
        }

        public int GetUkupanBrojTuristaZaTuru(int tourId)
        {
            return TourReservation.GetAll()
                .Where(r => r.TourId == tourId)
                .Sum(r => r.Turisti.Count);
        }
    }
}