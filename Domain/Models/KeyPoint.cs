using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BookingApp.Serializer;

namespace BookingApp.Domain.Models
{
    public class KeyPoint : ISerializable, INotifyPropertyChanged
    {
        public int Id { get; set; }
        public int TourId { get; set; }
        public string Name { get; set; }
        public int Order { get; set; }

        private bool _isVisited;
        public bool IsVisited
        {
            get => _isVisited;
            set
            {
                if (_isVisited != value)
                {
                    _isVisited = value;
                    OnPropertyChanged(nameof(IsVisited));
                }
            }
        }
        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }



        public KeyPoint()
        {
            Name = string.Empty;
        }

        public KeyPoint(int tourId, string name, int order)
        {
            TourId = tourId;
            Name = name;
            Order = order;
            IsVisited = false;
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        public string[] ToCSV()
        {
            string[] values = { Id.ToString(), TourId.ToString(), Name, Order.ToString(), IsVisited.ToString() };
            return values;

        }

        public void FromCSV(string[] values)
        {
            Id = int.Parse(values[0]);
            TourId = int.Parse(values[1]);
            Name = values[2];
            Order = int.Parse(values[3]);
            IsVisited = bool.Parse(values[4]);
        }
    }
}
