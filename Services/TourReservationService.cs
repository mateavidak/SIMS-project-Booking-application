using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BookingApp.Domain.IRepositories;
using BookingApp.Domain.Models;
using BookingApp.Repositories;

namespace BookingApp.Services
{
    public class TourReservationService
    {
        private readonly ITourReservationRepository _tourReservationRepository;


        public TourReservationService(ITourReservationRepository tourReservationRepository)
        {
            _tourReservationRepository = tourReservationRepository;
        }

        public List<TourReservation> GetByTourId(int tourId)
        {
            return _tourReservationRepository.GetByTourId(tourId);
        }
        public List<TourReservation> GetAll()
        {
            return _tourReservationRepository.GetAll();
        }
    }
}
