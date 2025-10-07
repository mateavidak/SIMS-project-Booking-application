using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using BookingApp.Domain.Models;

namespace BookingApp.Services
{
    public class SuggestionsService
    {
        private readonly AccommodationReservationService _reservationService;
        private readonly AccommodationService _accommodationService;

        public SuggestionsService(AccommodationReservationService reservationService,
                                  AccommodationService accommodationService)
        {
            _reservationService = reservationService;
            _accommodationService = accommodationService;
        }

        private static string LocKey(Accommodation a) => $"{a.Location.City}, {a.Location.Country}";

        public List<string> GetPopularLocations(int ownerId)
        {
            var cutoff = DateTime.Today.AddMonths(-1);

            var ownerAccs = _accommodationService.GetByOwnerId(ownerId);
            var accIds = ownerAccs.Select(a => a.Id).ToHashSet();

            var reservations = _reservationService.GetAllReservations()
                .Where(r => accIds.Contains(r.Accommodation.Id) && r.StartDate >= cutoff)
                .ToList();

            var popular = reservations
                .GroupBy(r => $"{r.Accommodation.Location.City}, {r.Accommodation.Location.Country}")
                .Select(g => new
                {
                    Location = g.Key,
                    Reservations = g.Count(),
                    Occupancy = g.Sum(x => x.GuestsNumber) / (double)g.Sum(x => x.Accommodation.MaxGuests)
                })
                .OrderByDescending(x => x.Reservations)
                .ThenByDescending(x => x.Occupancy)
                .Take(3)
                .Select(x => x.Location)
                .ToList();

            return popular;
        }

        public List<string> GetUnpopularLocations(int ownerId)
        {
            var cutoff = DateTime.Today.AddMonths(-1);
            var ownerAccs = _accommodationService.GetByOwnerId(ownerId);
            var reservations = GetRecentReservationsForOwner(ownerAccs, cutoff);

            var allOwnerLocations = GroupOwnerLocations(ownerAccs);
            var popularLocations = GetPopularLocations(ownerId).ToHashSet();

            var unpopular = allOwnerLocations
                .Where(loc => !popularLocations.Contains(loc.Location))
                .Select(loc => CalculateLocationStats(loc, reservations))
                .OrderBy(x => x.Reservations)
                .ThenBy(x => x.Occupancy)
                .Take(3)
                .Select(x => x.Location)
                .ToList();

            return unpopular;
        }

        private List<AccommodationReservation> GetRecentReservationsForOwner(List<Accommodation> ownerAccs, DateTime cutoff)
        {
            var accIds = ownerAccs.Select(a => a.Id).ToHashSet();
            return _reservationService.GetAllReservations()
                .Where(r => r.StartDate >= cutoff && accIds.Contains(r.Accommodation.Id))
                .ToList();
        }

        private List<(string Location, HashSet<int> AccIds)> GroupOwnerLocations(List<Accommodation> ownerAccs)
        {
            return ownerAccs
                .GroupBy(a => LocKey(a))
                .Select(g => (Location: g.Key, AccIds: g.Select(a => a.Id).ToHashSet()))
                .ToList();
        }

        private (string Location, int Reservations, double Occupancy) CalculateLocationStats(
            (string Location, HashSet<int> AccIds) loc,
            List<AccommodationReservation> reservations)
        {
            var res = reservations.Where(r => loc.AccIds.Contains(r.Accommodation.Id)).ToList();
            int resCount = res.Count;

            double occupancy = resCount == 0
                ? 0
                : res.Sum(r => r.GuestsNumber) / (double)res.Sum(r => r.Accommodation.MaxGuests);

            return (loc.Location, resCount, occupancy);
        }

        public List<Accommodation> GetOwnerAccommodationsAtLocation(int ownerId, string locationDisplay)
        {
            var split = locationDisplay.Split(',');
            var city = split[0].Trim();
            var country = (split.Length > 1 ? split[1].Trim() : "");

            return _accommodationService.GetByOwnerId(ownerId)
                .Where(a => a.Location.City == city && a.Location.Country == country)
                .ToList();
        }
    }
}