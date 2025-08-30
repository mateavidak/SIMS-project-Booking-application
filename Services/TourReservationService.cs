/*using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BookingApp.Domain.IRepositories;
using BookingApp.Domain.Models;
using BookingApp.Repositories;

namespace BookingApp.Services
{
    public class TourReservationService
    {
        private readonly ITourReservationRepository _tourReservationRepository;


        public TourReservationService(ITourReservationRepository tourReservationRepository)
        {
            _tourReservationRepository = tourReservationRepository;
        }

        public List<TourReservation> GetByTourId(int tourId)
        {
            return _tourReservationRepository.GetByTourId(tourId);
        }
        public List<TourReservation> GetAll()
        {
            return _tourReservationRepository.GetAll();
        }
    }
}*/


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

        // Vraća sve rezervacije
        public List<TourReservation> GetAll() => _repo.GetAll();

        // Vraća rezervacije za određenu turu
        public List<TourReservation> GetByTourId(int tourId) =>
            _repo.GetAll().Where(r => r.TourId == tourId).ToList();

        // Vraća rezervacije za određenog turistu
        public List<TourReservation> GetReservationsByTouristId(int touristId) =>
            _repo.GetAll().Where(r => r.Turisti.Any(t => t.TouristId == touristId)).ToList();

        // Vraća ukupan broj turista za određenu turu
        public int GetUkupanBrojTuristaZaTuru(int tourId) =>
            _repo.GetAll().Where(r => r.TourId == tourId).Sum(r => r.Turisti.Count);

        // Vraća broj zauzetih mesta po tura ID
        public Dictionary<int, int> GetZauzetaMestaPoTuri() =>
            _repo.GetAll()
                 .GroupBy(r => r.TourId)
                 .ToDictionary(g => g.Key, g => g.Sum(r => r.Turisti.Count));
    }
}

