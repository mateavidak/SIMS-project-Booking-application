using BookingApp.Domain.Models;
using BookingApp.Serializer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BookingApp.Domain.IRepositories;

namespace BookingApp.Repositories
{
    public class AccommodationReservationRepository : IAccommodationReservationRepository
    {
        private const string FilePath = "../../../Resources/Data/accommodationReservations.csv";
        private readonly Serializer<AccommodationReservation> _serializer = new Serializer<AccommodationReservation>();
        private List<AccommodationReservation> _reservations;

        public AccommodationReservationRepository()
        {
            _reservations = _serializer.FromCSV(FilePath);
        }

        public List<AccommodationReservation> GetAll()
        {
            return _serializer.FromCSV(FilePath);
        }

        public List<AccommodationReservation> GetByOwnerId(int ownerId)
        {
            var all = GetAll();
            return all
                .Where(r => r.Accommodation.OwnerId == ownerId)
                .ToList();
        }

        private int NextId()
        {
            if (_reservations.Count == 0)
                return 1;
            return _reservations.Max(r => r.Id) + 1;
        }

        public void Add(AccommodationReservation reservation)
        {
            reservation.Id = NextId(); 
            _reservations.Add(reservation);
            Save();
        }

        public void Save()
        {
            _serializer.ToCSV(FilePath, _reservations);
        }
        public AccommodationReservation GetById(int id)
        {
            return _reservations.FirstOrDefault(r => r.Id == id);
        }
        public AccommodationReservation GetByGuestAndAccommodation(int guestId, int accommodationId)
        {
            return _reservations.FirstOrDefault(r => r.Guest.Id == guestId && r.Accommodation.Id == accommodationId);
        }
        public List<AccommodationReservation> GetByGuestId(int guestId)
        {
            return _reservations.Where(r => r.Guest.Id == guestId).ToList();
        }

        public void Update(AccommodationReservation reservation)
        {
            var index = _reservations.FindIndex(r => r.Id == reservation.Id);
            if (index != -1)
            {
                _reservations[index] = reservation;
                Save(); 
            }
        }



    }
}