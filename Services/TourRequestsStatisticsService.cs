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
            var requests = GetAll().AsEnumerable();

            if (locationId.HasValue)
                requests = requests.Where(r => r.Location?.Id == locationId.Value);

            if (!string.IsNullOrWhiteSpace(language))
            {
                var lang = language.Trim();
                requests = requests.Where(r => !string.IsNullOrWhiteSpace(r.Language) &&
                                               r.Language.Trim().Equals(lang, StringComparison.OrdinalIgnoreCase));
            }

            return requests;
        }

        public IEnumerable<int> GetYears() =>
            GetAll().Select(r => r.CreatedAt.Year).Distinct().OrderByDescending(y => y);

        public IEnumerable<LocationDTO> GetAllLocations() =>
            GetAll()
                .Select(r => r.Location)
                .Where(l => l != null)
                .GroupBy(l => l!.Id)
                .Select(g => new LocationDTO(g.First()!))
                .OrderBy(l => l.Country)
                .ThenBy(l => l.City);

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

            return Enumerable.Range(1, 12)
                .Select(m => perMonth.TryGetValue(m, out var c) ? c : 0)
                .ToArray();
        }

        public List<(int year, int count)> CountByYears(int? locationId, string language) =>
            Query(locationId, language)
                .GroupBy(r => r.CreatedAt.Year)
                .Select(g => (g.Key, g.Count()))
                .OrderBy(t => t.Key)
                .ToList();

        public (LocationDTO location, int count)? GetMostDemandedLocationLastYear() =>
            GetMostDemanded(
                GetAll().Where(r => r.Location != null && r.CreatedAt >= DateTime.Now.AddYears(-1)),
                r => new LocationDTO(r.Location!)
            );

        public (string language, int count)? GetMostDemandedLanguageLastYear() =>
            GetMostDemanded(
                GetAll().Where(r => !string.IsNullOrWhiteSpace(r.Language) && r.CreatedAt >= DateTime.Now.AddYears(-1)),
                r => r.Language!.Trim(),
                StringComparer.OrdinalIgnoreCase
            );

        private (T item, int count)? GetMostDemanded<T>(
            IEnumerable<TourRequest> requests,
            Func<TourRequest, T> selector,
            IEqualityComparer<T>? comparer = null)
        {
            var topGroup = requests
                .GroupBy(selector, comparer)
                .OrderByDescending(g => g.Count())
                .FirstOrDefault();

            if (topGroup == null || !topGroup.Any())
                return null;

            return (topGroup.Key, topGroup.Count());
        }
    }
}
