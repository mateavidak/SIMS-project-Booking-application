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
        private readonly TourRequestRepository _tourRequestRepo;

        public ComplexTourRequestService()
        {
            _requestRepo = new ComplexTourRequestRepository();
            _tourRequestRepo = new TourRequestRepository();
        }

        public ObservableCollection<ComplexTourRequestDTO> GetAll()
        {
            var requests = _requestRepo.GetAll();
            return new ObservableCollection<ComplexTourRequestDTO>(
                requests.Select(r => new ComplexTourRequestDTO(r)));
        }

        public ObservableCollection<ComplexTourRequestDTO> GetByTourist(int touristId)
        {
            var requests = _requestRepo.GetByTourist(touristId);
            return new ObservableCollection<ComplexTourRequestDTO>(
                requests.Select(r => new ComplexTourRequestDTO(r)));
        }

        public ComplexTourRequestDTO GetById(int id)
        {
            var request = _requestRepo.GetById(id);
            return request != null ? new ComplexTourRequestDTO(request) : null;
        }

        public ComplexTourRequestDTO Create(ComplexTourRequestDTO requestDto)
        {
            try
            {
                Console.WriteLine("=== Creating Complex Tour Request ===");
                Console.WriteLine($"TouristId: {requestDto.TouristId}");
                Console.WriteLine($"Description: {requestDto.Description}");
                Console.WriteLine($"TourRequests count: {requestDto.TourRequests?.Count ?? 0}");

                if (requestDto.TourRequests == null || !requestDto.TourRequests.Any())
                {
                    throw new ArgumentException("Complex tour request must have at least one tour request part.");
                }

                var createdTourRequestIds = new List<int>();

                foreach (var tourRequestDto in requestDto.TourRequests)
                {
                    Console.WriteLine($"\n--- Processing tour request part ---");
                    Console.WriteLine($"Description: {tourRequestDto.Description}");
                    Console.WriteLine($"City: {tourRequestDto.City}");
                    Console.WriteLine($"Country: {tourRequestDto.Country}");
                    Console.WriteLine($"Language: {tourRequestDto.Language}");
                    Console.WriteLine($"NumberOfPeople: {tourRequestDto.NumberOfPeople}");
                    Console.WriteLine($"StartDate: {tourRequestDto.StartDate}");
                    Console.WriteLine($"EndDate: {tourRequestDto.EndDate}");

                    // Postavi obavezne vrednosti
                    tourRequestDto.TouristId = requestDto.TouristId;
                    tourRequestDto.Status = TourRequestStatus.Pending;
                    tourRequestDto.CreatedAt = DateTime.Now;

                    // Validacija
                    if (string.IsNullOrWhiteSpace(tourRequestDto.City))
                    {
                        throw new ArgumentException("City is required for all tour parts.");
                    }

                    if (string.IsNullOrWhiteSpace(tourRequestDto.Country))
                    {
                        throw new ArgumentException("Country is required for all tour parts.");
                    }

                    if (tourRequestDto.StartDate == default || tourRequestDto.StartDate == DateTime.MinValue)
                    {
                        throw new ArgumentException("Valid start date is required for all tour parts.");
                    }

                    if (tourRequestDto.EndDate == default || tourRequestDto.EndDate == DateTime.MinValue)
                    {
                        throw new ArgumentException("Valid end date is required for all tour parts.");
                    }

                    if (string.IsNullOrWhiteSpace(tourRequestDto.Language))
                    {
                        throw new ArgumentException("Language is required for all tour parts.");
                    }

                    if (tourRequestDto.NumberOfPeople <= 0)
                    {
                        throw new ArgumentException("Number of people must be greater than 0.");
                    }

                    // Konvertuj u domain model
                    var tourRequest = tourRequestDto.ToDomain();

                    if (tourRequest.Location == null)
                    {
                        throw new ArgumentException("Location could not be created for tour request.");
                    }

                    Console.WriteLine($"Domain model created - LocationId: {tourRequest.Location?.Id ?? 0}");

                    // Sačuvaj
                    var savedTourRequest = _tourRequestRepo.AddRequest(tourRequest);
                    createdTourRequestIds.Add(savedTourRequest.Id);

                    Console.WriteLine($"✓ Created tour request {savedTourRequest.Id}");
                }

                // Kreiraj complex request
                var complexRequest = new ComplexTourRequest
                {
                    TouristId = requestDto.TouristId,
                    Description = requestDto.Description ?? string.Empty,
                    Status = ComplexTourRequestStatus.Pending,
                    CreatedAt = DateTime.Now,
                    TourRequestIds = createdTourRequestIds
                };

                var savedComplexRequest = _requestRepo.Add(complexRequest);
                Console.WriteLine($"\n✓ Created complex tour request {savedComplexRequest.Id}");
                Console.WriteLine($"  - Contains {createdTourRequestIds.Count} tour requests");

                return GetById(savedComplexRequest.Id);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"\n=== ERROR in ComplexTourRequestService.Create ===");
                Console.WriteLine($"Message: {ex.Message}");
                Console.WriteLine($"Stack trace: {ex.StackTrace}");

                if (ex.InnerException != null)
                {
                    Console.WriteLine($"Inner exception: {ex.InnerException.Message}");
                }

                throw;
            }
        }

        public ComplexTourRequestDTO Update(ComplexTourRequestDTO requestDto)
        {
            try
            {
                var request = requestDto.ToDomain();
                var updatedRequest = _requestRepo.Update(request);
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
                    // Obriši sve povezane simple tour requests
                    foreach (var tourRequestId in request.TourRequestIds)
                    {
                        _tourRequestRepo.DeleteRequest(tourRequestId);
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

        // Ažurira status kompleksnog zahteva na osnovu statusa simple tour requests
        public void UpdateAllRequestStatuses()
        {
            var requests = _requestRepo.GetAll();

            foreach (var request in requests)
            {
                if (request.Status == ComplexTourRequestStatus.Pending && request.TourRequests.Any())
                {
                    var firstPart = request.TourRequests.OrderBy(tr => tr.StartDate).FirstOrDefault();

                    if (firstPart != null && DateTime.Now >= firstPart.StartDate.AddDays(-2))
                    {
                        bool allAccepted = request.TourRequests.All(tr => tr.Status == TourRequestStatus.Accepted);
                        bool someAccepted = request.TourRequests.Any(tr => tr.Status == TourRequestStatus.Accepted);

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
                            Console.WriteLine($"Updated complex request {request.Id} status to {newStatus}");
                        }
                    }
                }
            }
        }
    }
}