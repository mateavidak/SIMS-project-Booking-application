using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookingApp.Services.DTO
{
    public class TourSearchDTO
    {
        public class TourSearchParameters
        {
            public string City { get; set; }
            public string Country { get; set; }
            public double? DurationHours { get; set; }
            public string Language { get; set; }
            public int? NumberOfPeople { get; set; }
        }
    


    }
}
