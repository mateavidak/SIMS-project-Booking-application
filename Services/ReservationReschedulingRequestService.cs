using BookingApp.Domain.IRepositories;
using BookingApp.Domain.Models;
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

            var request = new ReservationReschedulingRequest(reservation, newStart, newEnd);
            return _requestRepo.Save(request);
        }

        public List<ReservationReschedulingRequest> GetRequestsForOwner(int ownerId)
        {
            var allReservations = _reservationRepo.GetByOwnerId(ownerId);
            var allRequests = new List<ReservationReschedulingRequest>();

            foreach (var r in allReservations)
            {
                var requests = _requestRepo.GetByReservation(r.Id);
                foreach (var req in requests)
                {
                    req.Reservation = _reservationRepo.GetById(req.ReservationId);
                }
                allRequests.AddRange(requests);
            }

            return allRequests.OrderByDescending(r => r.Id).ToList();
        }

        public List<ReservationReschedulingRequest> GetRequestsByReservation(int reservationId)
        {
            var requests = _requestRepo.GetByReservation(reservationId);
            foreach (var req in requests)
            {
                req.Reservation = _reservationRepo.GetById(req.ReservationId);
            }
            return requests;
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
                reservation.Status = ReservationStatus.Active; 
                _reservationRepo.Update(reservation);
            }

            _requestRepo.Update(request);
        }
        public void RejectRequest(ReservationReschedulingRequest request, string comment = "")
        {
            request.Status = "Declined";
            request.OwnerComment = comment;
            request.GuestNotified = false;

            var reservation = _reservationRepo.GetById(request.ReservationId);
            if (reservation != null)
            {
                reservation.Status = ReservationStatus.Declined;
                _reservationRepo.Update(reservation);
            }

            _requestRepo.Update(request);
        }

        public ReservationReschedulingRequest GetById(int id)
        {
            return _requestRepo.GetById(id);
        }

        public bool CheckAvailability(ReservationReschedulingRequest request)
        {
            var reservation = _reservationRepo.GetById(request.ReservationId);
            if (reservation == null) return false;

            var reservations = _reservationRepo.GetAll()
                .Where(r => r.Accommodation.Id == reservation.Accommodation.Id && r.Id != reservation.Id)
                .ToList();

            for (DateTime d = request.NewStartDate; d <= request.NewEndDate; d = d.AddDays(1))
            {
                if (reservations.Any(r => d >= r.StartDate && d <= r.EndDate))
                    return false;
            }

            return true;
        }

        public IEnumerable<ReservationReschedulingRequest> GetRequestsForGuest(int guestId)
        {
            var allReservations = _reservationRepo.GetByGuestId(guestId);
            var allRequests = new List<ReservationReschedulingRequest>();

            foreach (var r in allReservations)
            {
                var requests = _requestRepo.GetByReservation(r.Id);
                foreach (var req in requests)
                {
                    req.Reservation = _reservationRepo.GetById(req.ReservationId);
                }
                allRequests.AddRange(requests);
            }

            return allRequests.OrderByDescending(r => r.Id).ToList();
        }

        public void UpdateRequest(ReservationReschedulingRequest request)
        {
            _requestRepo.Update(request);
        }
    }
}
