// ComplexTourRequestService.cs - ISPRAVLJENA VERZIJA
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using BookingApp.Domain.Models;
using BookingApp.Services.DTO;
using BookingApp.Repositories;

namespace BookingApp.Services
{
    public class ComplexTourRequestService
    {
        private readonly ComplexTourRequestRepository _requestRepo;
        private readonly ComplexTourPartRepository _partRepo;

        public ComplexTourRequestService()
        {
            _requestRepo = new ComplexTourRequestRepository();
            _partRepo = new ComplexTourPartRepository();
        }

        // NOVA METODA: Učitaj delove i osiguraj da imaju Location objekte
        private void LoadPartsWithLocations(ComplexTourRequest request)
        {
            if (request != null)
            {
                request.TourParts = _partRepo.GetByComplexRequest(request.Id);

                // KLJUČNA IZMENA: Osiguraj da svaki deo ima Location objekat
                foreach (var part in request.TourParts)
                {
                    if (part.Location == null &&
                        !string.IsNullOrEmpty(part.City) &&
                        !string.IsNullOrEmpty(part.Country))
                    {
                        // Stvori Location objekat na osnovu City i Country
                        part.Location = new Location
                        {
                            City = part.City,
                            Country = part.Country,
                            Id = 0 // Temp ID jer nema pravu lokaciju iz baze
                        };
                    }

                    // DEBUG ispis
                    Console.WriteLine($"Part {part.Id}: City='{part.City}', Country='{part.Country}', Location={(part.Location != null ? $"'{part.Location.City}, {part.Location.Country}'" : "NULL")}");
                }
            }
        }

        public ObservableCollection<ComplexTourRequestDTO> GetAll()
        {
            var requests = _requestRepo.GetAll();
            // Učitaj delove sa lokacijama
            foreach (var r in requests)
            {
                LoadPartsWithLocations(r);
            }
            return new ObservableCollection<ComplexTourRequestDTO>(
                requests.Select(r => new ComplexTourRequestDTO(r)));
        }

        public ObservableCollection<ComplexTourRequestDTO> GetByTourist(int touristId)
        {
            var requests = _requestRepo.GetByTourist(touristId);
            // Učitaj delove sa lokacijama
            foreach (var r in requests)
            {
                LoadPartsWithLocations(r);
            }
            return new ObservableCollection<ComplexTourRequestDTO>(
                requests.Select(r => new ComplexTourRequestDTO(r)));
        }

        public ComplexTourRequestDTO GetById(int id)
        {
            var request = _requestRepo.GetById(id);
            if (request != null)
            {
                // Učitaj delove sa lokacijama
                LoadPartsWithLocations(request);
            }
            return request != null ? new ComplexTourRequestDTO(request) : null;
        }

        public ComplexTourRequestDTO Create(ComplexTourRequestDTO requestDto)
        {
            try
            {
                var request = requestDto.ToDomain();
                var savedRequest = _requestRepo.Add(request);

                foreach (var partDto in requestDto.TourParts)
                {
                    partDto.ComplexTourRequestId = savedRequest.Id;
                    var part = partDto.ToDomain();
                    _partRepo.Add(part);
                }

                return GetById(savedRequest.Id);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error creating complex tour request: {ex.Message}");
                throw;
            }
        }

        public ComplexTourRequestDTO Update(ComplexTourRequestDTO requestDto)
        {
            try
            {
                var request = requestDto.ToDomain();
                var updatedRequest = _requestRepo.Update(request);

                // Učitaj delove sa lokacijama
                LoadPartsWithLocations(updatedRequest);

                return new ComplexTourRequestDTO(updatedRequest);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error updating complex tour request: {ex.Message}");
                throw;
            }
        }

        public void Delete(int requestId)
        {
            try
            {
                var request = _requestRepo.GetById(requestId);
                if (request != null)
                {
                    var parts = _partRepo.GetByComplexRequest(requestId);
                    foreach (var part in parts)
                    {
                        _partRepo.Delete(part);
                    }
                    _requestRepo.Delete(request);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error deleting complex tour request: {ex.Message}");
                throw;
            }
        }

        public void UpdateAllRequestStatuses()
        {
            var requests = _requestRepo.GetAll();

            foreach (var request in requests)
            {
                if (request.Status == ComplexTourRequestStatus.Pending)
                {
                    // Učitaj delove sa lokacijama
                    LoadPartsWithLocations(request);

                    if (request.TourParts.Any())
                    {
                        var firstPart = request.TourParts.OrderBy(p => p.StartDate).First();

                        if (DateTime.Now >= firstPart.StartDate.AddDays(-2))
                        {
                            bool allAccepted = request.TourParts.All(p => p.Status == ComplexTourRequestStatus.Accepted);
                            bool someAccepted = request.TourParts.Any(p => p.Status == ComplexTourRequestStatus.Accepted);

                            ComplexTourRequestStatus newStatus = ComplexTourRequestStatus.Invalid;

                            if (allAccepted)
                            {
                                newStatus = ComplexTourRequestStatus.Accepted;
                            }
                            else if (someAccepted)
                            {
                                newStatus = ComplexTourRequestStatus.PartiallyAccepted;
                            }

                            if (request.Status != newStatus)
                            {
                                request.Status = newStatus;
                                _requestRepo.Update(request);
                            }
                        }
                    }
                }
            }
        }
    }
}