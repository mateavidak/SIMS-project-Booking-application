using BookingApp.Domain.IRepositories;
using BookingApp.Domain.Models;
using BookingApp.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;

namespace BookingApp.Services
{
    public class ReservationReschedulingRequestService
    {
        private readonly IReservationReschedulingRequestRepository _requestRepo;
        private readonly IAccommodationReservationRepository _reservationRepo;

        public ReservationReschedulingRequestService(
            IReservationReschedulingRequestRepository requestRepo,
            IAccommodationReservationRepository reservationRepo)
        {
            _requestRepo = requestRepo ?? throw new ArgumentNullException(nameof(requestRepo));
            _reservationRepo = reservationRepo ?? throw new ArgumentNullException(nameof(reservationRepo));
        }

        public ReservationReschedulingRequest CreateRequest(int reservationId, DateTime newStart, DateTime newEnd)
        {
            var reservation = _reservationRepo.GetById(reservationId);
            if (reservation == null)
                throw new Exception("Reservation not found.");

            if (newStart < DateTime.Now || newEnd <= newStart)
                throw new Exception("Invalid new reservation dates.");

            var request = new ReservationReschedulingRequest(reservationId, newStart, newEnd);
            return _requestRepo.Save(request);
        }

        public List<ReservationReschedulingRequest> GetRequestsByGuest(int guestId)
        {
            var allReservations = _reservationRepo.GetByGuestId(guestId);
            var allRequests = new List<ReservationReschedulingRequest>();

            foreach (var r in allReservations)
            {
                allRequests.AddRange(_requestRepo.GetByReservation(r.Id));
            }

            return allRequests;
        }

        public List<ReservationReschedulingRequest> GetRequestsForOwner(int ownerId)
        {
            var allReservations = _reservationRepo.GetByOwnerId(ownerId);
            var allRequests = new List<ReservationReschedulingRequest>();

            foreach (var r in allReservations)
            {
                allRequests.AddRange(_requestRepo.GetByReservation(r.Id));
            }

            return allRequests.OrderByDescending(r => r.Id).ToList();
        }

        public void ApproveRequest(ReservationReschedulingRequest request, string comment = "")
        {
            request.Status = "Approved";
            request.OwnerComment = comment;
            var reservation = _reservationRepo.GetById(request.ReservationId);
            if (reservation != null)
            {
                reservation.StartDate = request.NewStartDate;
                reservation.EndDate = request.NewEndDate;
                _reservationRepo.Update(reservation);
            }
            _requestRepo.Update(request);
        }

        public void RejectRequest(ReservationReschedulingRequest request, string comment = "")
        {
            request.Status = "Rejected";
            request.OwnerComment = comment;
            _requestRepo.Update(request);
        }
        public List<ReservationReschedulingRequest> GetRequestsByReservation(int reservationId)
        {
            return _requestRepo.GetByReservation(reservationId);
        }
    }
}
