using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookingApp.Services.DTO
{
    public class GuestReviewDTO: INotifyPropertyChanged
    {
        public string GuestUsername { get; set; }
        public string AccommodationName { get; set; }
        public string Period { get; set; }
        public int Cleanliness { get; set; }
        public int Correctness { get; set; }
        public string Comment { get; set; }
        public List<string> Images { get; set; } = new List<string>();

        private int _currentImageIndex = 0;
        public int CurrentImageIndex
        {
            get => _currentImageIndex;
            set
            {
                if (_currentImageIndex != value)
                {
                    _currentImageIndex = value;
                    OnPropertyChanged(nameof(CurrentImage));
                }
            }
        }

        public string CurrentImage
        {
            get
            {
                if (Images != null && Images.Count > 0 && CurrentImageIndex >= 0 && CurrentImageIndex < Images.Count)
                {
                    string relativePath = Images[CurrentImageIndex];
                    string baseDir = AppDomain.CurrentDomain.BaseDirectory;
                    string fullPath = System.IO.Path.Combine(baseDir, relativePath);

                    return new Uri(fullPath, UriKind.Absolute).ToString();
                }
                return null;
            }
        }

        public bool HasImages => Images != null && Images.Count > 0;

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged(string name) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));

    }

}
