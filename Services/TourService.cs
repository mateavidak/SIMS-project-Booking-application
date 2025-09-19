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

        public ObservableCollection<TourDTO> GetToursByGuideDTO(User guide)
        {
            return new ObservableCollection<TourDTO>(
                (_tourRepository.GetByUser(guide) ?? Enumerable.Empty<Tour>())
                .Select(t => new TourDTO(t))
            );
        }

        public ObservableCollection<TourDTO> GetTodayToursDTO(User guide)
        {
            var result = new ObservableCollection<TourDTO>();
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
                result.Add(new TourDTO(tour));
            }

            return result;
        }

        public ObservableCollection<TourDTO> GetFinishedToursDTO(User guide)
        {
            var result = new ObservableCollection<TourDTO>();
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
                result.Add(new TourDTO(tour));
            }

            return result;
        }

        public ObservableCollection<TourDTO> GetUpcomingToursDTO(User guide)
        {
            var result = new ObservableCollection<TourDTO>();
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
                result.Add(new TourDTO(tour));
            }

            return result;
        }

        public bool CanStartTourDTO(User guide, TourDTO selectedTour, out string message)
            => _tourLifecycleService.CanStartTourDTO(guide, selectedTour, out message);

        public TourStartTimeDTO? StartTourDTO(TourDTO selectedTour)
            => _tourLifecycleService.StartTourDTO(selectedTour);

        public bool CanEndTourDTO(ICollection<KeyPointDTO> keypoints)
            => _tourLifecycleService.CanEndTourDTO(keypoints);

        public void EndTourDTO(TourStartTimeDTO tourStartTime)
            => _tourLifecycleService.EndTourDTO(tourStartTime);

        public bool CancelUpcomingTourDTO(TourDTO tour, TourStartTimeDTO? selectedStart = null)
            => _tourLifecycleService.CancelUpcomingTourDTO(tour, selectedStart);

    }
}

