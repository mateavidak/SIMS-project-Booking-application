using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookingApp.Services.DTO
{
    public class GuestReservationDisplayDTO
    {
        public int ReservationId { get; set; }
        public int GuestId { get; set; }
        public string GuestUsername { get; set; }
        public int AccommodationId { get; set; }
        public string AccommodationName { get; set; }
        public int OwnerId { get; set; }
        public string Period { get; set; }

        public override string ToString()
        {
            return $"{GuestUsername} - {AccommodationName} ({Period})";
        }
    }

}
