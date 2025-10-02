using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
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
            return all.Where(r =>
                    (!locationId.HasValue || (r.Location != null && r.Location.Id == locationId.Value)) &&
                    (string.IsNullOrWhiteSpace(language) || string.Equals(r.Language, language, StringComparison.OrdinalIgnoreCase)) &&
                    (!minPeople.HasValue || r.NumberOfPeople == minPeople.Value) &&
                    (!from.HasValue || r.EndDate.Date >= from.Value.Date) &&
                    (!to.HasValue || r.StartDate.Date <= to.Value.Date))
                .OrderBy(r => r.CreatedAt)
                .Select(r => new TourRequestDTO(r));
        }

        public void Accept(int requestId, DateTime chosenDateTime)
        {
            Accept(requestId, chosenDateTime, guideId: 0, durationHours: 0);
        }

        public void Accept(int requestId, DateTime chosenDateTime, int guideId)
        {
            Accept(requestId, chosenDateTime, guideId, durationHours: 0);
        }

        public void Accept(int requestId, DateTime chosenDateTime, int guideId, double durationHours)
        {
            var all = _repo.GetAll() ?? new List<TourRequest>();
            var req = all.FirstOrDefault(r => r.Id == requestId);
            if (req == null)
            {
                MessageBox.Show("Tour request not found.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            if (chosenDateTime.Date < req.StartDate.Date || chosenDateTime.Date > req.EndDate.Date)
            {
                MessageBox.Show("Chosen date is outside of request date range.", "Invalid date", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (guideId <= 0) guideId = ResolveGuideIdForRequest(req);

            var dur = durationHours > 0 ? durationHours : DEFAULT_PART_DURATION_HOURS;

            if (!EnsureNoComplexOverlap(requestId, chosenDateTime, dur))
                return;

            if (!_schedule.IsGuideFree(guideId, chosenDateTime, dur))
            {
                MessageBox.Show("Guide is not available at the chosen time.", "Not available", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            req.Status = TourRequestStatus.Accepted;
            req.StartDate = chosenDateTime;
            req.EndDate = dur > 0 ? chosenDateTime.AddHours(dur) : chosenDateTime;

            _repo.Update(req);
        }

        private int ResolveGuideIdForRequest(TourRequest req)
        {
            return 0;
        }

        private bool EnsureNoComplexOverlap(int requestId, DateTime proposedStart, double durationHours)
        {
            var complexService = new ComplexTourService();
            var allComplex = complexService.GetAll() ?? new List<ComplexTourRequestDTO>();

            var complex = allComplex.FirstOrDefault(c => c?.TourRequests?.Any(p => p.Id == requestId) == true);
            if (complex == null) return true;

            var proposedEnd = proposedStart.AddHours(Math.Max(0, durationHours));

            foreach (var p in complex.TourRequests.Where(p => p != null && p.Id != requestId && p.Status == TourRequestStatus.Accepted))
            {
                var existingStart = p.StartDate;
                var hasEnd = p.EndDate > p.StartDate;
                var existingEnd = hasEnd ? p.EndDate : p.StartDate.AddHours(durationHours);

                if (Overlaps(existingStart, existingEnd, proposedStart, proposedEnd))
                {
                    MessageBox.Show(
                        "Chosen time overlaps with another accepted part of this complex tour.",
                        "Overlapping",
                        MessageBoxButton.OK,
                        MessageBoxImage.Warning
                    );
                    return false;
                }
            }

            return true;
        }

        private static bool Overlaps(DateTime aStart, DateTime aEnd, DateTime bStart, DateTime bEnd)
        {
            return aStart < bEnd && bStart < aEnd;
        }
    }
}
