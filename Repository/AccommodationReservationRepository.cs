using BookingApp.Model;
using BookingApp.Repository.AccommodationRepositories;
using BookingApp.Serializer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookingApp.Repository
{
    public class AccommodationReservationRepository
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

        public void Add(AccommodationReservation reservation)
        {
            _reservations.Add(reservation);
        }

        public void Save()
        {
            _serializer.ToCSV(FilePath, _reservations);
        }
    }
}