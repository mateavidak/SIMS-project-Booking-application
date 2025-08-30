using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BookingApp.Domain.Models;
using BookingApp.Serializer;

namespace BookingApp.Domain.IRepositories
{
    public interface ITourStartTimeRepository
    {
        public List<TourStartTime> GetAll();
        public TourStartTime GetById(int id);

        public TourStartTime Save(TourStartTime tourStartTime);

        public int NextId();

        public void Delete(TourStartTime tourStartTime);

        public TourStartTime Update(TourStartTime tourStartTime);

        public List<TourStartTime> GetByIds(IEnumerable<int> ids);

        List<TourStartTime> GetByTourId(int tourId);


    }
}
