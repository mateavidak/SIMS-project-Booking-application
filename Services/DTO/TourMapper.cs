using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using BookingApp.Domain.Models;

namespace BookingApp.Services.DTO
{
    public static class TourMapper
    {
        public static void PopulateDto(TourDTO dto, Tour tour)
        {
            dto.Id = tour.Id;
            dto.TourName = tour.Name;
            dto.Description = tour.Description;
            dto.Language = tour.Language;
            dto.MaxTourists = tour.MaxTourists;
            dto.DurationHours = tour.DurationHours;
            dto.City = tour.Location?.City;
            dto.Country = tour.Location?.Country;
            dto.GuideId = tour.GuideId;

            dto.TourStartTimes = new ObservableCollection<TourStartTimeDTO>(
                (tour.TourStartTimes ?? new List<TourStartTime>()).Select(ToDto));

            dto.KeyPoints = new ObservableCollection<KeyPointDTO>(
                (tour.KeyPoints ?? new List<KeyPoint>()).Select(ToDto));

            dto.Images = new ObservableCollection<ImageDTO>(
                (tour.Images ?? new List<Image>()).Select(ToDto));
        }

        public static Tour ToEntity(TourDTO dto)
        {
            return new Tour
            {
                Id = dto.Id,
                Name = dto.TourName,
                Description = dto.Description,
                Language = dto.Language,
                MaxTourists = dto.MaxTourists,
                DurationHours = dto.DurationHours,
                GuideId = dto.GuideId,
                Location = new Location { City = dto.City, Country = dto.Country },
                TourStartTimes = (dto.TourStartTimes ?? new ObservableCollection<TourStartTimeDTO>()).Select(ToEntity).ToList(),
                KeyPoints = (dto.KeyPoints ?? new ObservableCollection<KeyPointDTO>()).Select(ToEntity).ToList(),
                Images = (dto.Images ?? new ObservableCollection<ImageDTO>()).Select(ToEntity).ToList()
            };
        }

        public static TourStartTimeDTO ToDto(TourStartTime e) => new TourStartTimeDTO
        {
            Id = e.Id,
            TourId = e.TourId,
            DateStart = e.DateStart,
            Started = e.Started,
            Finished = e.Finished,
            EmptySpots = e.EmptySpots
        };

        public static TourStartTime ToEntity(TourStartTimeDTO d) => new TourStartTime
        {
            Id = d.Id,
            TourId = d.TourId,
            DateStart = d.DateStart,
            Started = d.Started,
            Finished = d.Finished,
            EmptySpots = d.EmptySpots
        };

        public static KeyPointDTO ToDto(KeyPoint e) => new KeyPointDTO
        {
            Id = e.Id,
            TourId = e.TourId,
            Name = e.Name,
            Order = e.Order,
            IsVisited = e.IsVisited
        };

        public static KeyPoint ToEntity(KeyPointDTO d) => new KeyPoint
        {
            Id = d.Id,
            TourId = d.TourId,
            Name = d.Name,
            Order = d.Order,
            IsVisited = d.IsVisited
        };

        public static ImageDTO ToDto(Image e) => new ImageDTO { Id = e.Id, Path = e.Path };

        public static Image ToEntity(ImageDTO d) => new Image { Id = d.Id, Path = d.Path };
    }
}
