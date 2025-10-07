using System;
using System.Collections.Generic;
using System.Linq;
using BookingApp.Domain.IRepositories;
using BookingApp.Domain.Models;
using BookingApp.Services.DTO;

namespace BookingApp.Services
{
    public class TourRequestRules
    {
        private readonly ITourRequestRepository _repo;
        private readonly GuideScheduleService _schedule;
        private readonly double _defaultPartHours;

        public TourRequestRules(ITourRequestRepository repo, double defaultPartHours)
        {
            _repo = repo;
            _schedule = new GuideScheduleService();
            _defaultPartHours = defaultPartHours;
        }

        public double NormalizeDuration(double? hours)
            => (hours.GetValueOrDefault() > 0 ? hours!.Value : _defaultPartHours);

        public int ResolveGuideId(TourRequest req, int? guideId)
        {
            var gid = guideId.HasValue && guideId.Value > 0 ? guideId.Value : (req.GuideId > 0 ? req.GuideId : -1);
            return gid;
        }

        public bool IsGuideFree(int guideId, DateTime start, double durationHours)
            => _schedule.IsGuideFree(guideId, start, durationHours);

        public bool HasComplexOverlap(int requestId, DateTime proposedStart, double durationHours)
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

        public bool HasGuideOverlapWithOtherRequests(int guideId, int requestId, DateTime proposedStart, double durationHours)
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
            => aStart < bEnd && bStart < aEnd;
    }
}
