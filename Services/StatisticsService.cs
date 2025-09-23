using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BookingApp.Domain.Models;
using BookingApp.Services.DTO;
using System.Globalization;

namespace BookingApp.Services
{
    public class StatisticsService
    {
        private readonly AccommodationReservationService _reservationService;
        private readonly AccommodationService _accommodationService;
        private readonly ReservationReschedulingRequestService _reschedulingService;
        public AccommodationReservationService ReservationService => _reservationService;
        public AccommodationService AccommodationService => _accommodationService;
        public ReservationReschedulingRequestService ReschedulingService => _reschedulingService;
        public StatisticsService(AccommodationReservationService reservationService,
                                 AccommodationService accommodationService,
                                 ReservationReschedulingRequestService reschedulingService)
        {
            _reservationService = reservationService;
            _accommodationService = accommodationService;
            _reschedulingService = reschedulingService;
        }

        public List<Accommodation> GetAccommodationsByOwner(int ownerId)
        {
            return _accommodationService.GetByOwnerId(ownerId);
        }

        public List<YearlyStatisticsDTO> GetYearlyStatistics(int accommodationId, int ownerId)
        {
            var reservations = _reservationService
                .GetAllReservations()
                .Where(r => r.Accommodation.Id == accommodationId)
                .ToList();

            var reschedulings = _reschedulingService
                .GetRequestsForOwner(ownerId)
                .Where(r => r.Reservation.Accommodation.Id == accommodationId && r.Status == "Approved")
                .ToList();

            return reservations
                .GroupBy(r => r.StartDate.Year)
                .Select(g => new YearlyStatisticsDTO
                {
                    Year = g.Key,

                    Reservations = g.Count(r => r.Status == ReservationStatus.Active
                                             || r.Status == ReservationStatus.Approved
                                             || r.Status == ReservationStatus.Past),

                    Cancellations = g.Count(r => r.Status == ReservationStatus.Cancelled),

                    Reschedulings = reschedulings.Count(r => r.NewStartDate.Year == g.Key)
                })
                .Where(s => s.Reservations > 0 || s.Cancellations > 0 || s.Reschedulings > 0)
                .OrderBy(s => s.Year)
                .ToList();
        }


        public List<MonthlyStatisticsDTO> GetMonthlyStatistics(int accommodationId, int year, int ownerId)
        {
            var reservations = _reservationService
                .GetAllReservations()
                .Where(r => r.Accommodation.Id == accommodationId && r.StartDate.Year == year)
                .ToList();

            var reschedulings = _reschedulingService
                .GetRequestsForOwner(ownerId)
                .Where(r => r.Reservation.Accommodation.Id == accommodationId && r.Status == "Approved")
                .ToList();

            return reservations
                .GroupBy(r => r.StartDate.Month)
                .Select(g => new MonthlyStatisticsDTO
                {
                    Month = CultureInfo.CurrentCulture.DateTimeFormat.GetMonthName(g.Key),

                    Reservations = g.Count(r => r.Status == ReservationStatus.Active
                                             || r.Status == ReservationStatus.Approved
                                             || r.Status == ReservationStatus.Past),

                    Cancellations = g.Count(r => r.Status == ReservationStatus.Cancelled),

                    Reschedulings = reschedulings.Count(r => r.NewStartDate.Year == year
                                                          && r.NewStartDate.Month == g.Key)
                })
                .Where(s => s.Reservations > 0 || s.Cancellations > 0 || s.Reschedulings > 0)
                .OrderBy(s => DateTime.ParseExact(s.Month, "MMMM", CultureInfo.CurrentCulture).Month)
                .ToList();
        }

        public string GetMostOccupiedYear(int accommodationId)
        {
            var reservations = _reservationService
                .GetAllReservations()
                .Where(r => r.Accommodation.Id == accommodationId);

            var grouped = reservations
                .GroupBy(r => r.StartDate.Year)
                .Select(g => new
                {
                    Year = g.Key,
                    OccupiedDays = g.Sum(r => (r.EndDate - r.StartDate).Days + 1)
                })
                .OrderByDescending(x => x.OccupiedDays)
                .FirstOrDefault();

            return grouped?.Year.ToString() ?? "-";
        }

        public string GetMostOccupiedMonth(int accommodationId, int year)
        {
            var reservations = _reservationService
                .GetAllReservations()
                .Where(r => r.Accommodation.Id == accommodationId && r.StartDate.Year == year);

            var grouped = reservations
                .GroupBy(r => r.StartDate.Month)
                .Select(g => new
                {
                    Month = g.Key,
                    OccupiedDays = g.Sum(r => (r.EndDate - r.StartDate).Days + 1)
                })
                .OrderByDescending(x => x.OccupiedDays)
                .FirstOrDefault();

            return grouped != null
                ? CultureInfo.CurrentCulture.DateTimeFormat.GetMonthName(grouped.Month)
                : "-";
        }
        public List<AccommodationReservation> GetReservationsByOwner(int ownerId)
        {
            return ReservationService.GetReservationsByOwner(ownerId);
        }

    }
}
