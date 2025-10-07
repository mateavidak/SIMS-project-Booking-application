using System;
using System.Collections.Generic;
using System.Linq;
using BookingApp.Domain.IRepositories;
using BookingApp.Domain.Models;
using BookingApp.Services.DTO;

namespace BookingApp.Services
{
    public class TourRequestsStatisticsService
    {
        private readonly ITourRequestRepository _repo;

        public TourRequestsStatisticsService(ITourRequestRepository repo)
        {
            _repo = repo;
        }

        public List<TourRequest> GetAll() => _repo.GetAll() ?? new List<TourRequest>();

        private IEnumerable<TourRequest> Query(int? locationId, string language)
        {
            var q = GetAll().AsEnumerable();

            if (locationId.HasValue)
                q = q.Where(r => r.Location?.Id == locationId.Value);

            if (!string.IsNullOrWhiteSpace(language))
            {
                var lang = language.Trim();
                q = q.Where(r => !string.IsNullOrWhiteSpace(r.Language) &&
                                 r.Language.Trim().Equals(lang, StringComparison.OrdinalIgnoreCase));
            }

            return q;
        }

        public IEnumerable<int> GetYears() =>
            GetAll().Select(r => r.CreatedAt.Year).Distinct().OrderByDescending(y => y);

        public IEnumerable<LocationDTO> GetAllLocations() =>
            GetAll()
                .Where(r => r.Location != null)
                .Select(r => r.Location!)
                .GroupBy(l => l.Id)
                .Select(g => g.First())
                .Select(l => new LocationDTO(l))
                .OrderBy(l => l.Country).ThenBy(l => l.City);

        public IEnumerable<string> GetAllLanguages() =>
            GetAll()
                .Select(r => r.Language)
                .Where(s => !string.IsNullOrWhiteSpace(s))
                .Select(s => s!.Trim())
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .OrderBy(s => s);

        public int CountAll(int? locationId, string language) =>
            Query(locationId, language).Count();

        public int[] CountByMonths(int year, int? locationId, string language)
        {
            var perMonth = Query(locationId, language)
                .Where(r => r.CreatedAt.Year == year)
                .GroupBy(r => r.CreatedAt.Month)
                .ToDictionary(g => g.Key, g => g.Count());

            var arr = new int[12];
            for (var m = 1; m <= 12; m++)
                arr[m - 1] = perMonth.TryGetValue(m, out var c) ? c : 0;

            return arr;
        }

        public List<(int year, int count)> CountByYears(int? locationId, string language) =>
            Query(locationId, language)
                .GroupBy(r => r.CreatedAt.Year)
                .Select(g => (g.Key, g.Count()))
                .OrderBy(t => t.Key)
                .ToList();

        public (LocationDTO location, int count)? GetMostDemandedLocationLastYear()
        {
            var since = DateTime.Now.AddYears(-1);

            var top = GetAll()
                .Where(r => r.Location != null && r.CreatedAt >= since)
                .GroupBy(r => r.Location!.Id)
                .OrderByDescending(g => g.Count())
                .Select(g => (new LocationDTO(g.First().Location!), g.Count()))
                .FirstOrDefault();

            return top == default ? null : top;
        }

        public (string language, int count)? GetMostDemandedLanguageLastYear()
        {
            var since = DateTime.Now.AddYears(-1);

            var top = GetAll()
                .Where(r => !string.IsNullOrWhiteSpace(r.Language) && r.CreatedAt >= since)
                .Select(r => r.Language!.Trim())
                .GroupBy(l => l, StringComparer.OrdinalIgnoreCase)
                .OrderByDescending(g => g.Count())
                .Select(g => (g.Key, g.Count()))
                .FirstOrDefault();

            return top == default ? null : top;
        }
    }
}
