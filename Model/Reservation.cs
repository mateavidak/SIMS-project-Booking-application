using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;


namespace BookingApp.Model
{
   public class Reservation
    {
        public int ReservationId { get; set; } 
        public int TourId { get; set; }
        public string TourName { get; set; }
        public List<Tourists> Turisti { get; set; } = new List<Tourists>();
        public DateTime DatumRezervacije { get; set; }
        public int BrojTurista => Turisti.Count;
    }

    // Staticka klasa za cuvanje svih rezervacija u memoriji
    public class Reservations
    {
        private static List<Reservation> sveRezervacije = new List<Reservation>();

        public static void DodajRezervaciju(Reservation rezervacija)
        {
            sveRezervacije.Add(rezervacija);
        }

        public static List<Reservation> GetAll()
        {
            return sveRezervacije;
        }

        public static Reservation GetById(int id)
        {
            return sveRezervacije.FirstOrDefault(r => r.ReservationId == id);
        }

        public static List<string> ToCSV()
        {
            List<string> lines = new List<string>();

            foreach (var rezervacija in sveRezervacije)
            {
                foreach (var turista in rezervacija.Turisti)
                {
                    string line = $"{rezervacija.ReservationId} | {rezervacija.TourId} | {rezervacija.BrojTurista} | " +
                                  $"{turista.TouristId} | {turista.FirstName} | {turista.LastName}";
                    lines.Add(line);
                }
            }

            return lines;
        }

        public static void FromCSV(string[] csvLines)
        {
            sveRezervacije.Clear();

            Dictionary<int, Reservation> map = new Dictionary<int, Reservation>();

            foreach (var line in csvLines)
            {
                var tokens = line.Split('|').Select(t => t.Trim()).ToArray(); // razdvajamo po '|', uklanjamo razmake

                int reservationId = int.Parse(tokens[0]);
                int tourId = int.Parse(tokens[1]);
                // int brojTurista = int.Parse(tokens[2]); // može da se ignoriše
                int touristId = int.Parse(tokens[3]);
                string firstName = tokens[4];
                string lastName = tokens[5];

                if (!map.ContainsKey(reservationId))
                {
                    map[reservationId] = new Reservation
                    {
                        ReservationId = reservationId,
                        TourId = tourId,
                        Turisti = new List<Tourists>(),
                        DatumRezervacije = DateTime.Now // ako želiš, dodaj i u CSV pa parsiraj
                    };
                }

                map[reservationId].Turisti.Add(new Tourists
                {
                    TouristId = touristId,
                    FirstName = firstName,
                    LastName = lastName
                });
            }

            foreach (var rezervacija in map.Values)
            {
                sveRezervacije.Add(rezervacija);
            }
        }


        public static void SaveToFile(string path)
        {
            var lines = ToCSV();
            File.WriteAllLines(path, lines);
        }

        public static void LoadFromFile(string path)
        {
            var lines = File.ReadAllLines(path);
            FromCSV(lines);
        }

        public static List<string> ToCSV(Reservation rezervacija)
        {
            List<string> lines = new List<string>();

            foreach (var turista in rezervacija.Turisti)
            {
                string line = $"{rezervacija.ReservationId} | {rezervacija.TourId} | {rezervacija.BrojTurista} | " +
                              $"{turista.TouristId} | {turista.FirstName} | {turista.LastName}";
                lines.Add(line);
            }

            return lines;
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

