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
    public class KeyPointService
    {
        private readonly IKeyPointRepository _keyPointRepository;

        public KeyPointService(IKeyPointRepository keyPointRepository)
        {
            _keyPointRepository = keyPointRepository;
        }

        public IReadOnlyList<KeyPoint> AddToTour(int tourId, IEnumerable<KeyPoint> keyPoints)
        {
            if (keyPoints == null) return Array.Empty<KeyPoint>();
            var saved = new List<KeyPoint>();
            foreach (var kp in keyPoints)
            {
                kp.TourId = tourId;
                saved.Add(_keyPointRepository.Save(kp));
            }
            return saved;
        }
        public List<KeyPoint> GetAll()
        {
            return _keyPointRepository.GetAll();
        }

        public KeyPoint Update(KeyPoint keyPoint)
        {
            return _keyPointRepository.Update(keyPoint);
        }
        public ObservableCollection<KeyPoint> LoadKeypoints(Tour tour)
        {
            var keypoints = new ObservableCollection<KeyPoint>(tour.KeyPoints);
            if (keypoints.Count > 0)
            {
                keypoints[0].IsVisited = true;
                _keyPointRepository.Update(keypoints[0]);
            }
            return keypoints;
        }

        public void MarkVisitKeypoint(KeyPoint item)
        {
            if (item == null)
                return;

            item.IsVisited = true;
            _keyPointRepository.Update(item);
        }
    }
}
