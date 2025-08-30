using System.Collections.Generic;
using System.Linq;
using BookingApp.Domain.IRepositories;
using BookingApp.Domain.Models;

namespace BookingApp.Services
{
    public class TourReservationService
    {
        private readonly ITourReservationRepository _repo;

        public TourReservationService(ITourReservationRepository repo)
        {
            _repo = repo;
        }


        public List<TourReservation> GetAll() => _repo.GetAll();


        public List<TourReservation> GetByTourId(int tourId) =>
            _repo.GetAll().Where(r => r.TourId == tourId).ToList();

        public List<TourReservation> GetReservationsByTouristId(int touristId) =>
            _repo.GetAll().Where(r => r.Tourists.Any(t => t.TouristId == touristId)).ToList();

        public int GetUkupanBrojTuristaZaTuru(int tourId) =>
            _repo.GetAll().Where(r => r.TourId == tourId).Sum(r => r.Tourists.Count);


        public Dictionary<int, int> GetZauzetaMestaPoTuri() =>
            _repo.GetAll()
                 .GroupBy(r => r.TourId)
                 .ToDictionary(g => g.Key, g => g.Sum(r => r.Tourists.Count));
    }
}

