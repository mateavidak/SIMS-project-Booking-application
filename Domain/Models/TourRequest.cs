using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using BookingApp.Repositories;
using BookingApp.Serializer;

namespace BookingApp.Domain.Models
{
    public class TourRequest : ISerializable
    {
        public int Id { get; set; }
        public string City { get; set; }
        public string Country { get; set; }
        public string Description { get; set; }
        public string Language { get; set; }
        public int NumberOfPeople { get; set; }
        public List<Tourists> PeopleInfo { get; set; } = new();
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public string Status { get; set; } = "na čekanju"; // default status
        public DateTime CreatedAt { get; set; } = DateTime.Now;


        public TourRequest() { }

        public TourRequest(string city, string country, string description, string language,
                           int numberOfPeople, List<Tourists> peopleInfo,
                           DateTime startDate, DateTime endDate, string status, DateTime createdAt)
        {
            City = city;
            Country = country;
            Description = description;
            Language = language;
            NumberOfPeople = numberOfPeople;
            PeopleInfo = peopleInfo;
            StartDate = startDate;
            EndDate = endDate;
            Status = status;
            CreatedAt = createdAt;
        }

        public string[] ToCSV()
        {
            string peopleIds = string.Join(",", PeopleInfo.Select(p => p.TouristId.ToString()));

            string[] values = {
                Id.ToString(),
                City,
                Country,
                Description,
                Language,
                NumberOfPeople.ToString(),
                StartDate.ToString("o"), // ISO 8601 format
                EndDate.ToString("o"),
                Status,
                CreatedAt.ToString("o"),
                peopleIds
            };
            return values;
        }

        public void FromCSV(string[] values)
        {
            Id = int.Parse(values[0]);
            City = values[1];
            Country = values[2];
            Description = values[3];
            Language = values[4];
            NumberOfPeople = int.Parse(values[5]);
            StartDate = DateTime.Parse(values[6]);
            EndDate = DateTime.Parse(values[7]);
            Status = values[8];
            CreatedAt = DateTime.Parse(values[9]);

            var touristRepo = new TouristRepository();
            PeopleInfo = values.Length > 10 && values[10].Length > 0
                ? touristRepo.GetAll().Where(t => values[10].Split(',').Select(int.Parse).Contains(t.TouristId)).ToList()
                : new List<Tourists>();
        }
    }
}
