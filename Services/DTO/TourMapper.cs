using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BookingApp.Domain.Models;

namespace BookingApp.Services.DTO
{
    public class TourMapper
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

            dto.TourStartTimes = new ObservableCollection<TourStartTime>(tour.TourStartTimes);
            dto.KeyPoints = new ObservableCollection<KeyPoint>(tour.Keypoints);
            dto.Images = new ObservableCollection<Image>(tour.Images);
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
                TourStartTimes = new List<TourStartTime>(dto.TourStartTimes),
                Keypoints = new List<KeyPoint>(dto.KeyPoints),
                Images = new List<Image>(dto.Images)
            };
        }
    }
}
