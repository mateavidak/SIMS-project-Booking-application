using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BookingApp.Domain.Models;

namespace BookingApp.Services.DTO
{
    public class TourReviewDTO:INotifyPropertyChanged
    {

        public int Id { get; set; } 
        public string TouristName { get; set; }
        public int TouristAge { get; set; }
        public string JoinedKeyPointName { get; set; }
        public double Rating { get; set; }
        public string Comment { get; set; }
        public bool IsValid { get; set; } 

        public double GuideKnowledge { get; set; }
        public double GuideLanguage { get; set; }
        public double TourInterest { get; set; }

        public List<Image> Images { get; set; }



        private bool _isReported;
        public bool IsReported
        {
            get => _isReported;
            set
            {
                if (_isReported != value)
                {
                    _isReported = value;
                    OnPropertyChanged(nameof(IsReported));
                }
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged(string propertyName)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}
