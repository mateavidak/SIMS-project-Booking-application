using System.Collections.Generic;
using System.Linq;
using BookingApp.Repositories;
using BookingApp.Serializer;
namespace BookingApp.Domain.Models
{
    public class Tour : ISerializable
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public Location? Location { get; set; }

        public string Description { get; set; }
        public string Language { get; set; }
        public int MaxTourists { get; set; }
        public List<KeyPoint> Keypoints { get; set; }
        public List<TourStartTime> TourStartTimes { get; set; }
        public double DurationHours { get; set; }
        public List<Image>Images { get; set; }

        public int GuideId { get; set; }

        public int ReservedSpots { get; set; } = 0;

        public int FreeSpots => MaxTourists - ReservedSpots;
/*
        public int FreeSpots
        {
            get { return MaxTourists - ReservedSpots; }
        }*/
        public Tour()
        {
            TourStartTimes = new List<TourStartTime>();

            Name = string.Empty;
            Description = string.Empty;
            Language = string.Empty;
            Keypoints = new List<KeyPoint>();
            Images = new List<Image>();
        }

        public Tour(string name, Location? location, string description, string language, int maxTourists, List<KeyPoint> keypoints, double durationHours, int guideId,List<TourStartTime> tourStartTimes, List<Image>images)
        {
           // Id = id;
            Name = name;
            Location = location;
            Description = description;
            Language = language;
            MaxTourists = maxTourists;
            Keypoints = keypoints;
            DurationHours = durationHours;
            GuideId = guideId;
            TourStartTimes = tourStartTimes;
            Images = images;
        }

        public string[] ToCSV()
        {
            string tourStartTimeIds = string.Join(",", TourStartTimes.Select(t => t.Id.ToString()));
            string keyPointsIds = string.Join(",", Keypoints.Select(k => k.Id.ToString()));
            string imagesIds = string.Join(",", Images.Select(k => k.Id.ToString()));
            ReservedSpots.ToString();

            string[] values = { Id.ToString(), Name, Location?.Id.ToString() ?? "", Description, Language, MaxTourists.ToString(), DurationHours.ToString(), GuideId.ToString(), tourStartTimeIds, keyPointsIds, imagesIds, ReservedSpots.ToString() };

            return values;
        }

        public void FromCSV(string[] values)
        {
            Id = int.Parse(values[0]);
            Name = values[1];
            int locationId = int.Parse(values[2]);
            LocationRepository locationRepo = new LocationRepository();
            Location = locationRepo.GetById(locationId);
            Description = values[3];
            Language = values[4];
            MaxTourists = int.Parse(values[5]);
            DurationHours = double.Parse(values[6]);
            GuideId = int.Parse(values[7]);



            var tourRepo = new TourStartTimeRepository();
            TourStartTimes = values.Length > 8 && values[8].Length > 0
                     ? tourRepo.GetByIds(values[8].Split(',').Select(int.Parse))
                     : new List<TourStartTime>();

            var keypointRepo = new KeyPointRepository();
            Keypoints = values.Length > 9 && values[9].Length > 0
                     ? keypointRepo.GetByIds(values[9].Split(',').Select(int.Parse))
                     : new List<KeyPoint>();
            var imagesRepo = new ImageRepository();
            Images = values.Length > 10 && values[10].Length > 0
                     ? imagesRepo.GetByIds(values[10].Split(',').Select(int.Parse))
                     : new List<Image>();

            if (values.Length > 11)
                ReservedSpots = int.Parse(values[11]);
            else
                ReservedSpots = 0;

        }
    }
}
