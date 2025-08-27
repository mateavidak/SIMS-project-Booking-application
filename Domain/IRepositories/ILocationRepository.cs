using System.Collections.Generic;
using BookingApp.Domain.Models;

namespace BookingApp.Domain.IRepositories
{
    public interface ILocationRepository
    {
        void Add(Location newLocation);
        List<Location> GetAll();
        Location? GetById(int id);
        Location Save(Location location);
        int NextId();
    }
}
