using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BookingApp.Domain.Models;
using BookingApp.Repositories;
using BookingApp.Domain.IRepositories;

namespace BookingApp.Services
{
    public class AccommodationService
    {
        private readonly IAccommodationRepository _accommodationRepository;

        public AccommodationService(IAccommodationRepository accommodationRepository)
        {
            _accommodationRepository = accommodationRepository;
        }

        public List<Accommodation> GetAllAccommodations()
        {
            return _accommodationRepository.GetAll();
        }

        public List<Accommodation> SearchAccommodations( string name, string city, string country, string type, int? guests, int? days)
        {
                var accommodations = _accommodationRepository.GetAll();

                return accommodations.Where(a =>
                    MatchesName(a, name) &&
                    MatchesCity(a, city) &&
                    MatchesCountry(a, country) &&
                    MatchesType(a, type) &&
                    MatchesGuests(a, guests) &&
                    MatchesDays(a, days)
                ).ToList();
        }

        private bool MatchesName(Accommodation a, string name)
            => string.IsNullOrWhiteSpace(name) || a.Name.Contains(name, StringComparison.OrdinalIgnoreCase);

        private bool MatchesCity(Accommodation a, string city)
            => string.IsNullOrWhiteSpace(city) || a.Location.City.Contains(city, StringComparison.OrdinalIgnoreCase);

        private bool MatchesCountry(Accommodation a, string country)
            => string.IsNullOrWhiteSpace(country) || a.Location.Country.Contains(country, StringComparison.OrdinalIgnoreCase);

        private bool MatchesType(Accommodation a, string type)
        {
            if (string.IsNullOrWhiteSpace(type)) return true;
            return Enum.TryParse(type, true, out AccommodationType parsedType) && a.Type == parsedType;
        }

        private bool MatchesGuests(Accommodation a, int? guests)
            => !guests.HasValue || guests.Value <= a.MaxGuests;

        private bool MatchesDays(Accommodation a, int? days)
            => !days.HasValue || days.Value >= a.MinReservationDays;

        public void AddAccommodation(Accommodation accommodation)
        {
            _accommodationRepository.Add(accommodation);

            var locationRepo = new LocationRepository();
            accommodation.Location = locationRepo.GetById(accommodation.LocationId);
        }
        public List<Accommodation> GetByOwnerId(int ownerId)
        {
            return _accommodationRepository.GetByOwnerId(ownerId);
        }
        public void DeleteById(int id)
        {
            _accommodationRepository.DeleteById(id);
        }
    }
}
