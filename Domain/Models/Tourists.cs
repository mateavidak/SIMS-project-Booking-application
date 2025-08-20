using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BookingApp.Serializer;
using BookingApp.Repositories;

namespace BookingApp.Domain.Models
{
    public class Tourists : ISerializable, INotifyPropertyChanged
    {
        public int TouristId { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public int Age { get; set; }
        public int ReservationId { get; set; }
        public int TourSTartTimeId { get; set; }

        private static List<Tourists> sviTuristi = new List<Tourists>();

        public static List<Tourists> GetAll()
        {
            return sviTuristi;
        }

        private int joinedKeyPoint;
        public int JoinedKeyPoint
        {
            get => joinedKeyPoint;
            set
            {
                joinedKeyPoint = value;
                OnPropertyChanged(nameof(JoinedKeyPoint));
            }
        }

        private string joinedKeyPointName;
        public string JoinedKeyPointName
        {
            get => joinedKeyPointName;
            set
            {
                joinedKeyPointName = value;
                OnPropertyChanged(nameof(JoinedKeyPointName));
            }
        }

        private bool hasArrived;


        public bool HasArrived
        {
            get => hasArrived;
            set
            {
                hasArrived = value;
                OnPropertyChanged(nameof(HasArrived));
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected void OnPropertyChanged(string name)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }


        public string[] ToCSV()
        {
            string[] values = {
        TouristId.ToString(),
        FirstName,
        LastName,
        Age.ToString(),
        ReservationId.ToString(),
         JoinedKeyPoint.ToString(),

       // TourSTartTimeId.ToString(),
        HasArrived.ToString(),
    };
            return values;
        }

        public void FromCSV(string[] values)
        {
            TouristId = int.Parse(values[0]);
            FirstName = values[1];
            LastName = values[2];
            Age = int.Parse(values[3]);
            ReservationId = int.Parse(values[4]);
            JoinedKeyPoint = int.Parse(values[5]);

            // TourSTartTimeId = int.Parse(values[6]);
            HasArrived = bool.Parse(values[6]);
        }

    }
}
