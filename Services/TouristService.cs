using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BookingApp.Domain.IRepositories;
using BookingApp.Domain.Models;
using BookingApp.Repositories;

namespace BookingApp.Services
{
    public class TouristService
    {
        private readonly ITouristRepository _touristRepository;
        private readonly TourReservationService _tourReservationService;

        public TouristService(ITouristRepository touristRepository)
        {
            _touristRepository = touristRepository;
            _tourReservationService = new TourReservationService(Injector.Injector.CreateInstance<ITourReservationRepository>());

        }
        public List<Tourists> GetAll()
        {
            return _touristRepository.GetAll();
        }

        public Tourists Update(Tourists tourists)
        {
            return _touristRepository.Update(tourists);
        }
        public ObservableCollection<Tourists> LoadTourists(Tour tour, TourStartTime ts)
        {
            if (tour == null || ts == null) return new();
            var kp = (tour.KeyPoints ?? new()).ToDictionary(k => k.Id, k => k.Name);

            return new ObservableCollection<Tourists>(
                _tourReservationService.GetAll()
                    .Where(r => r.TourId == tour.Id)
                    .SelectMany(r => r.Tourists ?? Enumerable.Empty<Tourists>())
                    .Where(t => t.TourStartTimeId == ts.Id)
                    .Select(t => { t.JoinedKeyPointName = kp.TryGetValue(t.JoinedKeyPoint, out var n) ? n : "Unknown"; return t; })
            );
        }

        public void MarkTouristArrived(Tourists tourist, ObservableCollection<KeyPoint> keypoints)
        {
            var lastVisitedKeypoint = keypoints.LastOrDefault(kp => kp.IsVisited);
            if (lastVisitedKeypoint != null)
            {
                tourist.HasArrived = true;
                tourist.JoinedKeyPoint = lastVisitedKeypoint.Id;
                tourist.JoinedKeyPointName = lastVisitedKeypoint.Name;
                _touristRepository.Update(tourist);
            }
        }
    }
}
