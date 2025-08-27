using BookingApp.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookingApp.Domain.IRepositories
{
    public interface IAccommodationReservationRepository
    {        
        List<AccommodationReservation> GetAll();
        AccommodationReservation? GetById(int id);
        void Add(AccommodationReservation reservation);
        void Save();
        List<AccommodationReservation> GetByOwnerId(int ownerId);
        AccommodationReservation? GetByGuestAndAccommodation(int guestId, int accommodationId);
        void Update(AccommodationReservation reservation);
        List<AccommodationReservation> GetByGuestId(int guestId);
    }
}
