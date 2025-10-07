using System.ComponentModel;
using BookingApp.Domain.Models;

namespace BookingApp.Services.DTO
{
    public class TouristDTO : INotifyPropertyChanged
    {
        private int _touristId;
        public int TouristId
        {
            get => _touristId;
            set { _touristId = value; OnPropertyChanged(nameof(TouristId)); }
        }

        private string _firstName;
        public string FirstName
        {
            get => _firstName;
            set { _firstName = value; OnPropertyChanged(nameof(FirstName)); }
        }

        private string _lastName;
        public string LastName
        {
            get => _lastName;
            set { _lastName = value; OnPropertyChanged(nameof(LastName)); }
        }

        private int _age;
        public int Age
        {
            get => _age;
            set { _age = value; OnPropertyChanged(nameof(Age)); }
        }

        private int _reservationId;
        public int ReservationId
        {
            get => _reservationId;
            set { _reservationId = value; OnPropertyChanged(nameof(ReservationId)); }
        }

        private int _tourStartTimeId;
        public int TourStartTimeId
        {
            get => _tourStartTimeId;
            set { _tourStartTimeId = value; OnPropertyChanged(nameof(TourStartTimeId)); }
        }

        private int _joinedKeyPoint;
        public int JoinedKeyPoint
        {
            get => _joinedKeyPoint;
            set { _joinedKeyPoint = value; OnPropertyChanged(nameof(JoinedKeyPoint)); }
        }

        private string _joinedKeyPointName;
        public string JoinedKeyPointName
        {
            get => _joinedKeyPointName;
            set { _joinedKeyPointName = value; OnPropertyChanged(nameof(JoinedKeyPointName)); }
        }

        private bool _hasArrived;
        public bool HasArrived
        {
            get => _hasArrived;
            set { _hasArrived = value; OnPropertyChanged(nameof(HasArrived)); }
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged(string name) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));


        public static TouristDTO FromDomain(Tourists t)
        {
            if (t == null) return null;
            return new TouristDTO
            {
                TouristId = t.TouristId,
                FirstName = t.FirstName,
                LastName = t.LastName,
                Age = t.Age,
                ReservationId = t.ReservationId,
                TourStartTimeId = t.TourStartTimeId,
                JoinedKeyPoint = t.JoinedKeyPoint,
                JoinedKeyPointName = t.JoinedKeyPointName,
                HasArrived = t.HasArrived
            };
        }

        public Tourists ToDomain()
        {
            return new Tourists
            {
                TouristId = this.TouristId,
                FirstName = this.FirstName,
                LastName = this.LastName,
                Age = this.Age,
                ReservationId = this.ReservationId,
                TourStartTimeId = this.TourStartTimeId,
                JoinedKeyPoint = this.JoinedKeyPoint,
                JoinedKeyPointName = this.JoinedKeyPointName,
                HasArrived = this.HasArrived
            };
        }



        public TouristDTO() { }

        public TouristDTO(Tourists tourist)
        {
            TouristId = tourist.TouristId;
            FirstName = tourist.FirstName;
            LastName = tourist.LastName;
            Age = tourist.Age;
        }

    }
}

