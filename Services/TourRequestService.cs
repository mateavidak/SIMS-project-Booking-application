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
            var query = all.AsEnumerable();

            query = ApplyFilters(query, locationId, language, minPeople, from, to);

            return query
                .OrderBy(r => r.CreatedAt)
                .Select(r => new TourRequestDTO(r));
        }

        private IEnumerable<TourRequest> ApplyFilters(IEnumerable<TourRequest> query,
            int? locationId, string language, int? minPeople, DateTime? from, DateTime? to)
        {
            if (locationId.HasValue)
                query = query.Where(r => r.Location != null && r.Location.Id == locationId.Value);

            if (!string.IsNullOrWhiteSpace(language))
                query = query.Where(r => string.Equals(r.Language, language, StringComparison.OrdinalIgnoreCase));

            if (minPeople.HasValue)
                query = query.Where(r => r.NumberOfPeople >= minPeople.Value);

            if (from.HasValue)
                query = query.Where(r => r.EndDate.Date >= from.Value.Date);

            if (to.HasValue)
                query = query.Where(r => r.StartDate.Date <= to.Value.Date);

            return query;
        }

        public (bool success, string message) Accept(int requestId, DateTime chosenDateTime, int? guideId = null, double? durationHours = null)
        {
            var req = GetRequestById(requestId);
            if (req == null) return (false, "Tour request not found.");

            var validation = ValidateRequest(req, chosenDateTime);
            if (!validation.success) return validation;

            var gid = _rules.ResolveGuideId(req, guideId);
            if (gid <= 0) return (false, "Guide is not specified.");

            var dur = _rules.NormalizeDuration(durationHours);

            if (!CheckAvailability(req.Id, gid, chosenDateTime, dur))
                return (false, "Guide is not available at the chosen time or overlapping detected.");

            ApplyAcceptance(req, chosenDateTime, gid, dur);

            return (true, "Accepted");
        }

        private TourRequest GetRequestById(int requestId)
        {
            var all = _repo.GetAll() ?? new List<TourRequest>();
            return all.FirstOrDefault(r => r.Id == requestId);
        }

        private (bool success, string message) ValidateRequest(TourRequest req, DateTime chosenDateTime)
        {
            if (req.Status != TourRequestStatus.Pending)
                return (false, "Only pending requests can be accepted.");

            if (chosenDateTime.Date < req.StartDate.Date || chosenDateTime.Date > req.EndDate.Date)
                return (false, "Chosen date is outside of request date range.");

            return (true, string.Empty);
        }

        private bool CheckAvailability(int requestId, int guideId, DateTime chosenDateTime, double duration)
        {
            return !_rules.HasComplexOverlap(requestId, chosenDateTime, duration)
                   && _rules.IsGuideFree(guideId, chosenDateTime, duration)
                   && !_rules.HasGuideOverlapWithOtherRequests(guideId, requestId, chosenDateTime, duration);
        }

        private void ApplyAcceptance(TourRequest req, DateTime chosenDateTime, int guideId, double duration)
        {
            req.Status = TourRequestStatus.Accepted;
            req.StartDate = chosenDateTime;
            req.EndDate = chosenDateTime.AddHours(duration);
            req.GuideId = guideId;

            _repo.Update(req);
            new TourNotificationService().CreateAcceptedRequestNotification(req);
        }
    }
}