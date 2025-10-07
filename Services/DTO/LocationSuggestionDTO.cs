using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookingApp.Services.DTO
{
    public class LocationSuggestionDTO
    {
        public string City { get; set; }
        public string Country { get; set; }
        public int ReservationCount { get; set; }
        public double OccupancyRate { get; set; } // 0 - 1

        public string DisplayName => $"{City}, {Country}";
    }
}
