using BookingApp.Repositories;
using System.Collections.Generic;
using System.Linq;
using BookingApp.Serializer;
using BookingApp.Domain.Models;

namespace BookingApp.Domain.Models
{
    public class AccommodationRating : ISerializable
    {
        public int Id { get; set; }
        public Accommodation Accommodation { get; set; }
        public User Guest { get; set; }
        public int Cleanliness { get; set; }
        public int OwnerCorrectness { get; set; }
        public string Comment { get; set; }
        public List<string> ImagePaths { get; set; }

        public AccommodationRating()
        {
            ImagePaths = new List<string>();
        }

        public AccommodationRating(int id, Accommodation accommodation, User guest, int cleanliness, int ownerCorrectness, string comment, List<string> imagePaths)
        {
            Id = id;
            Accommodation = accommodation;
            Guest = guest;
            Cleanliness = cleanliness;
            OwnerCorrectness = ownerCorrectness;
            Comment = comment;
            ImagePaths = imagePaths ?? new List<string>();
        }

        public string[] ToCSV()
        {
            return new string[]
            {
            Id.ToString(),
            Accommodation.Id.ToString(),
            Guest.Id.ToString(),
            Cleanliness.ToString(),
            OwnerCorrectness.ToString(),
            Comment,
            string.Join("|", ImagePaths)
            };
        }

        public void FromCSV(string[] values)
        {
            Id = int.Parse(values[0]);
            Accommodation = new AccommodationRepository().GetById(int.Parse(values[1]));
            Guest = new UserRepository().GetById(int.Parse(values[2]));
            Cleanliness = int.Parse(values[3]);
            OwnerCorrectness = int.Parse(values[4]);
            Comment = values[5];
            ImagePaths = values[6].Split('|').ToList();
        }
    }
}