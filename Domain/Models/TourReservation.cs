/*using BookingApp.Repositories;
using BookingApp.Serializer;
using BookingApp.View.Tourist;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace BookingApp.Domain.Models
{
    public class TourReservation : ISerializable
    {
        public int TourReservationId { get; set; }
        public int TourId { get; set; }
        public string TourName { get; set; }
        public Tour Tour { get; set; } 
        public List<Tourists> Turisti { get; set; } = new List<Tourists>();
        public DateTime DatumRezervacije { get; set; }
        public int BrojTurista => Turisti.Count;

        private static List<TourReservation> sveRezervacije = new List<TourReservation>();

        /*public static void DodajRezervaciju(TourReservation rezervacija)
        {
            sveRezervacije.Add(rezervacija);
        }*

        public static List<TourReservation> GetAll()
        {
            return sveRezervacije;
        }

        public static TourReservation GetById(int id)
        {
            return sveRezervacije.FirstOrDefault(r => r.TourReservationId == id);
        }

        public string[] ToCSV()
        {
            var values = new List<string>
            {
                TourReservationId.ToString(),
                TourId.ToString(),
                TourName,
                BrojTurista.ToString()
            };

            foreach (var t in Turisti)
            {
                values.Add(t.TouristId.ToString());
                values.Add(t.FirstName);
                values.Add(t.LastName);
                values.Add(t.Age.ToString());
                values.Add(t.ReservationId.ToString());
                values.Add(t.JoinedKeyPoint.ToString());
                values.Add(t.TourStartTimeId.ToString());

                values.Add(t.HasArrived.ToString());
            }

            return new[] { string.Join("|", values) };
        }

        public void FromCSV(string[] lines)
        {
            if (lines.Length == 0) return;

            var parts = lines[0].Split('|');

            TourReservationId = int.Parse(parts[0]);
            TourId = int.Parse(parts[1]);
            TourName = parts[2];
            int brojTurista = int.Parse(parts[3]);

            Turisti = new List<Tourists>();
            int index = 4;

            for (int i = 0; i < brojTurista; i++)
            {
                var turista = new Tourists
                {
                    TouristId = int.Parse(parts[index]),
                    FirstName = parts[index + 1],
                    LastName = parts[index + 2],
                    Age = int.Parse(parts[index + 3]),
                    ReservationId = int.Parse(parts[index + 4]),
                    JoinedKeyPoint = int.Parse(parts[index + 5]),
                    TourStartTimeId = int.Parse(parts[index + 6]),
                    HasArrived = bool.Parse(parts[index + 7]),

                };
                Turisti.Add(turista);
                index += 4;
            }
        }

        public void FromCSV(string line)
        {
            FromCSV(new[] { line });
        }

        public static void SaveToTwoFiles(string reservationPath, string touristsPath)
        {
            var reservationLines = new List<string>();
            var touristLines = new List<string>();

            foreach (var rez in sveRezervacije)
            {
                string reservationLine = $"{rez.TourReservationId}|{rez.TourId}|{rez.BrojTurista}|{string.Join(",", rez.Turisti.Select(t => t.TouristId))}";
                reservationLines.Add(reservationLine);

                foreach (var t in rez.Turisti)
                {
                    string touristLine = $"{t.TouristId}|{t.FirstName}|{t.LastName}|{t.Age}|{t.ReservationId}|{t.JoinedKeyPoint}|{t.TourStartTimeId}|{t.HasArrived}";
                    touristLines.Add(touristLine);
                }
            }

            File.WriteAllLines(reservationPath, reservationLines);
            File.WriteAllLines(touristsPath, touristLines);
        }


        public static void LoadFromTwoFiles(string reservationPath, string touristsPath)
        {
            sveRezervacije.Clear();

            var linesTuristi = File.ReadAllLines(touristsPath);
            var linesRezervacije = File.ReadAllLines(reservationPath);

            var sviTuristi = new List<Tourists>();
            foreach (var line in linesTuristi)
            {
                var parts = line.Split('|');
                var t = new Tourists
                {
                    TouristId = int.Parse(parts[0]),
                    FirstName = parts[1],
                    LastName = parts[2],
                    Age = int.Parse(parts[3]),
                    ReservationId = int.Parse(parts[4]),
                    JoinedKeyPoint = int.Parse(parts[5]),
                    TourStartTimeId = int.Parse(parts[6]),
                    HasArrived = bool.Parse(parts[7])
                };
                sviTuristi.Add(t);
            }

            var tourRepo = new TourRepository();
            var allTours = tourRepo.GetAll();

            foreach (var line in linesRezervacije)
            {
                var parts = line.Split('|');
                var rezervacija = new TourReservation
                {
                    TourReservationId = int.Parse(parts[0]),
                    TourId = int.Parse(parts[1])
                };

                int brojTurista = int.Parse(parts[2]);
                var turistIdList = parts[3].Split(',').Select(id => int.Parse(id)).ToList();

                foreach (var id in turistIdList)
                {
                    var t = sviTuristi.FirstOrDefault(x => x.TouristId == id);
                    if (t != null)
                    {
                        t.ReservationId = rezervacija.TourReservationId;
                        rezervacija.Turisti.Add(t);
                    }
                }

                var matchedTour = allTours.FirstOrDefault(t => t.Id == rezervacija.TourId);
                if (matchedTour != null)
                {
                    rezervacija.Tour = matchedTour;
                    rezervacija.TourName = matchedTour.Name;
                    rezervacija.DatumRezervacije = matchedTour.TourStartTimes.FirstOrDefault()?.DateStart ?? DateTime.Today;
                }

                DodajRezervaciju(rezervacija);
            }
        }

        public static void DodajRezervaciju(TourReservation rezervacija)
        {
            if (!sveRezervacije.Any(r => r.TourReservationId == rezervacija.TourReservationId))
            {
                sveRezervacije.Add(rezervacija);
            }
        }

        public static Dictionary<int, int> GetZauzetaMestaPoTuri()
        {
            return sveRezervacije
                .GroupBy(r => r.TourId)
                .ToDictionary(g => g.Key, g => g.Sum(r => r.Turisti.Count));
        }

        public static void Clear()
        {
            sveRezervacije.Clear();
        }
    }
}


Stari kod */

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
        public List<Tourists> Turisti { get; set; } = new();
        public DateTime DatumRezervacije { get; set; }
        public int BrojTurista => Turisti.Count;

        // --- CSV Serialization ---
        public string[] ToCSV()
        {
            var values = new List<string>
            {
                TourReservationId.ToString(),
                TourId.ToString(),
                TourName,
                BrojTurista.ToString()
            };
            Turisti.ForEach(t => values.AddRange(new[]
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
            int brojTurista = int.Parse(parts[3]);

            Turisti = new List<Tourists>();
            int index = 4;
            for (int i = 0; i < brojTurista; i++)
            {
                Turisti.Add(new Tourists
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
