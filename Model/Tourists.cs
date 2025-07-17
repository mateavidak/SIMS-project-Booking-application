using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookingApp.Model
{
    public class Tourists:INotifyPropertyChanged
    {
        public int TouristId { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public int Age { get; set; }
        public int ReservationId { get; set; }
        public int TourSTartTimeId { get; set; }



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



    }
}
