using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookingApp.Services.DTO
{
    public class MonthlyStatisticsDTO
    {
        public string Month { get; set; }
        public int Reservations { get; set; }
        public int Cancellations { get; set; }
        public int Reschedulings { get; set; }
    }
}
