using BookingApp.Domain.IRepositories;
using BookingApp.Domain.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace BookingApp.Repositories
{
    public class TourReservationRepository : ITourReservationRepository
    {
        private const string ReservationPath = "../../../Resources/Data/tour_reservations.csv";
        private const string TouristsPath = "../../../Resources/Data/tourists.csv";

        private List<TourReservation> _reservations;
        private List<Tourists> _tourists;

        public TourReservationRepository()
        {
            LoadData();
        }

        private void LoadData()
        {
            _tourists = LoadCsv(TouristsPath, parts => new Tourists
            {
                TouristId = int.Parse(parts[0]),
                FirstName = parts[1],
                LastName = parts[2],
                Age = int.Parse(parts[3]),
                ReservationId = int.Parse(parts[4]),
                JoinedKeyPoint = int.Parse(parts[5]),
                TourStartTimeId = int.Parse(parts[6]),
                HasArrived = bool.Parse(parts[7])
            });

            var allTours = new TourRepository().GetAll();

            _reservations = LoadCsv(ReservationPath, parts =>
            {
                var res = new TourReservation
                {
                    TourReservationId = int.Parse(parts[0]),
                    TourId = int.Parse(parts[1]),
                    Tourists = parts[3].Split(',', StringSplitOptions.RemoveEmptyEntries)
                                      .Select(id => _tourists.FirstOrDefault(t => t.TouristId == int.Parse(id)))
                                      .Where(t => t != null)
                                      .Select(t => { t.ReservationId = int.Parse(parts[0]); return t; })
                                      .ToList()
                };
                var tour = allTours.FirstOrDefault(t => t.Id == res.TourId);
                res.Tour = tour;
                res.TourName = tour?.Name;
                res.ReservationDate = tour?.TourStartTimes.FirstOrDefault()?.DateStart ?? DateTime.Today;
                return res;
            });
        }

        private List<T> LoadCsv<T>(string path, Func<string[], T> parser)
        {
            if (!File.Exists(path)) return new List<T>();
            return File.ReadAllLines(path)
                       .Select(line => parser(line.Split('|')))
                       .ToList();
        }

        private void SaveData()
        {
            File.WriteAllLines(TouristsPath, _tourists.Select(t =>
                $"{t.TouristId}|{t.FirstName}|{t.LastName}|{t.Age}|{t.ReservationId}|{t.JoinedKeyPoint}|{t.TourStartTimeId}|{t.HasArrived}"
            ));

            File.WriteAllLines(ReservationPath, _reservations.Select(r =>
                $"{r.TourReservationId}|{r.TourId}|{r.TouristNumber}|{string.Join(",", r.Tourists.Select(t => t.TouristId))}"
            ));
        }

        private void CommitChanges(Action<List<TourReservation>> action)
        {
            action(_reservations);
            _tourists = _reservations.SelectMany(r => r.Tourists).ToList();
            SaveData();
        }

        public TourReservation Save(TourReservation reservation)
        {
            reservation.TourReservationId = NextId();
            CommitChanges(res => res.Add(reservation));
            return reservation;
        }

        public TourReservation Update(TourReservation reservation)
        {
            CommitChanges(res =>
            {
                int index = res.FindIndex(r => r.TourReservationId == reservation.TourReservationId);
                if (index >= 0) res[index] = reservation;
            });
            return reservation;
        }

        public void Delete(TourReservation reservation)
        {
            CommitChanges(res => res.RemoveAll(r => r.TourReservationId == reservation.TourReservationId));
        }

        public void SaveAll(List<TourReservation> reservations)
        {
            CommitChanges(_ => _reservations = reservations);
        }

        public List<TourReservation> GetAll() => _reservations;

        public TourReservation GetById(int id) =>
            _reservations.FirstOrDefault(r => r.TourReservationId == id);

        public int NextId() => _reservations.Count > 0 ? _reservations.Max(r => r.TourReservationId) + 1 : 1;
    }
}
