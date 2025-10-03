using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using BookingApp.Domain.IRepositories;
using BookingApp.Domain.Models;
using BookingApp.Services.DTO;

namespace BookingApp.Services
{
    public class TourRequestService
    {
        private readonly ITourRequestRepository _repo;
        private readonly GuideScheduleService _schedule;

        private const double DEFAULT_PART_DURATION_HOURS = 2.0;

        public TourRequestService(ITourRequestRepository repo)
        {
            _repo = repo;
            _schedule = new GuideScheduleService();
        }

        public ObservableCollection<TourRequestDTO> GetAll()
        {
            var items = _repo.GetAll() ?? new List<TourRequest>();
            return new ObservableCollection<TourRequestDTO>(items.Select(r => new TourRequestDTO(r)));
        }

        public IEnumerable<TourRequestDTO> Filter(int? locationId, string language, int? minPeople, DateTime? from, DateTime? to)
        {
            var all = _repo.GetAll() ?? new List<TourRequest>();
            return all
                .Where(r =>
                    (!locationId.HasValue || (r.Location != null && r.Location.Id == locationId.Value)) &&
                    (string.IsNullOrWhiteSpace(language) || string.Equals(r.Language, language, StringComparison.OrdinalIgnoreCase)) &&
                    (!minPeople.HasValue || r.NumberOfPeople >= minPeople.Value) &&
                    (!from.HasValue || r.EndDate.Date >= from.Value.Date) &&
                    (!to.HasValue || r.StartDate.Date <= to.Value.Date))
                .OrderBy(r => r.CreatedAt)
                .Select(r => new TourRequestDTO(r));
        }

        public void Accept(int requestId, DateTime chosenDateTime)
        {
            var result = AcceptCore(requestId, chosenDateTime, 0, 0);
            if (!result.success)
            {
                System.Windows.MessageBox.Show(result.message, "Accept failed", System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Warning);
            }
        }

        public void Accept(int requestId, DateTime chosenDateTime, int guideId)
        {
            var result = AcceptCore(requestId, chosenDateTime, guideId, 0);
            if (!result.success)
            {
                System.Windows.MessageBox.Show(result.message, "Accept failed", System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Warning);
            }
        }

        public void Accept(int requestId, DateTime chosenDateTime, int guideId, double durationHours)
        {
            var result = AcceptCore(requestId, chosenDateTime, guideId, durationHours);
            if (!result.success)
            {
                System.Windows.MessageBox.Show(result.message, "Accept failed", System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Warning);
            }
        }

        private (bool success, string message) AcceptCore(int requestId, DateTime chosenDateTime, int guideId, double durationHours)
        {
            var all = _repo.GetAll() ?? new List<TourRequest>();
            var req = all.FirstOrDefault(r => r.Id == requestId);
            if (req == null) return (false, "Tour request not found.");

            if (req.Status != TourRequestStatus.Pending) return (false, "Only pending requests can be accepted.");

            if (chosenDateTime.Date < req.StartDate.Date || chosenDateTime.Date > req.EndDate.Date)
                return (false, "Chosen date is outside of request date range.");

            if (guideId <= 0) guideId = ResolveGuideIdForRequest(req);
            if (guideId <= 0) return (false, "Guide is not specified.");

            var dur = durationHours > 0 ? durationHours : DEFAULT_PART_DURATION_HOURS;

            if (HasComplexOverlap(requestId, chosenDateTime, dur))
                return (false, "Overlapping with another accepted part of this complex tour.");

            if (!_schedule.IsGuideFree(guideId, chosenDateTime, dur))
                return (false, "Guide is not available at the chosen time.");

            if (HasGuideOverlapWithOtherRequests(guideId, requestId, chosenDateTime, dur))
                return (false, "Guide already has an accepted tour request at the chosen time.");

            req.Status = TourRequestStatus.Accepted;
            req.StartDate = chosenDateTime;
            req.EndDate = chosenDateTime.AddHours(dur);
            req.GuideId = guideId;

            _repo.Update(req);
            return (true, "Accepted");
        }

        private int ResolveGuideIdForRequest(TourRequest req)
        {
            return req != null && req.GuideId > 0 ? req.GuideId : -1;
        }

        private void EnsureNoComplexOverlapOrThrow(int requestId, DateTime proposedStart, double durationHours)
        {
            HasComplexOverlap(requestId, proposedStart, durationHours);
        }

        private void EnsureNoGuideOverlapWithOtherRequestsOrThrow(int guideId, int requestId, DateTime proposedStart, double durationHours)
        {
            HasGuideOverlapWithOtherRequests(guideId, requestId, proposedStart, durationHours);
        }

        private bool HasComplexOverlap(int requestId, DateTime proposedStart, double durationHours)
        {
            var complexService = new ComplexTourService();
            var allComplex = complexService.GetAll() ?? new List<ComplexTourRequestDTO>();
            var complex = allComplex.FirstOrDefault(c => c?.TourRequests?.Any(p => p.Id == requestId) == true);
            if (complex == null) return false;

            var proposedEnd = proposedStart.AddHours(Math.Max(0, durationHours));

            foreach (var p in complex.TourRequests.Where(p => p != null && p.Id != requestId && p.Status == TourRequestStatus.Accepted))
            {
                var existingStart = p.StartDate;
                var existingEnd = p.EndDate > p.StartDate ? p.EndDate : p.StartDate.AddHours(durationHours);
                if (Overlaps(existingStart, existingEnd, proposedStart, proposedEnd)) return true;
            }

            return false;
        }

        private bool HasGuideOverlapWithOtherRequests(int guideId, int requestId, DateTime proposedStart, double durationHours)
        {
            var all = _repo.GetAll() ?? new List<TourRequest>();
            var proposedEnd = proposedStart.AddHours(Math.Max(0, durationHours));

            foreach (var r in all.Where(r => r.Id != requestId && r.Status == TourRequestStatus.Accepted && r.GuideId == guideId))
            {
                var existingStart = r.StartDate;
                var existingEnd = r.EndDate > r.StartDate ? r.EndDate : r.StartDate.AddHours(durationHours);
                if (Overlaps(existingStart, existingEnd, proposedStart, proposedEnd)) return true;
            }

            return false;
        }

        private static bool Overlaps(DateTime aStart, DateTime aEnd, DateTime bStart, DateTime bEnd)
        {
            return aStart < bEnd && bStart < aEnd;
        }
    }
}
