using System;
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
        public List<KeyPoint> KeyPoints { get; set; }
        public List<TourStartTime> TourStartTimes { get; set; }
        public double DurationHours { get; set; }
        public List<Image> Images { get; set; }

        public int GuideId { get; set; }

        public Tour()
        {
            TourStartTimes = new List<TourStartTime>();

            Name = string.Empty;
            Description = string.Empty;
            Language = string.Empty;
            KeyPoints = new List<KeyPoint>();
            Images = new List<Image>();
        }

        public Tour(string name, Location? location, string description, string language, int maxTourists, List<KeyPoint> keypoints, double durationHours, int guideId, List<TourStartTime> tourStartTimes, List<Image> images)
        {
            // Id = id;
            Name = name;
            Location = location;
            Description = description;
            Language = language;
            MaxTourists = maxTourists;
            KeyPoints = keypoints;
            DurationHours = durationHours;
            GuideId = guideId;
            TourStartTimes = tourStartTimes;
            Images = images;
        }

        public string[] ToCSV()
        {
            string tourStartTimeIds = string.Join(",",
                (TourStartTimes ?? new List<TourStartTime>())
                .Where(t => t != null)
                .Select(t => t.Id.ToString()));

            string keyPointsIds = string.Join(",",
                (KeyPoints ?? new List<KeyPoint>())
                .Where(k => k != null)
                .Select(k => k.Id.ToString()));

            string imagesIds = string.Join(",",
                (Images ?? new List<Image>())
                .Where(i => i != null)
                .Select(i => i.Id.ToString()));

            string[] values = {
            Id.ToString(),
            Name ?? string.Empty,
            Location?.Id.ToString() ?? string.Empty,
            Description ?? string.Empty,
            Language ?? string.Empty,
            MaxTourists.ToString(),
            DurationHours.ToString(),
            GuideId.ToString(),
            tourStartTimeIds,
            keyPointsIds,
            imagesIds
            };

            return values;
        }



        public void FromCSV(string[] values)
        {
            if (values == null || values.Length < 8)
                throw new ArgumentException("Invalid CSV for Tour");

            Id = ParseInt(values[0]);
            Name = values[1];
            Description = values[3];
            Language = values[4];
            MaxTourists = ParseInt(values[5]);
            DurationHours = ParseDouble(values[6]);
            GuideId = ParseInt(values[7]);

            var locRepo = new LocationRepository();
            Location = locRepo.GetById(ParseInt(values[2]));

            var stRepo = new TourStartTimeRepository();
            var kpRepo = new KeyPointRepository();
            var imgRepo = new ImageRepository();

            TourStartTimes = GetIds(values, 8).Select(stRepo.GetById).ToList();
            KeyPoints = GetIds(values, 9).Select(kpRepo.GetById).ToList();
            Images = GetIds(values, 10).Select(imgRepo.GetById).ToList();
        }

        private static IEnumerable<int> GetIds(string[] v, int idx)
        {
            if (v.Length <= idx || string.IsNullOrWhiteSpace(v[idx]))
                return Enumerable.Empty<int>();
            return v[idx].Split(',').Select(ParseInt);
        }

        private static int ParseInt(string s) => int.Parse(s);
        private static double ParseDouble(string s) => double.Parse(s);

    }
}