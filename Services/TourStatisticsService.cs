using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using BookingApp.Domain.IRepositories;
using BookingApp.Domain.Models;
using BookingApp.Services.DTO;

namespace BookingApp.Services
{
    public class TourStatisticsService
    {
        private readonly ITourRepository _tourRepository;
        private readonly TourReservationService _tourReservationService;

        public TourStatisticsService(ITourRepository tourRepository)
        {
            _tourRepository = tourRepository;
            _tourReservationService = new TourReservationService(
                Injector.Injector.CreateInstance<ITourReservationRepository>());
        }

        private static bool MatchesYear(TourStartTime st, int? year) =>
       st != null && st.Finished && (!year.HasValue || st.DateStart.Year == year.Value);

        private static List<TourStartTime> GetFinishedStartTimesForTour(Tour tour, int? year) =>
            tour.TourStartTimes?
                .Where(st => MatchesYear(st, year))
                .ToList() ?? new List<TourStartTime>();

        private static (int under18, int between18And50, int over50)
            BucketAgeCounts(IEnumerable<Tourists> tourists)
        {
            int u18 = 0, b18_50 = 0, o50 = 0;
            foreach (var t in tourists)
            {
                switch (t.Age)
                {
                    case < 18: u18++; break;
                    case <= 50: b18_50++; break;
                    default: o50++; break;
                }
            }
            return (u18, b18_50, o50);
        }
        private int CountArrivedForTourStartTimes(int tourId, HashSet<int> targetStartTimeIds)
        {
            if (targetStartTimeIds == null || targetStartTimeIds.Count == 0) return 0;

            var reservations = _tourReservationService.GetByTourId(tourId) ?? new List<TourReservation>();

            return reservations
                .Where(r => r.Tour?.TourStartTimes != null &&
                            r.Tour.TourStartTimes.Any(st => targetStartTimeIds.Contains(st.Id)))
                .SelectMany(r => r.Tourists ?? Enumerable.Empty<Tourists>())
                .Count(t => t.HasArrived);
        }

        public ObservableCollection<Tour> FilterToursByYear(ObservableCollection<Tour> allTours, int? year)
        {
            var result = allTours?
                .Where(t => t.TourStartTimes != null && t.TourStartTimes.Any(st => MatchesYear(st, year)))
                .ToList() ?? new List<Tour>();

            return new ObservableCollection<Tour>(result);
        }

        public (List<Tour> tours, List<TourStartTime> startTimes) GetFinishedTours(int? year)
        {
            var allTours = _tourRepository.GetAll() ?? new List<Tour>();

            var finishedTours = new List<Tour>();
            var finishedStartTimes = new List<TourStartTime>();

            foreach (var tour in allTours)
            {
                var finished = GetFinishedStartTimesForTour(tour, year);
                if (finished.Count == 0) continue;

                finishedTours.Add(tour);
                finishedStartTimes.AddRange(finished);
            }

            return (finishedTours, finishedStartTimes);
        }
        public Tour GetMostVisitedTour(List<Tour> finishedTours, List<TourStartTime> filteredStartTimes)
        {
            if (finishedTours == null || finishedTours.Count == 0) return null;

            var targetIds = new HashSet<int>(filteredStartTimes?.Select(st => st.Id)
                                             ?? Enumerable.Empty<int>());

            return finishedTours
                .OrderByDescending(t => CountArrivedForTourStartTimes(t.Id, targetIds))
                .FirstOrDefault();
        }

        public (int under18, int between18And50, int over50)
            GetTouristAgeCategories(Tour tour, TourStartTime startTime)
        {
            var tourists = _tourReservationService.GetByTourId(tour.Id)
                .Where(r => r.Tour?.TourStartTimes != null &&
                            r.Tour.TourStartTimes.Any(st => st.Id == startTime.Id))
                .SelectMany(r => r.Tourists ?? Enumerable.Empty<Tourists>())
                .Where(t => t.HasArrived);

            return BucketAgeCounts(tourists);
        }

        public (Tour tour, List<TourStartTime> startTimes, int attendedCount)?
            GetMostVisitedTourWithStats(List<Tour> tours, List<TourStartTime> startTimes)
        {
            var mostVisitedTour = GetMostVisitedTour(tours, startTimes);
            if (mostVisitedTour == null) return null;

            var finishedStartTimes = mostVisitedTour.TourStartTimes?
                .Where(st => startTimes.Any(s => s.Id == st.Id))
                .ToList() ?? new List<TourStartTime>();

            var targetIds = new HashSet<int>(startTimes.Select(s => s.Id));
            var finishedIds = new HashSet<int>(mostVisitedTour.TourStartTimes?
                .Where(st => targetIds.Contains(st.Id))
                .Select(st => st.Id) ?? Enumerable.Empty<int>());

            var attendedCount = CountArrivedForTourStartTimes(mostVisitedTour.Id, finishedIds);

            return (mostVisitedTour, finishedStartTimes, attendedCount);
        }

        public (DateTime date, int under18, int between18And50, int over50, int attendedCount)
            GetTourStatistics(Tour tour, TourStartTime startTime)
        {
            var (under18, between18And50, over50) = GetTouristAgeCategories(tour, startTime);

            var attendedCount = CountArrivedForTourStartTimes(
                tour.Id,
                new HashSet<int> { startTime.Id });

            return (startTime.DateStart, under18, between18And50, over50, attendedCount);
        }
    }
}
