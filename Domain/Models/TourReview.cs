using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BookingApp.Repositories;
using BookingApp.Serializer;

namespace BookingApp.Domain.Models
{
    public class TourReview : ISerializable
    {
        public int Id { get; set; }
        public int TourReservationId { get; set; }

        //public int TouristId { get; set; }
        public double GuideKnowledge { get; set; }
        public double GuideLanguage { get; set; }
        public double TourInterest { get; set; }
        public string Comment { get; set; }
        public List<Image> Images { get; set; }

        public List<int> ImageIds { get; set; } = new();

        public bool IsReported { get; set; }   
        public string[] ToCSV()
        {
            string images = string.Join(",", ImageIds);
            return new[] {
            Id.ToString(),
            TourReservationId.ToString(),
            GuideKnowledge.ToString(),
            GuideLanguage.ToString(),
            TourInterest.ToString(),
            Comment,
            images,
            IsReported.ToString()
            };
        }

        public void FromCSV(string[] values)
        {
            Id = int.Parse(values[0]);
            TourReservationId = int.Parse(values[1]);
            GuideKnowledge = int.Parse(values[2]);
            GuideLanguage = int.Parse(values[3]);
            TourInterest = int.Parse(values[4]);
            Comment = values[5];
            ImageIds = values[6].Split(',').Where(s => !string.IsNullOrWhiteSpace(s)).Select(int.Parse).ToList();
            IsReported = bool.Parse(values[7]);

            var imageRepo = new ImageRepository();
            Images = ImageIds
                .Select(id => imageRepo.GetById(id))
                .Where(img => img != null)
                .ToList();
        }
    }
}