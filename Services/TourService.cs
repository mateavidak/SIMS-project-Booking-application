using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using BookingApp.Domain.IRepositories;
using BookingApp.Domain.Models;
using BookingApp.Repositories;
using BookingApp.View;
using static BookingApp.Services.DTO.TourSearchDTO;

namespace BookingApp.Services
{
    public class TourService
    {
        private readonly ITourRepository _tourRepository;
        private readonly TourReservationService _tourReservationService;


        public TourService(ITourRepository tourRepository)
        {
            _tourRepository = tourRepository;
            _tourReservationService = new TourReservationService(Injector.Injector.CreateInstance<ITourReservationRepository>());

        }
        private List<Tour> _tours;

        public List<Tour> SearchTours(TourSearchParameters parameters)
        {
            return _tours.Where(t =>
            (parameters.City == null || t.Location.City.ToLower().Contains(parameters.City.ToLower())) &&
            (parameters.Country == null || t.Location.Country.ToLower().Contains(parameters.Country.ToLower())) &&
            (!parameters.DurationHours.HasValue || t.DurationHours == parameters.DurationHours.Value) &&
            (string.IsNullOrEmpty(parameters.Language) || t.Language.ToLower() == parameters.Language.ToLower()) &&
            (!parameters.NumberOfPeople.HasValue || parameters.NumberOfPeople.Value <= t.MaxTourists)
            ).ToList();
        }
        public ObservableCollection<Tour> GetFinishedTours(ObservableCollection<Tour> allTours)
        {
            var finishedTours = new ObservableCollection<Tour>();
            var finishedToursStartTimes = new ObservableCollection<TourStartTime>();

            foreach (var tour in allTours)
            {
                var finishedStartTime = tour.TourStartTimes?.FirstOrDefault(st => st.Finished);
                if (finishedStartTime != null)
                {
                    finishedTours.Add(tour);
                    finishedToursStartTimes.Add(finishedStartTime);
                }
            }

            return finishedTours;
        }

        public ObservableCollection<Tour> FilterToursByYear(ObservableCollection<Tour> allTours, int? year)
        {
            var filtered = allTours.Where(t =>
                t.TourStartTimes.Any(st => st.Finished && (!year.HasValue || st.DateStart.Year == year.Value)))
                .ToList();

            var filteredTours = new ObservableCollection<Tour>();

            foreach (var tour in filtered)
            {
                var finishedStartTime = tour.TourStartTimes?.FirstOrDefault(st => st.Finished);
                if (finishedStartTime != null)
                {
                    filteredTours.Add(tour);
                }
            }

            return filteredTours;
        }

        public Tour GetMostVisitedTour(List<Tour> finishedTours, List<TourStartTime> filteredStartTimes)
        {
            if (finishedTours == null || !finishedTours.Any())
                return null;

            return finishedTours
                .OrderByDescending(t => t.TourStartTimes
                    .Where(st => filteredStartTimes.Contains(st))
                    .SelectMany(st => _tourReservationService.GetByTourId(t.Id))
                    .SelectMany(r => r.Turisti)
                    .Count(tu => tu.HasArrived))
                .FirstOrDefault();
        }

        public (List<Tour> tours, List<TourStartTime> startTimes) GetFinishedTours(int? year)
        {
            var allTours = _tourRepository.GetAll();

            var finishedTours = new List<Tour>();
            var finishedStartTimes = new List<TourStartTime>();

            foreach (var tour in allTours)
            {
                // filtriraj samo završene start time-ove
                var finished = tour.TourStartTimes?
                    .Where(st => st.Finished && (!year.HasValue || st.DateStart.Year == year.Value))
                    .ToList();

                if (finished != null && finished.Any())
                {
                    finishedTours.Add(tour);
                    finishedStartTimes.AddRange(finished);
                }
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

            int under18 = tourists.Count(t => t.Age < 18);
            int between18And50 = tourists.Count(t => t.Age >= 18 && t.Age <= 50);
            int over50 = tourists.Count(t => t.Age > 50);

            return (under18, between18And50, over50);
        }

        public (Tour tour, TourStartTime startTime, int attendedCount)? GetMostVisitedTourWithStats(
            List<Tour> tours,
            List<TourStartTime> startTimes,
            ITourReservationRepository reservationRepo)
        {
            var mostVisitedTour = GetMostVisitedTour(tours, startTimes);
            if (mostVisitedTour == null) return null;

            var startTime = mostVisitedTour.TourStartTimes
                .FirstOrDefault(st => startTimes.Contains(st));

            var reservations = reservationRepo.GetByTourId(mostVisitedTour.Id)
                .Where(r => r.Tour.TourStartTimes.Any(st => st.Id == startTime?.Id))
                .ToList();

            var attendedCount = reservations
                .SelectMany(r => r.Turisti)
                .Count(t => t.HasArrived);

            return (mostVisitedTour, startTime, attendedCount);
        }

        public (DateTime date, int under18, int between18And50, int over50, int attendedCount) GetTourStatistics(
            Tour tour,
            TourStartTime startTime,
            ITourReservationRepository reservationRepo)
        {
            var (under18, between18And50, over50) = GetTouristAgeCategories(tour, startTime);

            var reservations = reservationRepo.GetByTourId(tour.Id)
                .Where(r => r.Tour.TourStartTimes.Any(st => st.Id == startTime.Id))
                .ToList();

            var attendedCount = reservations
                .SelectMany(r => r.Turisti)
                .Count(t => t.HasArrived);

            return (startTime.DateStart, under18, between18And50, over50, attendedCount);
        }

    }
}

