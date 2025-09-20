using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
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

        private static bool MatchLocation(TourRequest r, int? locationId)
            => !locationId.HasValue || (r.Location != null && r.Location.Id == locationId.Value);

        private static bool MatchLanguage(TourRequest r, string language)
            => string.IsNullOrWhiteSpace(language) || (!string.IsNullOrWhiteSpace(r.Language) && r.Language.Equals(language, StringComparison.OrdinalIgnoreCase));

        public List<TourRequest> GetAll() => _repo.GetAll() ?? new List<TourRequest>();

        public IEnumerable<int> GetYears()
        {
            return GetAll()
                .Select(r => r.CreatedAt.Year)
                .Distinct()
                .OrderByDescending(y => y);
        }

        public IEnumerable<LocationDTO> GetAllLocations()
        {
            return GetAll()
                .Where(r => r.Location != null)
                .Select(r => r.Location)
                .GroupBy(l => l.Id)
                .Select(g => g.First())
                .Select(l => new LocationDTO(l))
                .OrderBy(l => l.Country).ThenBy(l => l.City);
        }

        public IEnumerable<string> GetAllLanguages()
        {
            return GetAll()
                .Where(r => !string.IsNullOrWhiteSpace(r.Language))
                .Select(r => r.Language.Trim())
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .OrderBy(s => s);
        }

        public int CountAll(int? locationId, string language)
        {
            return GetAll()
                .Where(r => MatchLocation(r, locationId) && MatchLanguage(r, language))
                .Count();
        }

        public int[] CountByMonths(int year, int? locationId, string language)
        {
            var arr = new int[12];
            foreach (var r in GetAll().Where(r => r.CreatedAt.Year == year && MatchLocation(r, locationId) && MatchLanguage(r, language)))
                arr[r.CreatedAt.Month - 1]++;
            return arr;
        }

        public List<(int year, int count)> CountByYears(int? locationId, string language)
        {
            return GetAll()
                .Where(r => MatchLocation(r, locationId) && MatchLanguage(r, language))
                .GroupBy(r => r.CreatedAt.Year)
                .Select(g => (g.Key, g.Count()))
                .OrderBy(t => t.Key)
                .ToList();
        }

        public (LocationDTO location, int count)? GetMostDemandedLocationLastYear()
        {
            var since = DateTime.Now.AddYears(-1);
            var g = GetAll()
                .Where(r => r.Location != null && r.CreatedAt >= since)
                .GroupBy(r => r.Location.Id)
                .Select(grp => new
                {
                    Id = grp.Key,
                    Sample = grp.First().Location,
                    Count = grp.Count()
                })
                .OrderByDescending(x => x.Count)
                .FirstOrDefault();
            if (g == null) return null;
            return (new LocationDTO(g.Sample), g.Count);
        }

        public (string language, int count)? GetMostDemandedLanguageLastYear()
        {
            var since = DateTime.Now.AddYears(-1);
            var g = GetAll()
                .Where(r => !string.IsNullOrWhiteSpace(r.Language) && r.CreatedAt >= since)
                .GroupBy(r => r.Language.Trim(), StringComparer.OrdinalIgnoreCase)
                .Select(grp => new { Lang = grp.Key, Count = grp.Count() })
                .OrderByDescending(x => x.Count)
                .FirstOrDefault();
            if (g == null) return null;
            return (g.Lang, g.Count);
        }
    }
}
