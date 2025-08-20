using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
using BookingApp.Serializer;
using System.IO;
using BookingApp.Domain.Models;

namespace BookingApp.Repositories
{
    public class TourRepository
    {
        private const string FilePath = "../../../Resources/Data/tours.csv";

        private readonly Serializer<Tour> _serializer;

        private List<Tour> _tours;

        public TourRepository()
        {
            _serializer = new Serializer<Tour>();
            _tours = _serializer.FromCSV(FilePath);
        }

        public List<Tour> GetAll()
        {
            return _serializer.FromCSV(FilePath);
        }

        public Tour Save(Tour tour)
        {
            tour.Id = NextId();
            _tours = _serializer.FromCSV(FilePath);
            _tours.Add(tour);
            _serializer.ToCSV(FilePath, _tours);
            return tour;
        }

        public int NextId()
        {
            _tours = _serializer.FromCSV(FilePath);
            if (_tours.Count < 1)
            {
                return 1;
            }
            return _tours.Max(c => c.Id) + 1;
        }


        public void Delete(Tour tour)
        {
            _tours = _serializer.FromCSV(FilePath);
            Tour founded = _tours.Find(c => c.Id == tour.Id);
            _tours.Remove(founded);
            _serializer.ToCSV(FilePath, _tours);
        }

        public Tour Update(Tour tour)
        {
            _tours = _serializer.FromCSV(FilePath);
            Tour current = _tours.Find(c => c.Id == tour.Id);
            int index = _tours.IndexOf(current);
            _tours.Remove(current);
            _tours.Insert(index, tour);       // keep ascending order of ids in file 
            _serializer.ToCSV(FilePath, _tours);
            return tour;
        }

        public List<Tour> GetByUser(User user)
        {
            _tours = _serializer.FromCSV(FilePath);
            return _tours.FindAll(c => c.GuideId == user.Id);
        }

        public void SaveAll(List<Tour> tours)
        {
            _serializer.ToCSV(FilePath, tours);
        }

        public Tour? GetById(int id)
        {
            _tours = _serializer.FromCSV(FilePath);
            return _tours.Find(i => i.Id == id);
        }
    }
}

      /*  public void UpdateReservedSpots(int tourId, int brojNovihRezervacija)
        {
            var tours = GetAll();
            var tour = tours.FirstOrDefault(t => t.Id == tourId);
            if (tour != null)
            {
                tour.ReservedSpots += brojNovihRezervacija;
                SaveAll(tours); // metoda koja upisuje sve ture u fajl
            }
        }


        public Tour? GetById(int id)
        {
            _tours = _serializer.FromCSV(FilePath);
            return _tours.Find(i => i.Id == id);
        }

    }
}*/
