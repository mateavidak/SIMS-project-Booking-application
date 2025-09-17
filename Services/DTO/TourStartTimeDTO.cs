using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookingApp.Services.DTO
{
    public class TourStartTimeDTO : INotifyPropertyChanged
    {
        private int _id;
        public int Id
        {
            get => _id;
            set { _id = value; OnPropertyChanged(nameof(Id)); }
        }

        private int _tourId;
        public int TourId
        {
            get => _tourId;
            set { _tourId = value; OnPropertyChanged(nameof(TourId)); }
        }

        private DateTime _dateStart;
        public DateTime DateStart
        {
            get => _dateStart;
            set { _dateStart = value; OnPropertyChanged(nameof(DateStart)); }
        }

        private bool _started;
        public bool Started
        {
            get => _started;
            set { _started = value; OnPropertyChanged(nameof(Started)); }
        }

        private bool _finished;
        public bool Finished
        {
            get => _finished;
            set { _finished = value; OnPropertyChanged(nameof(Finished)); }
        }

        private int _emptySpots;
        public int EmptySpots
        {
            get => _emptySpots;
            set { _emptySpots = value; OnPropertyChanged(nameof(EmptySpots)); }
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged(string propertyName)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}
