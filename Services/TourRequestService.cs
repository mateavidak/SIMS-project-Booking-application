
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

        public TourRequestService(ITourRequestRepository repo)
        {
            _repo = repo;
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
            var all = _repo.GetAll() ?? new List<TourRequest>();
            var req = all.FirstOrDefault(r => r.Id == requestId);
            if (req == null) throw new InvalidOperationException("Tour request not found.");

            req.Status = TourRequestStatus.Accepted;
            req.StartDate = chosenDateTime;
            req.EndDate = chosenDateTime;

            _repo.Update(req);
        }


        public void Decline(int requestId) => _repo.MarkDeclined(requestId);
    }
}
