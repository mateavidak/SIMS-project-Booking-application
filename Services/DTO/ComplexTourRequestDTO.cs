using System;
using System.Collections.Generic;
using System.Linq;
using BookingApp.Domain.Models;

namespace BookingApp.Services.DTO
{
    public class ComplexTourRequestDTO
    {
        public int Id { get; set; }
        public int TouristId { get; set; }
        public string Description { get; set; }
        public ComplexTourRequestStatus Status { get; set; }
        public DateTime CreatedAt { get; set; }

        public List<TourRequestDTO> TourRequests { get; set; } = new();

        public string StatusText => Status.ToString();
        public string CreatedAtText => CreatedAt.ToString("dd.MM.yyyy");
        public int TotalParts => TourRequests?.Count ?? 0;
        public int AcceptedParts => TourRequests?.Count(r => r.Status == TourRequestStatus.Accepted) ?? 0;
        public string ProgressText => $"{AcceptedParts}/{TotalParts} parts accepted";

        public ComplexTourRequestDTO() { }

        public ComplexTourRequestDTO(ComplexTourRequest request)
        {
            Id = request.Id;
            TouristId = request.TouristId;
            Description = request.Description;
            Status = request.Status;
            CreatedAt = request.CreatedAt;

            TourRequests = request.TourRequests?.Select(tr => new TourRequestDTO(tr)).ToList()
                ?? new List<TourRequestDTO>();
        }

        public ComplexTourRequest ToDomain()
        {
            return new ComplexTourRequest
            {
                Id = Id,
                TouristId = TouristId,
                Description = Description,
                Status = Status,
                CreatedAt = CreatedAt,
                TourRequestIds = TourRequests?.Select(tr => tr.Id).ToList() ?? new List<int>(),
                TourRequests = TourRequests?.Select(tr => tr.ToDomain()).ToList() ?? new List<TourRequest>()
            };
        }
    }
}