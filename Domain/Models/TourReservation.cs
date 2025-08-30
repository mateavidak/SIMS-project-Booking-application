using BookingApp.Serializer;
using System;
using System.Collections.Generic;
using System.Linq;

namespace BookingApp.Domain.Models
{
    public class TourReservation : ISerializable
    {
        public int TourReservationId { get; set; }
        public int TourId { get; set; }
        public string TourName { get; set; }
        public Tour Tour { get; set; }
        public List<Tourists> Tourists { get; set; } = new();
        public DateTime ReservationDate { get; set; }
        public int TouristNumber => Tourists.Count;

        public string[] ToCSV()
        {
            var values = new List<string>
            {
                TourReservationId.ToString(),
                TourId.ToString(),
                TourName,
                TouristNumber.ToString()
            };
            Tourists.ForEach(t => values.AddRange(new[]
            {
                t.TouristId.ToString(),
                t.FirstName,
                t.LastName,
                t.Age.ToString(),
                t.ReservationId.ToString(),
                t.JoinedKeyPoint.ToString(),
                t.TourStartTimeId.ToString(),
                t.HasArrived.ToString()
            }));
            return new[] { string.Join("|", values) };
        }

        public void FromCSV(string[] lines)
        {
            if (lines.Length == 0) return;
            var parts = lines[0].Split('|');
            TourReservationId = int.Parse(parts[0]);
            TourId = int.Parse(parts[1]);
            TourName = parts[2];
            int touristNumber = int.Parse(parts[3]);

            Tourists = new List<Tourists>();
            int index = 4;
            for (int i = 0; i < touristNumber; i++)
            {
                Tourists.Add(new Tourists
                {
                    TouristId = int.Parse(parts[index]),
                    FirstName = parts[index + 1],
                    LastName = parts[index + 2],
                    Age = int.Parse(parts[index + 3]),
                    ReservationId = int.Parse(parts[index + 4]),
                    JoinedKeyPoint = int.Parse(parts[index + 5]),
                    TourStartTimeId = int.Parse(parts[index + 6]),
                    HasArrived = bool.Parse(parts[index + 7])
                });
                index += 8;
            }
        }

        public void FromCSV(string line) => FromCSV(new[] { line });
    }
}
