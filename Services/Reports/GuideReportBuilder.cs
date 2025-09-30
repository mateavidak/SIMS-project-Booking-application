using System;
using System.Collections.Generic;
using System.Linq;
using BookingApp.Domain.Models;

namespace BookingApp.Services.Reports
{
    public sealed class GuideReportBuilder
    {
        public TopVisitedData BuildTopVisited(User guide, IEnumerable<Tour> finishedTours, int? year)
        {
            var guideName = guide.Username;

            var source = finishedTours
                .Where(t => t != null && t.GuideId == guide.Id)
                .Where(t => !year.HasValue || t.TourStartTimes.Any(st => st.DateStart.Year == year.Value))
                .Select(t => new { t, Visitors = CountTouristsForTour(t, year) })
                .OrderByDescending(x => x.Visitors)
                .ToList();

            var best = source.FirstOrDefault();
            if (best == null)
                return new TopVisitedData(guideName, year, "—", 0, null, null, null);

            var firstImagePath = best.t.Images?.FirstOrDefault()?.Path;
            var details = BuildTourDetails(best.t);

            return new TopVisitedData(
                guideName,
                year,
                best.t.Name ?? "—",
                best.Visitors,
                firstImagePath,
                details,
                null
            );

        }

        public AgeBreakdownData BuildAgeBreakdown(User guide, Tour tour)
        {
            var guideName = guide.Username;

            var tourists = Tourists.GetAll()
                .Where(tr => tour.TourStartTimes.Any(st => st.Id == tr.TourStartTimeId))
                .ToList();

            int under18 = tourists.Count(t => t.Age < 18);
            int between18And50 = tourists.Count(t => t.Age >= 18 && t.Age <= 50);
            int over50 = tourists.Count(t => t.Age > 50);

            var firstImagePath = tour.Images?.FirstOrDefault()?.Path;
            var details = BuildTourDetails(tour);

            return new AgeBreakdownData(
                guideName,
                tour.Name ?? "—",
                under18,
                between18And50,
                over50,
                firstImagePath,
                details
            );
        }

        private static string BuildTourDetails(Tour t)
        {
            var city = t.Location?.City;
            var country = t.Location?.Country;
            var loc = !string.IsNullOrWhiteSpace(city) || !string.IsNullOrWhiteSpace(country)
                ? $"{city}, {country}".Trim().Trim(',', ' ')
                : null;

            var lang = string.IsNullOrWhiteSpace(t.Language) ? null : t.Language;
            var dur = t.DurationHours > 0 ? $"{t.DurationHours:0.#} h" : null;
            var cap = t.MaxTourists > 0 ? $"{t.MaxTourists} " : null;

            var parts = new[] { loc, lang, dur, cap }.Where(s => !string.IsNullOrWhiteSpace(s));
            return string.Join(" • ", parts);
        }

        private int CountTouristsForTour(Tour tour, int? year)
        {
            var ids = tour.TourStartTimes
                .Where(st => !year.HasValue || st.DateStart.Year == year.Value)
                .Select(st => st.Id)
                .ToHashSet();

            return Tourists.GetAll().Count(tr => ids.Contains(tr.TourStartTimeId));
        }
    }
}
