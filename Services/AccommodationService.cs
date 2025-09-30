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

        public List<Accommodation> SearchAccommodations(string name, string city, string country,
                                                string type, int? guests, int? days)
        {
            var accommodations = _accommodationRepository.GetAll();

            return accommodations.Where(a =>
                (string.IsNullOrWhiteSpace(name) || a.Name.ToLower().Contains(name.ToLower())) &&
                (string.IsNullOrWhiteSpace(city) || a.Location.City.ToLower().Contains(city.ToLower())) &&
                (string.IsNullOrWhiteSpace(country) || a.Location.Country.ToLower().Contains(country.ToLower())) &&
                (string.IsNullOrWhiteSpace(type) ||
                    (Enum.TryParse(type, true, out AccommodationType parsedType) && a.Type == parsedType)) &&
                (!guests.HasValue || guests.Value <= a.MaxGuests) &&
                (!days.HasValue || days.Value >= a.MinReservationDays)
            ).ToList();
        }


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
