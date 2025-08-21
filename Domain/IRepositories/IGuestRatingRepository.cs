using BookingApp.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookingApp.Domain.IRepositories
{
    public interface IGuestRatingRepository
    {
        int NextId();
        List<GuestRating> GetAll();
        List<GuestRating> GetByOwner(int ownerId);
        bool ExistsForReservation(int reservationId);
        void Save(GuestRating rating);
        bool HasOwnerRatedAllGuests(int ownerId);
    }
}
