using System.Collections.Generic;
using System.Linq;
using BookingApp.Domain.Models;

namespace BookingApp.Services.DTO
{
    public class ComplexTourRequestDTO
    {
        public int Id { get; set; }
        public List<TourRequestDTO> TourRequests { get; set; } = new();

        public ComplexTourRequestDTO() { }

        public ComplexTourRequestDTO(ComplexTourRequest m)
        {
            Id = m.Id;
            TourRequests = (m.TourRequests ?? new())
                .Select(tr => new TourRequestDTO(tr))
                .ToList();
        }

        public ComplexTourRequest ToDomain()
        {
            return new ComplexTourRequest
            {
                Id = Id,
                TourRequests = (TourRequests ?? new())
                    .Select(dto => dto.ToDomain())
                    .ToList()
            };
        }
    }
}
