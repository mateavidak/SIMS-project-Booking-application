using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BookingApp.Domain.IRepositories;
using BookingApp.Domain.Models;
using BookingApp.Repositories;
using BookingApp.Serializer;
using BookingApp.Services.DTO;
using BookingApp.View.Guide;
using BookingApp.Properties;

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
            if (st.Finished)
                return Resources.TourAlreadyFinished;

            if (st.EmptySpots == tour.MaxTourists)
                return Resources.NoReservations;

            return null;
        }
        public bool IsGuideActiveElsewhere(User guide, int excludeTourId)
        {
            var activeOtherTours = GetAll()
                .Where(s => s.Started && !s.Finished && s.TourId != excludeTourId)
                .Select(s => s.TourId)
                .Distinct();

            foreach (var tourId in activeOtherTours)
            {
                var tour = _tourRepository.GetById(tourId);
                if (tour != null && tour.GuideId == guide.Id)
                    return true;
            }
            return false;
        }
        public IReadOnlyList<TourStartTime> AddToTour(int tourId, int maxTourists, IEnumerable<TourStartTime> startTimes)
        {
            if (startTimes == null) return Array.Empty<TourStartTime>();
            var saved = new List<TourStartTime>();
            foreach (var startTime in startTimes)
            {
                startTime.TourId = tourId;
                startTime.EmptySpots = maxTourists;
                saved.Add(_tourStartTimeRepository.Save(startTime));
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

        public List<TourStartTimeDTO> GetAllDTO()
        {
            return _tourStartTimeRepository.GetAll()
                .Where(st => st != null)
                .Select(st => new TourStartTimeDTO(st))
                .ToList();
        }

        public TourStartTimeDTO UpdateDTO(TourStartTimeDTO tourStartTime)
        {
            if (tourStartTime == null) throw new ArgumentNullException(nameof(tourStartTime));
            var updated = _tourStartTimeRepository.Update(tourStartTime.ToEntity());
            return new TourStartTimeDTO(updated);
        }

        public void DeleteDTO(TourStartTimeDTO tourStartTime)
        {
            if (tourStartTime == null) throw new ArgumentNullException(nameof(tourStartTime));
            _tourStartTimeRepository.Delete(tourStartTime.ToEntity());
        }

        public TourStartTimeDTO GetByIdDTO(int id)
        {
            var entity = _tourStartTimeRepository.GetById(id);
            return entity == null ? null : new TourStartTimeDTO(entity);
        }

        public TourStartTimeDTO? GetTodayStartTimeDTO(TourDTO tour, DateTime today)
            => tour.TourStartTimes?
                   .FirstOrDefault(t => t.DateStart.Date == today.Date);

        public string? ValidateStartTimeStatusDTO(TourStartTimeDTO st, TourDTO tour)
        {
            if (st.Finished)
                return Resources.TourAlreadyFinished;

            if (st.EmptySpots == tour.MaxTourists)
                return Resources.NoReservations;

            return null;
        }

        public bool IsGuideActiveElsewhereDTO(User guide, int excludeTourId)
        {
            var activeOtherTours = GetAll()
                .Where(s => s.Started && !s.Finished && s.TourId != excludeTourId)
                .Select(s => s.TourId)
                .Distinct();

            foreach (var tourId in activeOtherTours)
            {
                var tour = _tourRepository.GetById(tourId);
                if (tour != null && tour.GuideId == guide.Id)
                    return true;
            }
            return false;
        }

        public IReadOnlyList<TourStartTimeDTO> AddToTourDTO(int tourId, int maxTourists, IEnumerable<TourStartTimeDTO> startTimes)
        {
            if (startTimes == null) return Array.Empty<TourStartTimeDTO>();
            var saved = new List<TourStartTimeDTO>();
            foreach (var startTime in startTimes)
            {
                startTime.TourId = tourId;
                startTime.EmptySpots = maxTourists;
                var entity = _tourStartTimeRepository.Save(startTime.ToEntity());
                saved.Add(new TourStartTimeDTO(entity));
            }
            return saved;
        }

        public IReadOnlyList<TourStartTimeDTO> GetUpcomingCancelableStartsDTO(TourDTO tour, DateTime now)
        {
            if (tour?.TourStartTimes == null) return Array.Empty<TourStartTimeDTO>();
            return tour.TourStartTimes
                .Where(st => st.DateStart > now && !st.Started && !st.Finished)
                .OrderBy(st => st.DateStart)
                .ToList();
        }



    }
}
