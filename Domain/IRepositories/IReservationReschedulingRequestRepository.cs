using BookingApp.Domain.Models;
using System.Collections.Generic;

namespace BookingApp.Domain.IRepositories
{
    public interface IReservationReschedulingRequestRepository
    {
        ReservationReschedulingRequest Save(ReservationReschedulingRequest request);
        List<ReservationReschedulingRequest> GetByReservation(int reservationId);
        List<ReservationReschedulingRequest> GetAll();
        void Update(ReservationReschedulingRequest request);
        ReservationReschedulingRequest GetById(int id);

    }
}
