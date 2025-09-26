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
                .Where(r => r.Accommodation.Id == accommodationId)
                .ToList();

            var grouped = reservations
                .GroupBy(r => r.StartDate.Year)
                .Select(g =>
                {
                    int daysInYear = DateTime.IsLeapYear(g.Key) ? 366 : 365;
                    int occupied = g.Sum(r => (r.EndDate - r.StartDate).Days + 1);
                    return new
                    {
                        Year = g.Key,
                        Occupancy = occupied / (double)daysInYear
                    };
                })
                .ToList();

            if (!grouped.Any())
                return "-";

            double maxOcc = grouped.Max(x => x.Occupancy);
            var years = grouped
                .Where(x => Math.Abs(x.Occupancy - maxOcc) < 0.0001)
                .Select(x => x.Year.ToString());

            return string.Join(", ", years);
        }

        public List<string> GetMostOccupiedMonths(int accommodationId, int year)
        {
            var reservations = _reservationService
                .GetAllReservations()
                .Where(r => r.Accommodation.Id == accommodationId && r.StartDate.Year == year)
                .ToList();

            var grouped = reservations
                .GroupBy(r => r.StartDate.Month)
                .Select(g =>
                {
                    int daysInMonth = DateTime.DaysInMonth(year, g.Key);
                    int occupied = g.Sum(r => (r.EndDate - r.StartDate).Days + 1);
                    return new
                    {
                        Month = g.Key,
                        Occupancy = occupied / (double)daysInMonth
                    };
                })
                .ToList();

            if (!grouped.Any())
                return new List<string> { "-" };

            double maxOcc = grouped.Max(x => x.Occupancy);

            return grouped
                .Where(x => Math.Abs(x.Occupancy - maxOcc) < 0.0001)
                .Select(x => CultureInfo.CurrentCulture.DateTimeFormat.GetMonthName(x.Month))
                .ToList();
        }

        public List<AccommodationReservation> GetReservationsByOwner(int ownerId)
        {
            return ReservationService.GetReservationsByOwner(ownerId);
        }

    }
}
