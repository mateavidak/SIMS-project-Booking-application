using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BookingApp.Domain.IRepositories;
using BookingApp.Domain.Models;
using BookingApp.Repositories;
using BookingApp.Serializer;
using BookingApp.View.Guide;

namespace BookingApp.Services
{
    public class TourStartTimeService
    {
        private readonly ITourStartTimeRepository _tourStartTimeRepository;
        private readonly ITourRepository _tourRepository;

        public TourStartTimeService(ITourStartTimeRepository tourStartTimeRepository, ITourRepository tourRepository)
        {
            _tourStartTimeRepository = tourStartTimeRepository;
            _tourRepository = tourRepository;
        }

        public List<TourStartTime> GetAll()
        {
            return _tourStartTimeRepository.GetAll();
        }

        public TourStartTime Update(TourStartTime tourStartTime)
        {
            return _tourStartTimeRepository.Update(tourStartTime);
        }
        public void Delete(TourStartTime tourStartTime)
        {
            if (tourStartTime == null)
                throw new ArgumentNullException(nameof(tourStartTime));

            _tourStartTimeRepository.Delete(tourStartTime);
        }
        public TourStartTime GetById(int id)
        {
            return _tourStartTimeRepository.GetById(id);
        }
        public TourStartTime? GetTodayStartTime(Tour tour, DateTime today)
    => tour.TourStartTimes?.FirstOrDefault(t => t.DateStart.Date == today.Date);

        public string? ValidateStartTimeStatus(TourStartTime st, Tour tour)
        {
            if (st.Finished) return "Tour already finished.";
            if (st.EmptySpots == tour.MaxTourists) return "You have no reservations.";
            return null;
        }

        public bool IsGuideActiveElsewhere(User guide, int excludeTourId)
        {
            var activeTourIds = GetAll()
                .Where(t => t.Started && !t.Finished && t.TourId != excludeTourId)
                .Select(t => t.TourId)
                .Distinct()
                .ToList();

            if (activeTourIds.Count == 0) return false;

            var activeTours = activeTourIds
                .Select(id => _tourRepository.GetById(id))
                .Where(t => t != null);

            return activeTours.Any(t => t!.GuideId == guide.Id);

        }
        public IReadOnlyList<TourStartTime> AddToTour(int tourId, int maxTourists, IEnumerable<TourStartTime> times)
        {
            if (times == null) return Array.Empty<TourStartTime>();
            var saved = new List<TourStartTime>();
            foreach (var t in times)
            {
                t.TourId = tourId;
                t.EmptySpots = maxTourists;
                saved.Add(_tourStartTimeRepository.Save(t));
            }
            return saved;
        }
        public IReadOnlyList<TourStartTime> GetUpcomingCancelableStarts(Tour tour, DateTime now)
        {
            if (tour?.TourStartTimes == null) return Array.Empty<TourStartTime>();
            return tour.TourStartTimes
                .Where(st => st.DateStart > now && !st.Started && !st.Finished)
                .OrderBy(st => st.DateStart)
                .ToList();
        }


    }
}
