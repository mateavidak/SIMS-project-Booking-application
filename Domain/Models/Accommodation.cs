using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BookingApp.Repositories;
using BookingApp.Serializer;

namespace BookingApp.Domain.Models
{
    public enum AccommodationType
    {
        Apartment,
        House,
        Cottage
    }
    public class Accommodation : ISerializable
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public Location Location { get; set; }
        public int LocationId { get; set; }
        public AccommodationType Type { get; set; }
        public int MaxGuests { get; set; }
        public int MinReservationDays { get; set; }
        public int CancellationDeadlineDays { get; set; }
        public List<Image> Images { get; set; } = new List<Image>();
        public int OwnerId { get; set; }

        public Accommodation()
        {
            Name = string.Empty;
            Location = new Location();
            Type = AccommodationType.Apartment;
            MaxGuests = 0;
            MinReservationDays = 0;
            CancellationDeadlineDays = 0;
            Images = new List<Image>();
        }
        public Accommodation(string name, int locationId, AccommodationType type,
                            int maxGuests, int minReservationDays, int cancellationDeadlineDays, int ownerId, List<Image> images)
        {
            Name = name;
            LocationId = locationId;
            Type = type;
            MaxGuests = maxGuests;
            MinReservationDays = minReservationDays;
            CancellationDeadlineDays = cancellationDeadlineDays;
            OwnerId = ownerId;
            Images = images;

        }
        public string[] ToCSV()
        {
            string[] csvValues = {
                Id.ToString(),
                Name,
                LocationId.ToString(),
                Type.ToString(),
                MaxGuests.ToString(),
                MinReservationDays.ToString(),
                CancellationDeadlineDays.ToString(),
                OwnerId.ToString(),
                string.Join('|', Images.Select(i => i.Id))
            };

            return csvValues;
        }
        public void FromCSV(string[] values)
        {
            Id = Convert.ToInt32(values[0]);
            Name = values[1];
            LocationId = Convert.ToInt32(values[2]);
            Type = (AccommodationType)Enum.Parse(typeof(AccommodationType), values[3]);
            MaxGuests = Convert.ToInt32(values[4]);
            MinReservationDays = Convert.ToInt32(values[5]);
            CancellationDeadlineDays = Convert.ToInt32(values[6]);
            OwnerId = Convert.ToInt32(values[7]);

            LocationRepository locationRepository = new LocationRepository();
            Location = locationRepository.GetById(LocationId);

            var imageRepo = new ImageRepository();
            Images = values.Length > 8 && values[8].Length > 0
                     ? imageRepo.GetByIds(values[8].Split('|').Select(int.Parse))
                     : new List<Image>();
        }

    }
}
