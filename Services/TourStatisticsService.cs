using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BookingApp.Domain.IRepositories;
using BookingApp.Domain.Models;
using BookingApp.Services.DTO;

namespace BookingApp.Services
{
    public class TourStatisticsService
    {
        private readonly ITourRepository _tourRepository;
        private readonly TourReservationService _tourReservationService;
        private readonly TourStartTimeService _tourStartTimeService;
        private readonly TouristService _touristService;
        public TourStatisticsService(ITourRepository tourRepository)
        {
            _tourRepository = tourRepository;
            _tourReservationService = new TourReservationService(Injector.Injector.CreateInstance<ITourReservationRepository>());
            _tourStartTimeService = new TourStartTimeService(Injector.Injector.CreateInstance<ITourStartTimeRepository>(), Injector.Injector.CreateInstance<ITourRepository>());
            _touristService = new TouristService(Injector.Injector.CreateInstance<ITouristRepository>());
        }
        private static bool MatchesYear(TourStartTime st, int? year) =>st.Finished && (!year.HasValue || st.DateStart.Year == year.Value);
        public ObservableCollection<Tour> FilterToursByYear(ObservableCollection<Tour> allTours, int? year)
        {
            var result = allTours
                ?.Where(t => t.TourStartTimes != null && t.TourStartTimes.Any(st => MatchesYear(st, year)))
                .ToList() ?? new List<Tour>();

            return new ObservableCollection<Tour>(result);
        }
        private static HashSet<int> ToIdSet(IEnumerable<TourStartTime> startTimes) => new HashSet<int>(startTimes?.Select(st => st.Id) ?? Enumerable.Empty<int>());
        private static int CountArrivedForTourStartTimes(int tourId,HashSet<int> targetStartTimeIds,ITourReservationRepository reservationRepo)
        {
            if (targetStartTimeIds == null || targetStartTimeIds.Count == 0) return 0;

            var reservations = reservationRepo.GetByTourId(tourId);
            return reservations
                .Where(r => r.Tour?.TourStartTimes != null &&
                            r.Tour.TourStartTimes.Any(st => targetStartTimeIds.Contains(st.Id)))
                .SelectMany(r => r.Turisti ?? Enumerable.Empty<Tourists>())
                .Count(t => t.HasArrived);
        }
        public Tour GetMostVisitedTour(List<Tour> finishedTours,List<TourStartTime> filteredStartTimes, ITourReservationRepository reservationRepo)
        {
            if (finishedTours == null || finishedTours.Count == 0) return null;

            var targetIds = new HashSet<int>(filteredStartTimes?.Select(st => st.Id)
                                             ?? Enumerable.Empty<int>());

            return finishedTours
                .OrderByDescending(t =>
                    CountArrivedForTourStartTimes(t.Id, targetIds, reservationRepo))
                .FirstOrDefault();
        }
        private static List<TourStartTime> GetFinishedStartTimesForTour(Tour tour, int? year) =>
        tour.TourStartTimes?
        .Where(st => MatchesYear(st, year))
        .ToList() ?? new List<TourStartTime>();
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

        public (int under18, int between18And50, int over50) GetTouristAgeCategories(Tour tour, TourStartTime startTime)
        {
            var reservations = _tourReservationService.GetByTourId(tour.Id)
                .Where(r => r.Tour.TourStartTimes.Any(st => st.Id == startTime.Id))
                .ToList();

            var tourists = reservations.SelectMany(r => r.Turisti)
                                       .Where(t => t.HasArrived)
                                       .ToList();

            int under18 = 0, between18And50 = 0, over50 = 0;

            foreach (var t in tourists)
            {
                switch (t.Age)
                {
                    case < 18:
                        under18++;
                        break;
                    case <= 50:
                        between18And50++;
                        break;
                    default:
                        over50++;
                        break;
                }
            }

            return (under18, between18And50, over50);
        }

        public (Tour tour, List<TourStartTime> startTimes, int attendedCount)? GetMostVisitedTourWithStats(List<Tour> tours, List<TourStartTime> startTimes,ITourReservationRepository reservationRepo)
        {
            var mostVisitedTour = GetMostVisitedTour(tours, startTimes, reservationRepo);
            if (mostVisitedTour == null) return null;

            var finishedStartTimes = mostVisitedTour.TourStartTimes?
                .Where(st => startTimes.Any(s => s.Id == st.Id))
                .ToList() ?? new List<TourStartTime>();

            var attendedCount = CountArrivedForTourStartTimes(
                mostVisitedTour.Id,
                new HashSet<int>(finishedStartTimes.Select(st => st.Id)),
                reservationRepo);

            return (mostVisitedTour, finishedStartTimes, attendedCount);
        }
        public (DateTime date, int under18, int between18And50, int over50, int attendedCount) GetTourStatistics(Tour tour,TourStartTime startTime, ITourReservationRepository reservationRepo)
        {
            var (under18, between18And50, over50) = GetTouristAgeCategories(tour, startTime);

            var attendedCount = CountArrivedForTourStartTimes(
                tour.Id,
                new HashSet<int> { startTime.Id },
                reservationRepo);

            return (startTime.DateStart, under18, between18And50, over50, attendedCount);
        }
    }
}
