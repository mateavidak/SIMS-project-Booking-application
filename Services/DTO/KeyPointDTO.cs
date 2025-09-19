using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BookingApp.Domain.Models;

namespace BookingApp.Services.DTO
{
    public class KeyPointDTO : INotifyPropertyChanged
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

        private string _name = string.Empty;
        public string Name
        {
            get => _name;
            set { _name = value; OnPropertyChanged(nameof(Name)); }
        }

        private int _order;
        public int Order
        {
            get => _order;
            set { _order = value; OnPropertyChanged(nameof(Order)); }
        }

        private bool _isVisited;
        public bool IsVisited
        {
            get => _isVisited;
            set { _isVisited = value; OnPropertyChanged(nameof(IsVisited)); }
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged(string propertyName)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        public static KeyPoint MapToModel(KeyPointDTO dto)
        {
            return new KeyPoint
            {
                Id = dto.Id,
                TourId = dto.TourId,
                Name = dto.Name,
                Order = dto.Order,
                IsVisited = dto.IsVisited
            };
        }

        public static KeyPointDTO MapToDto(KeyPoint model)
        {
            return new KeyPointDTO
            {
                Id = model.Id,
                TourId = model.TourId,
                Name = model.Name,
                Order = model.Order ,
                IsVisited = model.IsVisited
            };
        }

    }
}
