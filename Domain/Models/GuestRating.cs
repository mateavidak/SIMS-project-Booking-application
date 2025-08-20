using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BookingApp.Serializer;


namespace BookingApp.Domain.Models
{
    public class GuestRating : ISerializable
    {
        public int Id { get; set; }
        public int GuestId { get; set; }
        public int OwnerId { get; set; }
        public int AccommodationId { get; set; }
        public int ReservationId { get; set; }

        public int Cleanliness { get; set; }
        public int RuleCompliance { get; set; }

        public string Comment { get; set; }
        public bool IsRated { get; set; } = false;
        public User Guest { get; set; }
        public Accommodation Accommodation { get; set; }

        public GuestRating() { }

        public GuestRating(int guestId, int ownerId, int accommodationId, int reservationId,
            int cleanliness, int ruleCompliance, string comment)
        {
            GuestId = guestId;
            OwnerId = ownerId;
            AccommodationId = accommodationId;
            ReservationId = reservationId;
            Cleanliness = cleanliness;
            RuleCompliance = ruleCompliance;
            Comment = comment;
            IsRated = true;
        }


        public string[] ToCSV()
        {
            return new string[]
            {
                Id.ToString(),
                GuestId.ToString(),
                OwnerId.ToString(),
                AccommodationId.ToString(),
                ReservationId.ToString(),
                Cleanliness.ToString(),
                RuleCompliance.ToString(),
                Comment ?? "",
                IsRated.ToString()
            };
        }

        public void FromCSV(string[] values)
        {
            Id = int.Parse(values[0]);
            GuestId = int.Parse(values[1]);
            OwnerId = int.Parse(values[2]);
            AccommodationId = int.Parse(values[3]);
            ReservationId = int.Parse(values[4]);
            Cleanliness = int.Parse(values[5]);
            RuleCompliance = int.Parse(values[6]);
            Comment = values[7];
            IsRated = bool.Parse(values[8]);
        }
    }
}
