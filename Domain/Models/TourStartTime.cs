using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BookingApp.Serializer;

namespace BookingApp.Domain.Models
{
    public class TourStartTime : ISerializable
    {
        public int Id { get; set; }
        public DateTime DatumPocetka { get; set; }

        public TourStartTime()
        {

        }
        public TourStartTime(DateTime datumPocetka)
        {
            DatumPocetka = datumPocetka;
        }

        public string[] ToCSV()
        {
            string[] values = { Id.ToString(),DatumPocetka.ToString("dd.MM.yy hh:mm") };
            return values;
        }

        public void FromCSV(string[] values)
        {
            Id = int.Parse(values[0]);
 ;

            DatumPocetka = DateTime.ParseExact(values[1], "dd.MM.yy hh:mm", CultureInfo.InvariantCulture);
        }
    }
}
