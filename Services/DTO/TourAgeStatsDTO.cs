using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookingApp.Services.DTO
{
    public sealed class TourAgeStatsDTO
    {
        public int Under18 { get; init; }
        public int Between18And50 { get; init; }
        public int Over50 { get; init; }
        public int Attended { get; init; }
        public int Total => Under18 + Between18And50 + Over50;

        public double PctUnder18 => Total == 0 ? 0 : (double)Under18 / Total;
        public double Pct18to50 => Total == 0 ? 0 : (double)Between18And50 / Total;
        public double PctOver50 => Total == 0 ? 0 : (double)Over50 / Total;
    }

}
