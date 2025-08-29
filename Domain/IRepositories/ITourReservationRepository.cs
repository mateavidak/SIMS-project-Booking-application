/*using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BookingApp.Domain.Models;

namespace BookingApp.Domain.IRepositories
{
    public interface ITourReservationRepository
    {


        public List<TourReservation> GetAll();
        //public TourReservation GetById(int id);

        public TourReservation Save(TourReservation reservation);

        public int NextId();

        public void Delete(TourReservation reservation);
        public TourReservation Update(TourReservation reservation);

        public List<TourReservation> GetByTourId(int tourId);
        public List<TourReservation> GetReservationsByTouristId(int touristId);


        public void SaveAll(List<TourReservation> reservations);

        public int GetUkupanBrojTuristaZaTuru(int tourId);
    }
}
staro */

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BookingApp.Domain.Models;


namespace BookingApp.Domain.IRepositories
{
    public interface ITourReservationRepository
    {
        TourReservation Save(TourReservation reservation);
        TourReservation Update(TourReservation reservation);
        void Delete(TourReservation reservation);
        void SaveAll(List<TourReservation> reservations);

        List<TourReservation> GetAll();
        TourReservation GetById(int id);
    }
}

