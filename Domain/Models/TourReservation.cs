using BookingApp.Repositories;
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
        public int TourStartTimeId { get; set; }
        public string TourName { get; set; }
        public Tour Tour { get; set; }
        public List<Tourists> Tourists { get; set; } = new();
        public DateTime ReservationDate { get; set; }
        public int TouristNumber => Tourists.Count;

        public string[] ToCSV()
        {
            Console.WriteLine($"=== TOUR RESERVATION ToCSV ===");
            Console.WriteLine($"TourReservationId: {TourReservationId}");
            Console.WriteLine($"TourId: {TourId}");
            Console.WriteLine($"TourStartTimeId: {TourStartTimeId}");
            Console.WriteLine($"TourName: {TourName}");
            Console.WriteLine($"Tourists count: {Tourists?.Count ?? 0}");

            string touristIds = string.Join(",",
                (Tourists ?? new List<Tourists>())
                .Where(t => t != null)
                .Select(t => t.TouristId.ToString()));

            Console.WriteLine($"Tourist IDs: {touristIds}");

            string[] values = {
        TourReservationId.ToString(),
        TourId.ToString(),
        TourStartTimeId.ToString(),
        TourName ?? string.Empty,
        ReservationDate.ToString("yyyy-MM-dd HH:mm:ss"),
        touristIds
    };

            Console.WriteLine($"CSV values: {string.Join("|", values)}");
            return values;
        }

        public void FromCSV(string[] values)
        {
            if (values == null || values.Length < 6)
                throw new ArgumentException("Invalid CSV for TourReservation");

            TourReservationId = ParseInt(values[0]);
            TourId = ParseInt(values[1]);
            TourStartTimeId = ParseInt(values[2]);
            TourName = values[3];
            ReservationDate = ParseDateTime(values[4]);

            // Load related entities
            var tourRepo = new TourRepository();
            var touristRepo = new TouristRepository();

            Tour = tourRepo.GetById(TourId);
            Tourists = GetIds(values, 5).Select(id => touristRepo.GetById(id)).Where(t => t != null).ToList();

            // Set ReservationId for each tourist
            foreach (var tourist in Tourists)
            {
                tourist.ReservationId = TourReservationId;
            }
        }

        private static IEnumerable<int> GetIds(string[] v, int idx)
        {
            if (v.Length <= idx || string.IsNullOrWhiteSpace(v[idx]))
                return Enumerable.Empty<int>();
            return v[idx].Split(',').Select(ParseInt);
        }

        private static int ParseInt(string s) => int.Parse(s);

        private static DateTime ParseDateTime(string s)
        {
            if (DateTime.TryParse(s, out DateTime result))
                return result;
            return DateTime.Now; // fallback
        }
    }
}