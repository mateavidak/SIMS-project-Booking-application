using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
using BookingApp.Domain.Models;
using BookingApp.Serializer;
using System.IO;
using BookingApp.Domain.IRepositories;

namespace BookingApp.Repositories
{
    public class TouristRepository :ITouristRepository
    {
        private const string FilePath = "../../../Resources/Data/tourists.csv";

        private readonly Serializer<Tourists> _serializer;
        private List<Tourists> _tourists;

        public TouristRepository()
        {
            _serializer = new Serializer<Tourists>();
            _tourists = _serializer.FromCSV(FilePath);
        }

        public List<Tourists> GetAll()
        {
            return _serializer.FromCSV(FilePath);
        }

        public Tourists Save(Tourists tourist)
        {
            tourist.TouristId = NextId();
            _tourists = _serializer.FromCSV(FilePath);
            _tourists.Add(tourist);
            _serializer.ToCSV(FilePath, _tourists);
            return tourist;
        }

        public int NextId()
        {
            _tourists = _serializer.FromCSV(FilePath);
            if (_tourists.Count < 1)
            {
                return 1;
            }
            return _tourists.Max(t => t.TouristId) + 1;
        }

        public void Delete(Tourists tourist)
        {
            _tourists = _serializer.FromCSV(FilePath);
            var found = _tourists.Find(t => t.TouristId == tourist.TouristId);
            if (found != null)
            {
                _tourists.Remove(found);
                _serializer.ToCSV(FilePath, _tourists);
            }
        }

        public Tourists Update(Tourists tourist)
        {
            _tourists = _serializer.FromCSV(FilePath);
            var current = _tourists.Find(t => t.TouristId == tourist.TouristId);
            int index = _tourists.IndexOf(current);
            _tourists.Remove(current);
            _tourists.Insert(index, tourist);  // Zadrži redosled
            _serializer.ToCSV(FilePath, _tourists);
            return tourist;
        }

        public Tourists? GetById(int id)
        {
            _tourists = _serializer.FromCSV(FilePath);
            return _tourists.FirstOrDefault(t => t.TouristId == id);
        }

        public List<Tourists> GetByReservationId(int reservationId)
        {
            _tourists = _serializer.FromCSV(FilePath);
            return _tourists.Where(t => t.ReservationId == reservationId).ToList();
        }

        public List<Tourists> GetByTourStartTimeId(int tourStartTimeId)
        {
            _tourists = _serializer.FromCSV(FilePath);
            return _tourists.Where(t => t.TourStartTimeId == tourStartTimeId).ToList();
        }

        public void SaveAll(List<Tourists> tourists)
        {
            _serializer.ToCSV(FilePath, tourists);
        }
    }
}
