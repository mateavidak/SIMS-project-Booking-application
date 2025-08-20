using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookingApp.Domain.Models
{
    public class MyTourCard
    {
        public string TourName { get; set; }
        public string ReservationDate { get; set; }
        public string TouristName { get; set; }
        public string ImagePath { get; set; }
        public TourReservation OriginalReservation { get; set; }
        public bool IsFinished { get; set; }

    }
}
