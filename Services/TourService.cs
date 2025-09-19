using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using BookingApp.Domain.IRepositories;
using BookingApp.Domain.Models;
using BookingApp.Repositories;
using BookingApp.Services.DTO;
using BookingApp.View;
using static BookingApp.Services.DTO.TourSearchDTO;

namespace BookingApp.Services
{
    public class TourService
    {
        private readonly ITourRepository _tourRepository;

        private readonly TourStartTimeService _tourStartTimeService;
        private readonly TourLifecycleService _tourLifecycleService;
        public TourService(ITourRepository tourRepository)
        {
            _tourRepository = tourRepository;
            _tourStartTimeService = new TourStartTimeService(Injector.Injector.CreateInstance<ITourStartTimeRepository>(),Injector.Injector.CreateInstance<ITourRepository>());
            _tourLifecycleService = new TourLifecycleService(_tourStartTimeService,Injector.Injector.CreateInstance<ITourRepository>());


        }

        public ObservableCollection<Tour> GetToursByGuide(User guide)
        {
            return new ObservableCollection<Tour>(_tourRepository.GetByUser(guide));
        }

        public ObservableCollection<Tour> GetTodayTours(User guide)
        {
            var result = new ObservableCollection<Tour>();
            if (guide == null) return result;

            var tours = _tourRepository.GetByUser(guide) ?? Enumerable.Empty<Tour>();
            var today = DateTime.Today;

            foreach (var tour in tours.Where(t => t is not null))
            {

                var src = tour.TourStartTimes ?? Enumerable.Empty<TourStartTime>();


                var todayStartTime = src
                    .Where(d => d != null && d.DateStart.Date == today)
                    .OrderBy(d => d.DateStart)
                    .FirstOrDefault();

                if (todayStartTime == null) continue;


                tour.TourStartTimes = new List<TourStartTime> { todayStartTime };
                result.Add(tour);

            }

            return result;
        }


        public ObservableCollection<Tour> GetFinishedTours(User guide)
        {
            var result = new ObservableCollection<Tour>();
            if (guide == null) return result;

            var tours = _tourRepository.GetByUser(guide) ?? Enumerable.Empty<Tour>();

            foreach (var tour in tours.Where(t => t != null))
            {
                var src = tour.TourStartTimes ?? Enumerable.Empty<TourStartTime>();

                var finishedStartTimes = src
                    .Where(st => st != null && st.Finished)
                    .OrderBy(st => st.DateStart)
                    .ToList();

                if (finishedStartTimes.Count == 0) continue;

                tour.TourStartTimes = finishedStartTimes;
                result.Add(tour);
            }

            return result;
        }
        public ObservableCollection<Tour> GetUpcomingTours(User guide)
        {
            var result = new ObservableCollection<Tour>();
            var today = DateTime.Today;

            var tours = _tourRepository.GetByUser(guide) ?? Enumerable.Empty<Tour>();

            foreach (var tour in tours)
            {
                var src = tour?.TourStartTimes ?? Enumerable.Empty<TourStartTime>();

                var upcoming = src
                    .Where(st => st != null
                                 && st.DateStart.Date > today)
                    .OrderBy(st => st.DateStart)
                    .ToList();

                if (upcoming.Count == 0) continue;

                tour.TourStartTimes = upcoming;

                result.Add(tour);
            }

            return result;
        }

        public bool CanStartTour(User guide, Tour selectedTour, out string message)
            => _tourLifecycleService.CanStartTour(guide, selectedTour, out message);

        public TourStartTime? StartTour(Tour selectedTour)
            => _tourLifecycleService.StartTour(selectedTour);

        public bool CanEndTour(ICollection<KeyPoint> keypoints)
            => _tourLifecycleService.CanEndTour(keypoints);

        public void EndTour(TourStartTime tourStartTime)
            => _tourLifecycleService.EndTour(tourStartTime);

        public bool CancelUpcomingTour(Tour tour, TourStartTime? selectedStart = null)
            => _tourLifecycleService.CancelUpcomingTour(tour, selectedStart);

    }
}

