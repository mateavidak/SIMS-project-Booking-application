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
        private readonly TourCreationService _tourCreationService;  

        public TourService(ITourRepository tourRepository)
        {
            _tourRepository = tourRepository;
            _tourStartTimeService = new TourStartTimeService(Injector.Injector.CreateInstance<ITourStartTimeRepository>(),Injector.Injector.CreateInstance<ITourRepository>());
            _tourCreationService = new TourCreationService(Injector.Injector.CreateInstance<ITourRepository>());
            _tourLifecycleService = new TourLifecycleService(_tourStartTimeService,Injector.Injector.CreateInstance<ITourRepository>());


        }
        public Tour CreateTour(TourDTO dto) => _tourCreationService.Create(dto);

        public ObservableCollection<Tour> GetToursByGuide(User guide)
        {
            return new ObservableCollection<Tour>(_tourRepository.GetByUser(guide));
        }

        public ObservableCollection<Tour> GetTodayTours(User guide)
        {
            var todayTours = new ObservableCollection<Tour>();

            foreach (var tour in _tourRepository.GetByUser(guide))
            {
                var todayStartTime = tour.TourStartTimes
                    .FirstOrDefault(d => d.DateStart.Date == DateTime.Today);

                if (todayStartTime == null)
                    continue;

                tour.TourStartTimes = new List<TourStartTime> { todayStartTime };
                todayTours.Add(tour);
            }

            return todayTours;
        }

        public ObservableCollection<Tour> GetFinishedTours(User guide)
        {
            var finishedTours = new ObservableCollection<Tour>();

            foreach (var tour in _tourRepository.GetByUser(guide))
            {
                var finishedStartTimes = tour.TourStartTimes
                    .Where(st => st.Finished)
                    .ToList();

                if (finishedStartTimes.Count == 0)
                    continue;

                tour.TourStartTimes = finishedStartTimes;
                finishedTours.Add(tour);
            }

            return finishedTours;
        }
        public ObservableCollection<Tour> GetUpcomingTours(User guide)
        {
            var upcomingTours = new ObservableCollection<Tour>();
            var today = DateTime.Today;

            foreach (var tour in _tourRepository.GetByUser(guide))
            {
                var upcomingStartTimes = tour.TourStartTimes?
                    .Where(st => st.DateStart.Date > today && !st.Started && !st.Finished)
                    .ToList();

                if (upcomingStartTimes == null || upcomingStartTimes.Count == 0)
                    continue;

                tour.TourStartTimes = upcomingStartTimes;
                upcomingTours.Add(tour);
            }

            return upcomingTours;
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

