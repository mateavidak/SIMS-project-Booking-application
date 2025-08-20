using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookingApp.Domain.Models
{
    public class Tourists
    {
        public int TouristId { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public int Age { get; set; }
        public int JoinedKeyPoint {  get; set; } //id key point-a na kom se turista prikljucio turi
        public int ReservationId { get; set; }
        public int TourSTartTimeId { get; set; }
        

        
    }
}
