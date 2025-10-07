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
                .Where(r => !locationId.HasValue || (r.Location != null && r.Location.Id == locationId.Value))
                .Where(r => string.IsNullOrWhiteSpace(language) || string.Equals(r.Language, language, StringComparison.OrdinalIgnoreCase))
                .Where(r => !minPeople.HasValue || r.NumberOfPeople >= minPeople.Value)
                .Where(r => !from.HasValue || r.EndDate.Date >= from.Value.Date)
                .Where(r => !to.HasValue || r.StartDate.Date <= to.Value.Date)
                .OrderBy(r => r.CreatedAt)
                .Select(r => new TourRequestDTO(r));
        }

        public (bool success, string message) Accept(int requestId, DateTime chosenDateTime, int? guideId = null, double? durationHours = null)
        {
            var all = _repo.GetAll() ?? new List<TourRequest>();
            var req = all.FirstOrDefault(r => r.Id == requestId);
            if (req == null) return (false, "Tour request not found.");
            if (req.Status != TourRequestStatus.Pending) return (false, "Only pending requests can be accepted.");
            if (chosenDateTime.Date < req.StartDate.Date || chosenDateTime.Date > req.EndDate.Date) return (false, "Chosen date is outside of request date range.");

            var gid = guideId.HasValue && guideId.Value > 0 ? guideId.Value : (req.GuideId > 0 ? req.GuideId : -1);
            if (gid <= 0) return (false, "Guide is not specified.");

            var dur = (durationHours.GetValueOrDefault() > 0 ? durationHours.Value : DEFAULT_PART_DURATION_HOURS);

            if (HasComplexOverlap(req.Id, chosenDateTime, dur)) return (false, "Overlapping with another accepted part of this complex tour.");
            if (!_schedule.IsGuideFree(gid, chosenDateTime, dur)) return (false, "Guide is not available at the chosen time.");
            if (HasGuideOverlapWithOtherRequests(gid, req.Id, chosenDateTime, dur)) return (false, "Guide already has an accepted tour request at the chosen time.");

            req.Status = TourRequestStatus.Accepted;
            req.StartDate = chosenDateTime;
            req.EndDate = chosenDateTime.AddHours(dur);
            req.GuideId = gid;

            _repo.Update(req);
            return (true, "Accepted");
        }

        private bool HasComplexOverlap(int requestId, DateTime proposedStart, double durationHours)
        {
            var complexService = new ComplexTourService();
            var complex = (complexService.GetAll() ?? new List<ComplexTourRequestDTO>())
                .FirstOrDefault(c => c?.TourRequests?.Any(p => p.Id == requestId) == true);

            if (complex == null) return false;

            var proposedEnd = proposedStart.AddHours(Math.Max(0, durationHours));

            return complex.TourRequests
                .Where(p => p != null && p.Id != requestId && p.Status == TourRequestStatus.Accepted)
                .Select(p =>
                {
                    var start = p.StartDate;
                    var end = p.EndDate > p.StartDate ? p.EndDate : p.StartDate.AddHours(durationHours);
                    return (start, end);
                })
                .Any(t => Overlaps(t.start, t.end, proposedStart, proposedEnd));
        }

        private bool HasGuideOverlapWithOtherRequests(int guideId, int requestId, DateTime proposedStart, double durationHours)
        {
            var all = _repo.GetAll() ?? new List<TourRequest>();
            var proposedEnd = proposedStart.AddHours(Math.Max(0, durationHours));

            return all
                .Where(r => r.Id != requestId && r.Status == TourRequestStatus.Accepted && r.GuideId == guideId)
                .Select(r =>
                {
                    var start = r.StartDate;
                    var end = r.EndDate > r.StartDate ? r.EndDate : r.StartDate.AddHours(durationHours);
                    return (start, end);
                })
                .Any(t => Overlaps(t.start, t.end, proposedStart, proposedEnd));
        }

        private static bool Overlaps(DateTime aStart, DateTime aEnd, DateTime bStart, DateTime bEnd)
        {
            return aStart < bEnd && bStart < aEnd;
        }
    }
}
