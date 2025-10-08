using BookingApp.Domain.Models;
using BookingApp.Services.DTO;
using System;
using System.Collections.Generic;
using System.Linq;

namespace BookingApp.Services
{
    public class TourRequestMatcher
    {
        private readonly TourRequestParser _parser;

        public TourRequestMatcher()
        {
            _parser = new TourRequestParser();
        }

        public List<int> FindMatchingTourists(Tour tour)
        {
            if (tour?.Location == null)
            {
                Console.WriteLine("Tour has no location!");
                return new List<int>();
            }

            Console.WriteLine($"\n=== CHECKING TOUR: {tour.Name} ===");
            LogTourDetails(tour);

            var requests = _parser.ParseAll();
            var activeRequests = requests.Where(r => r.IsActive());

            return activeRequests
                .Where(request => DoesMatch(request, tour))
                .Select(request => request.TouristId)
                .Distinct()
                .ToList();
        }

        private bool DoesMatch(TourRequestData request, Tour tour)
        {
            bool locationMatch = request.LocationId == tour.Location.Id;
            bool languageMatch = MatchesLanguage(request.Language, tour.Language);

            LogMatchResult(request, locationMatch, languageMatch);

            return locationMatch || languageMatch;
        }

        private bool MatchesLanguage(string requestLang, string tourLang)
        {
            return !string.IsNullOrEmpty(requestLang) &&
                   !string.IsNullOrEmpty(tourLang) &&
                   requestLang.Equals(tourLang, StringComparison.OrdinalIgnoreCase);
        }

        private void LogTourDetails(Tour tour)
        {
            Console.WriteLine($"Location ID: {tour.Location.Id}, " +
                            $"City: {tour.Location.City}, " +
                            $"Language: {tour.Language}");
        }

        private void LogMatchResult(TourRequestData request, bool locationMatch, bool languageMatch)
        {
            Console.WriteLine($"Request {request.RequestId}: " +
                            $"Location={locationMatch}, Language={languageMatch}");

            if (locationMatch || languageMatch)
                Console.WriteLine($"✓ MATCH FOUND for tourist {request.TouristId}!");
        }
    }
}