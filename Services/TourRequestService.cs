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
        private readonly TourRequestRules _rules;
        private const double DEFAULT_PART_DURATION_HOURS = 2.0;

        public TourRequestService(ITourRequestRepository repo)
        {
            _repo = repo;
            _rules = new TourRequestRules(repo, DEFAULT_PART_DURATION_HOURS);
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

            var gid = _rules.ResolveGuideId(req, guideId);
            if (gid <= 0) return (false, "Guide is not specified.");

            var dur = _rules.NormalizeDuration(durationHours);

            if (_rules.HasComplexOverlap(req.Id, chosenDateTime, dur)) return (false, "Overlapping with another accepted part of this complex tour.");
            if (!_rules.IsGuideFree(gid, chosenDateTime, dur)) return (false, "Guide is not available at the chosen time.");
            if (_rules.HasGuideOverlapWithOtherRequests(gid, req.Id, chosenDateTime, dur)) return (false, "Guide already has an accepted tour request at the chosen time.");

            req.Status = TourRequestStatus.Accepted;
            req.StartDate = chosenDateTime;
            req.EndDate = chosenDateTime.AddHours(dur);
            req.GuideId = gid;

            _repo.Update(req);
            new TourRequestNotificationService().CreateAcceptedRequestNotification(req);
            return (true, "Accepted");
        }
    }
}
