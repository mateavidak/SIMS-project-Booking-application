using System;
using System.Collections.Generic;
using BookingApp.Domain.Models;

namespace BookingApp.Services.DTO
{
    public class TourReservationDTO
    {
        public int TourReservationId { get; set; }
        public int TourId { get; set; }
        public int TourStartTimeId { get; set; } // Dodano
        public string TourName { get; set; }
        public TourDTO Tour { get; set; }
        public List<TouristDTO> Tourists { get; set; } = new();
        public DateTime ReservationDate { get; set; }
        public int TouristNumber => Tourists.Count;

        public static TourReservationDTO FromDomain(TourReservation r)
        {
            if (r == null) return null;
            return new TourReservationDTO
            {
                TourReservationId = r.TourReservationId,
                TourId = r.TourId,
                TourStartTimeId = r.TourStartTimeId, // Dodano
                TourName = r.TourName,
                Tourists = (r.Tourists ?? new List<Tourists>()).ConvertAll(TouristDTO.FromDomain),
                ReservationDate = r.ReservationDate
            };
        }

        public TourReservation ToDomain()
        {
            return new TourReservation
            {
                TourReservationId = this.TourReservationId,
                TourId = this.TourId,
                TourStartTimeId = this.TourStartTimeId, // Dodano
                TourName = this.TourName,
                Tourists = (this.Tourists ?? new List<TouristDTO>()).ConvertAll(t => t.ToDomain()),
                ReservationDate = this.ReservationDate
            };
        }
    }
}