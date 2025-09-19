using System;
using System.Collections.Generic;
using System.Linq;
using BookingApp.Domain.IRepositories;
using BookingApp.Domain.Models;
using BookingApp.Services.DTO;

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

        public bool CanStartTourDTO(User guide, TourDTO selectedTour, out string message)
        {
            message = string.Empty;
            if (selectedTour == null) { message = "Please select tour."; return false; }

            var todayStartTime = _tourStartTimeService.GetTodayStartTimeDTO(selectedTour, DateTime.Today);
            if (todayStartTime == null) { message = "No start time available for today."; return false; }

            var statusError = _tourStartTimeService.ValidateStartTimeStatusDTO(todayStartTime, selectedTour);
            if (!string.IsNullOrWhiteSpace(statusError)) { message = statusError; return false; }

            if (_tourStartTimeService.IsGuideActiveElsewhereDTO(guide, todayStartTime.TourId))
            { message = "You can't start two tours at the same time."; return false; }

            return true;
        }

        public TourStartTimeDTO? StartTourDTO(TourDTO selectedTour)
        {
            var todayStartTime = selectedTour?.TourStartTimes?
                .FirstOrDefault(t => t != null && t.DateStart.Date == DateTime.Today);
            if (todayStartTime == null) return null;

            if (!todayStartTime.Started)
            {
                todayStartTime.Started = true;
                _tourStartTimeService.UpdateDTO(todayStartTime);
            }
            return todayStartTime;
        }

        public bool CanEndTourDTO(ICollection<KeyPointDTO> keypoints)
            => keypoints != null && keypoints.Count > 0 && keypoints.All(kp => kp != null && kp.IsVisited);

        public void EndTourDTO(TourStartTimeDTO tourStartTime)
        {
            if (tourStartTime == null) return;
            tourStartTime.Finished = true;
            tourStartTime.Started = false;
            _tourStartTimeService.UpdateDTO(tourStartTime);
        }

        public bool CancelUpcomingTourDTO(TourDTO tour, TourStartTimeDTO? selectedStart = null)
        {
            if (tour == null) throw new ArgumentNullException(nameof(tour));

            var now = DateTime.Now;
            var upcoming = GetUpcomingStartTimesDTO(tour, now);
            var startToCancel = PickStartToCancelDTO(upcoming, selectedStart);
            if ((startToCancel.DateStart - now).TotalHours < 48)
                throw new InvalidOperationException(
                    $"You can only cancel a tour at least 48 hours before it starts (Start: {startToCancel.DateStart:dd.MM.yyyy HH:mm}).");

            return ApplyCancellationDTO(tour, startToCancel);
        }

        private static List<TourStartTimeDTO> GetUpcomingStartTimesDTO(TourDTO tour, DateTime now)
        {
            var upcoming = (tour?.TourStartTimes ?? Enumerable.Empty<TourStartTimeDTO>())
                .Where(st => st != null && st.DateStart > now && !st.Started && !st.Finished)
                .OrderBy(st => st.DateStart)
                .ToList();

            if (upcoming.Count == 0)
                throw new InvalidOperationException("This tour has no upcoming start times.");

            return upcoming;
        }

        private static TourStartTimeDTO PickStartToCancelDTO(List<TourStartTimeDTO> upcoming, TourStartTimeDTO? selectedStart)
        {
            var chosen = selectedStart ?? upcoming[0];
            if (chosen == null) return upcoming[0];
            if (!upcoming.Any(st => st != null && st.Id == chosen.Id))
                throw new InvalidOperationException("Selected start time does not belong to this tour or is not upcoming.");
            return chosen;
        }

        private bool ApplyCancellationDTO(TourDTO tour, TourStartTimeDTO startToCancel)
        {
            _tourStartTimeService.DeleteDTO(startToCancel);

            var list = tour?.TourStartTimes;
            if (list == null) return true;

            var local = list.FirstOrDefault(st => st != null && st.Id == startToCancel.Id);
            if (local != null) list.Remove(local);

            for (int i = list.Count - 1; i >= 0; i--)
                if (list[i] == null) list.RemoveAt(i);

            return true;
        }


    }
}
