using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BookingApp.Domain.IRepositories;
using BookingApp.Domain.Models;
using BookingApp.Repositories;
using BookingApp.Serializer;

namespace BookingApp.Services
{
    public class TourStartTimeService
    {
        private readonly ITourStartTimeRepository _tourStartTimeRepository;
        public TourStartTimeService(ITourStartTimeRepository tourStartTimeRepository)
        {
            _tourStartTimeRepository = tourStartTimeRepository;
        }

        public List<TourStartTime> GetAll()
        {
            return _tourStartTimeRepository.GetAll();   
        }

        public TourStartTime Update(TourStartTime tourStartTime)
        {
            return _tourStartTimeRepository.Update(tourStartTime);
        }
        public void Delete(TourStartTime tourStartTime)
        {
            if (tourStartTime == null)
                throw new ArgumentNullException(nameof(tourStartTime));

            _tourStartTimeRepository.Delete(tourStartTime);
        }
        public TourStartTime GetById(int id)
        {
           return  _tourStartTimeRepository.GetById(id);
        }
    }
}
