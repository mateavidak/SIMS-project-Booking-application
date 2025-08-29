using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BookingApp.Domain.IRepositories;
using BookingApp.Domain.Models;

namespace BookingApp.Services
{
    public class TourLifecycleService
    {
        private readonly TourStartTimeService _tourStartTimeService;
        private readonly ITourRepository _tourRepository;

        public TourLifecycleService(
            TourStartTimeService tourStartTimeService,
            ITourRepository tourRepository)
        {
            _tourStartTimeService = tourStartTimeService;
            _tourRepository = tourRepository;
        }

        public bool CanStartTour(User guide, Tour selectedTour, out string message)
        {
            message = string.Empty;

            if (selectedTour == null) { message = "Please select tour."; return false; }

            var todayStartTime = _tourStartTimeService.GetTodayStartTime(selectedTour, DateTime.Today);
            if (todayStartTime == null) { message = "No start time available for today."; return false; }

            var statusError = _tourStartTimeService.ValidateStartTimeStatus(todayStartTime, selectedTour);
            if (!string.IsNullOrWhiteSpace(statusError)) { message = statusError; return false; }

            if (_tourStartTimeService.IsGuideActiveElsewhere(guide, todayStartTime.TourId))
            { message = "You can't start two tours at the same time."; return false; }

            return true;
        }

        public TourStartTime? StartTour(Tour selectedTour)
        {
            var todayStartTime = selectedTour?.TourStartTimes?
                .FirstOrDefault(t => t.DateStart.Date == DateTime.Today);
            if (todayStartTime == null) return null;

            if (!todayStartTime.Started)
            {
                todayStartTime.Started = true;
                _tourStartTimeService.Update(todayStartTime);
            }
            return todayStartTime;
        }

        public bool CanEndTour(ICollection<KeyPoint> keypoints)
            => keypoints != null && keypoints.Count > 0 && keypoints.All(kp => kp.IsVisited);

        public void EndTour(TourStartTime tourStartTime)
        {
            if (tourStartTime == null) return;
            tourStartTime.Finished = true;
            tourStartTime.Started = false;
            _tourStartTimeService.Update(tourStartTime);
        }
        public bool CancelUpcomingTour(Tour tour, TourStartTime? selectedStart = null)
        {
            if (tour == null) throw new ArgumentNullException(nameof(tour));

            var now = DateTime.Now;
            var upcoming = GetUpcomingStartTimes(tour, now);

            var startToCancel = PickStartToCancel(upcoming, selectedStart);
            if ((startToCancel.DateStart - now).TotalHours < 48)
                throw new InvalidOperationException(
                    $"You can only cancel a tour at least 48 hours before it starts (Start: {startToCancel.DateStart:dd.MM.yyyy HH:mm}).");

            return ApplyCancellation(tour, startToCancel);
        }

        private static List<TourStartTime> GetUpcomingStartTimes(Tour tour, DateTime now)
        {
            var upcoming = tour.TourStartTimes
                .Where(st => st.DateStart > now && !st.Started && !st.Finished)
                .OrderBy(st => st.DateStart)
                .ToList();

            if (!upcoming.Any())
                throw new InvalidOperationException("This tour has no upcoming start times.");

            return upcoming;
        }

        private static TourStartTime PickStartToCancel(List<TourStartTime> upcoming, TourStartTime? selectedStart)
        {
            var chosen = selectedStart ?? upcoming.First();

            if (!upcoming.Any(st => st.Id == chosen.Id))
                throw new InvalidOperationException("Selected start time does not belong to this tour or is not upcoming.");

            return chosen;
        }

        private bool ApplyCancellation(Tour tour, TourStartTime startToCancel)
        {
            _tourStartTimeService.Delete(startToCancel);

            var toRemove = tour.TourStartTimes.FirstOrDefault(st => st.Id == startToCancel.Id);
            if (toRemove != null) tour.TourStartTimes.Remove(toRemove);

            if (!tour.TourStartTimes.Any())
            {
                _tourRepository.Delete(tour);
                return true; 
            }
            return false;
        }
    }
}
