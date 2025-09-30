using BookingApp.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookingApp.Domain.IRepositories
{
    public interface IAccommodationRepository
    {
        List<Accommodation> GetAll();
        Accommodation? GetById(int id);
        void Add(Accommodation newAccommodation);
        void DeleteById(int id);
        List<Accommodation> GetByOwnerId(int ownerId);
        bool HasAccommodation(int ownerId, int locationId);
        List<int> GetOwnerIdsByLocation(int locationId);
    }
}
