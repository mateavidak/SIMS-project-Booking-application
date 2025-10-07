using BookingApp.Serializer;
using BookingApp.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookingApp.Domain.Models
{
    public enum ReservationStatus
    {
        Active,
        Requested,
        Approved,
        Declined,
        Past,
        Cancelled
    }

    public class AccommodationReservation : ISerializable
    {
        public int Id { get; set; }
        public Accommodation Accommodation { get; set; }
        public User Guest { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public int GuestsNumber { get; set; }
        public ReservationStatus Status { get; set; }
        public string ImagePath => Accommodation.Images.Any() ? "../../" + Accommodation.Images.First().Path : "../../placeholder.png";

        public AccommodationReservation()
        {
            Id = 0;
            Accommodation = new Accommodation();
            Guest = new User();
            StartDate = DateTime.Now;
            EndDate = DateTime.Now.AddDays(1);
            GuestsNumber = 1;
            Status = ReservationStatus.Active;
        }

        public AccommodationReservation(int id, Accommodation accommodation, User guest, DateTime startDate, DateTime endDate, int guestsNumber, ReservationStatus status)
        {
            Id = id;
            Accommodation = accommodation ?? throw new ArgumentNullException(nameof(accommodation));
            Guest = guest ?? throw new ArgumentNullException(nameof(guest));
            StartDate = startDate;
            EndDate = endDate;
            GuestsNumber = guestsNumber;
            Status = status;
        }

        public string[] ToCSV()
        {
            string[] csvValues =
            {
                Id.ToString(),
                Accommodation.Id.ToString(),
                Guest.Id.ToString(),
                StartDate.ToString("yyyy-MM-dd"),
                EndDate.ToString("yyyy-MM-dd"),
                GuestsNumber.ToString(),
                Status.ToString()
            };

            return csvValues;
        }

        public void FromCSV(string[] values)
        {
            Id = int.Parse(values[0]);

            AccommodationRepository accommodationRepository = new AccommodationRepository();
            Accommodation = accommodationRepository.GetById(int.Parse(values[1]));

            UserRepository userRepository = new UserRepository();
            Guest = userRepository.GetById(int.Parse(values[2]));

            StartDate = DateTime.Parse(values[3]);
            EndDate = DateTime.Parse(values[4]);
            GuestsNumber = int.Parse(values[5]);
            Status = Enum.TryParse(values[6], out ReservationStatus status) ? status : ReservationStatus.Active;
        }
    }
}
