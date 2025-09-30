using BookingApp.Domain.IRepositories;
using BookingApp.Domain.Models;
using BookingApp.Repositories;
using System.Collections.Generic;

namespace BookingApp.Services
{
    public class LocationService
    {
        private readonly ILocationRepository _locationRepository;

        public LocationService(ILocationRepository locationRepository)
        {
            _locationRepository = locationRepository;
        }

        public void AddLocation(Location location)
        {
            _locationRepository.Add(location);
        }
        public Location GetById(int id)
        {
            return _locationRepository.GetById(id);
        }
        public Location Save(Location location)
        {
            return _locationRepository.Save(location);
        }
        public List<Location> GetAll()  
        {
            return _locationRepository.GetAll();
        }
    }
}

