using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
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

        public double GuideKnowledge { get; set; }
        public double GuideLanguage { get; set; }
        public double TourInterest { get; set; }
        public bool IsValid { get; set; }

        private List<ImageDTO> _images = new();
        private int _imageIndex = 1;
        private bool _isReported;

        public List<ImageDTO> Images
        {
            get => _images;
            set
            {
                _images = value ?? new List<ImageDTO>();
                _imageIndex = _images.Count == 0 ? 0 : Math.Clamp(_imageIndex, 1, _images.Count);
                NotifyImageProperties();
            }
        }

        public int ImagesCount => Images?.Count ?? 0;

        public int ImageIndex
        {
            get => _imageIndex;
            set
            {
                int count = Images?.Count ?? 0;
                int newVal = count == 0 ? 0 : Math.Clamp(value, 1, count);
                if (_imageIndex != newVal)
                {
                    _imageIndex = newVal;
                    OnPropertyChanged(nameof(ImageIndex));
                    OnPropertyChanged(nameof(CurrentImagePath));
                }
            }
        }

        public string CurrentImagePath
        {
            get
            {
                if (Images == null || Images.Count == 0 || ImageIndex <= 0) return null;
                return Images[Math.Clamp(ImageIndex - 1, 0, Images.Count - 1)]?.Path;
            }
        }

        public double Rating => Math.Round((GuideKnowledge + GuideLanguage + TourInterest) / 3.0, 1);
        public double RoundedRating => Math.Round(Rating * 2, MidpointRounding.AwayFromZero) / 2.0;

        public StarRatingDTO Stars => new(Rating);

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

        public static TourReviewDTO ReviewToDto(TourReview r) => new TourReviewDTO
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

        private static ImageDTO ImageToDto(Image i) => new() { Id = i.Id, Path = i.Path };

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged(string propertyName)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));

        private void NotifyImageProperties()
        {
            OnPropertyChanged(nameof(Images));
            OnPropertyChanged(nameof(ImagesCount));
            OnPropertyChanged(nameof(CurrentImagePath));
        }
    }

    public class StarRatingDTO
    {
        public int FullStars { get; }
        public bool HasHalfStar { get; }
        public int EmptyStars { get; }
        public IReadOnlyList<FontAwesomeIcon> StarIcons { get; }

        public StarRatingDTO(double rating)
        {
            FullStars = (int)Math.Floor(rating);
            var frac = rating - Math.Floor(rating);
            HasHalfStar = frac >= 0.25 && frac < 0.75;
            EmptyStars = Math.Max(0, 5 - FullStars - (HasHalfStar ? 1 : 0));
            StarIcons = BuildIcons();
        }

        private IReadOnlyList<FontAwesomeIcon> BuildIcons()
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
}
