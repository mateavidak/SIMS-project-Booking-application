using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BookingApp.Serializer;

namespace BookingApp.Domain.Models
{
    public class TourStartTime : ISerializable, INotifyPropertyChanged
    {
        public int Id { get; set; }
        public int TourId { get; set; }
        public DateTime DateStart { get; set; }

        private bool _finished;
        private bool _started;
        public bool Started
        {
            get => _started;
            set
            {
                if (_started != value)
                {
                    _started = value;
                    OnPropertyChanged(nameof(Started));
                }
            }
        }

        public bool Finished
        {
            get => _finished;
            set
            {
                if (_finished != value)
                {
                    _finished = value;
                    OnPropertyChanged(nameof(Finished));
                }
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged(string name)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }
        public int EmptySpots;

        public TourStartTime()
        {

        }
        public TourStartTime(DateTime dateStart)
        {
            DateStart = dateStart;
        }

        public string[] ToCSV()
        {
            return new string[]
            {
                Id.ToString(),
                TourId.ToString(),
                DateStart.ToString("dd.MM.yy HH:mm"),
                Started.ToString(),
                Finished.ToString(),
                EmptySpots.ToString()
            };
        }

        public void FromCSV(string[] values)
        {
            Id = int.Parse(values[0]);
            TourId = int.Parse(values[1]);
            DateStart = DateTime.ParseExact(values[2], "dd.MM.yy HH:mm", CultureInfo.InvariantCulture);
            Started = bool.Parse(values[3]);
            Finished = bool.Parse(values[4]);
            EmptySpots = int.Parse(values[5]);
        }
    }
}
