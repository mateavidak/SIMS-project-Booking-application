using BookingApp.Domain.IRepositories;
using BookingApp.Domain.Models;
using BookingApp.Serializer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace BookingApp.Repositories
{
    public class AccommodationRepository : IAccommodationRepository
    {
        private const string FilePath = "../../../Resources/Data/accommodations.csv";

        private readonly Serializer<Accommodation> _serializer;

        private List<Accommodation> _accommodations;
        public AccommodationRepository()
        {
            _serializer = new Serializer<Accommodation>();
            _accommodations = _serializer.FromCSV(FilePath);
        }
        public int NextId()
        {
            _accommodations = _serializer.FromCSV(FilePath);
            if (_accommodations.Count < 1)
            {
                return 1;
            }
            return _accommodations.Max(c => c.Id) + 1;
        }
        public void Add(Accommodation newAccommodation)
        {
            newAccommodation.Id = NextId();
            _accommodations.Add(newAccommodation);
            _serializer.ToCSV(FilePath, _accommodations);
        }
        public List<Accommodation> GetAll()
        {
            return _serializer.FromCSV(FilePath);
        }
        public Accommodation? GetById(int Id)
        {
            _accommodations = _serializer.FromCSV(FilePath);
            return _accommodations.Find(c => c.Id == Id);
        }
        public void DeleteById(int Id)
        {
            _accommodations = _serializer.FromCSV(FilePath);
            Accommodation founded = _accommodations.Find(c => c.Id == Id);
            _accommodations.Remove(founded);
            _serializer.ToCSV(FilePath, _accommodations);
        }
        public List<Accommodation> GetByOwnerId(int ownerId)
        {
            return _accommodations.Where(a => a.OwnerId == ownerId).ToList();
        }
        public bool HasAccommodation(int ownerId, int locationId)
        {
            _accommodations = _serializer.FromCSV(FilePath);
            return _accommodations.Any(a => a.OwnerId == ownerId && a.LocationId == locationId);
        }

        public List<int> GetOwnerIdsByLocation(int locationId)
        {
            _accommodations = _serializer.FromCSV(FilePath);
            return _accommodations
                .Where(a => a.LocationId == locationId)
                .Select(a => a.OwnerId)
                .Distinct()
                .ToList();
        }
    }
}
