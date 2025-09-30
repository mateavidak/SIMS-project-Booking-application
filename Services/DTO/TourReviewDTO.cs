using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Windows.Media;
using BookingApp.Domain.Models;
using FontAwesome.WPF;

namespace BookingApp.Services.DTO
{
    public class TourReviewDTO : INotifyPropertyChanged
    {
        public int Id { get; set; }
        public string TouristName { get; set; }
        public int TouristAge { get; set; }
        public int TourReservationId { get; set; }

        public string JoinedKeyPointName { get; set; }

        private string _comment;
        public string Comment
        {
            get => _comment;
            set
            {
                if (_comment != value)
                {
                    _comment = value;
                    OnPropertyChanged(nameof(Comment));
                }
            }
        }
        public double Rating => Math.Round((GuideKnowledge + GuideLanguage + TourInterest) / 3.0, 1);
        public double RoundedRating => Math.Round(Rating * 2, MidpointRounding.AwayFromZero) / 2.0;

        public bool IsValid { get; set; }

        public double GuideKnowledge { get; set; }
        public double GuideLanguage { get; set; }
        public double TourInterest { get; set; }

        private List<ImageDTO> _images = new();
        public List<ImageDTO> Images
        {
            get => _images;
            set
            {
                _images = value ?? new List<ImageDTO>();
                if (_images.Count == 0) _imageIndex = 0;
                else if (_imageIndex < 1) _imageIndex = 1;
                else if (_imageIndex > _images.Count) _imageIndex = _images.Count;

                OnPropertyChanged(nameof(Images));
                OnPropertyChanged(nameof(ImagesCount));
                OnPropertyChanged(nameof(CurrentImagePath));
            }
        }

        public int ImagesCount => Images?.Count ?? 0;

        private int _imageIndex = 1;
        public int ImageIndex
        {
            get => _imageIndex;
            set
            {
                int newVal = value;
                int count = Images?.Count ?? 0;

                if (count == 0) newVal = 0;
                else newVal = Math.Max(1, Math.Min(value, count));

                if (_imageIndex != newVal)
                {
                    _imageIndex = newVal;
                    OnPropertyChanged(nameof(ImageIndex));
                    OnPropertyChanged(nameof(CurrentImagePath)); 
                }
            }
        }

public int FullStars => (int)Math.Floor(Rating);
    public bool HasHalfStar
    {
        get
        {
            var frac = Rating - Math.Floor(Rating);
            return frac >= 0.25 && frac < 0.75;
        }
    }
    public int EmptyStars
    {
        get
        {
            int count = 5 - FullStars - (HasHalfStar ? 1 : 0);
            return count < 0 ? 0 : count;
        }
    }

    public IReadOnlyList<FontAwesomeIcon> StarIcons
    {
        get
        {
            var list = new List<FontAwesomeIcon>();
            for (int i = 0; i < FullStars && list.Count < 5; i++)
                list.Add(FontAwesomeIcon.Star);

            if (HasHalfStar && list.Count < 5)
                list.Add(FontAwesomeIcon.StarHalfFull); 

            while (list.Count < 5)
                list.Add(FontAwesomeIcon.StarOutline);

            return list;
        }
    }


    public string CurrentImagePath
        {
            get
            {
                if (Images == null || Images.Count == 0 || ImageIndex <= 0) return null;
                var idx = Math.Clamp(ImageIndex - 1, 0, Images.Count - 1);
                return Images[idx]?.Path;
            }
        }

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



            public double OverallRating => Math.Round((GuideKnowledge + GuideLanguage + TourInterest) / 3.0, 1);

            public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged(string propertyName)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));

        public static TourReviewDTO ReviewToDto(Domain.Models.TourReview r) => new TourReviewDTO
        {
            Id = r.Id,
            TourReservationId = r.TourReservationId,
            Comment = r.Comment,
            GuideKnowledge = r.GuideKnowledge,
            GuideLanguage = r.GuideLanguage,
            TourInterest = r.TourInterest,
            IsReported = r.IsReported,
            Images = r.Images?.Select(ImageToDto).ToList() ?? new List<ImageDTO>(),


        };
        private static ImageDTO ImageToDto(Domain.Models.Image i) => new ImageDTO { Id = i.Id, Path = i.Path };

    }
}
