using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BookingApp.Domain.IRepositories;
using BookingApp.Domain.Models;
using BookingApp.Serializer;

namespace BookingApp.Repositories
{
    public class TourStartTimeRepository :ITourStartTimeRepository
    {
        private const string FilePath = "../../../Resources/Data/tour_start_times.csv";

        private readonly Serializer<TourStartTime> _serializer;
        private List<TourStartTime> _tourStartTimes;
        private readonly List<TourStartTime> _startTimes;

        public TourStartTimeRepository()
        {
            _serializer = new Serializer<TourStartTime>();
            _tourStartTimes = _serializer.FromCSV(FilePath);
            _startTimes = new List<TourStartTime>();
        }

        public List<TourStartTime> GetAll()
        {
            return _serializer.FromCSV(FilePath);
        }

        public TourStartTime GetById(int id)
        {
            _tourStartTimes = _serializer.FromCSV(FilePath);
            return _tourStartTimes.Find(t => t.Id == id);
        }

        public TourStartTime Save(TourStartTime tourStartTime)
        {
            tourStartTime.Id = NextId();
            _tourStartTimes = _serializer.FromCSV(FilePath);
            _tourStartTimes.Add(tourStartTime);
            _serializer.ToCSV(FilePath, _tourStartTimes);
            return tourStartTime;
        }

        public int NextId()
        {
            _tourStartTimes = _serializer.FromCSV(FilePath);
            if (_tourStartTimes.Count < 1)
            {
                return 1;
            }
            return _tourStartTimes.Max(t => t.Id) + 1;
        }

        public void Delete(TourStartTime tourStartTime)
        {
            _tourStartTimes = _serializer.FromCSV(FilePath);
            TourStartTime found = _tourStartTimes.Find(t => t.Id == tourStartTime.Id);
            if (found != null)
            {
                _tourStartTimes.Remove(found);
                _serializer.ToCSV(FilePath, _tourStartTimes);
            }
        }

        public TourStartTime Update(TourStartTime tourStartTime)
        {
            _tourStartTimes = _serializer.FromCSV(FilePath);
            TourStartTime current = _tourStartTimes.Find(t => t.Id == tourStartTime.Id);
            if (current != null)
            {
                int index = _tourStartTimes.IndexOf(current);
                _tourStartTimes.Remove(current);
                _tourStartTimes.Insert(index, tourStartTime);
                _serializer.ToCSV(FilePath, _tourStartTimes);
                return tourStartTime;
            }
            return null;
        }

        public List<TourStartTime> GetByIds(IEnumerable<int> ids)
        {
            _tourStartTimes = _serializer.FromCSV(FilePath);
            return _tourStartTimes.Where(i => ids.Contains(i.Id)).ToList();
        }

        public List<TourStartTime> GetByTourId(int tourId)
        {
            _tourStartTimes = _serializer.FromCSV(FilePath);
            return _tourStartTimes
                .Where(st => st.TourId == tourId)
                .ToList();
        }

    }
}
