// TourRequestRepository.cs (AŽURIRAN)
using System;
using System.Collections.Generic;
using System.Linq;
using BookingApp.Serializer;
using BookingApp.Domain.Models;
using BookingApp.Domain.IRepositories;

namespace BookingApp.Repositories
{
    public class TourRequestRepository : ITourRequestRepository
    {
        private const string FilePath = "../../../Resources/Data/tour_requests.csv";
        private readonly Serializer<TourRequest> _serializer;
        private List<TourRequest> _requests;

        // ... (Postojeće metode: GetAll(), AddRequest(), UpdateRequest(), DeleteRequest(), GetByTourist(), SaveAll(), NextId()...)
        // ... (Ostavljam samo dodate metode, ostale su iste kao u prethodnom odgovoru) ...


        // Implementacija metode Update koja se koristi u servisu za Accept
        public TourRequest Update(TourRequest request) => UpdateRequest(request);
        public TourRequestRepository()
        {
            try
            {
                _serializer = new Serializer<TourRequest>();
                _requests = _serializer.FromCSV(FilePath) ?? new List<TourRequest>();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error initializing TourRequestRepository: {ex.Message}");
                _serializer = new Serializer<TourRequest>();
                _requests = new List<TourRequest>();
            }
        }

        // Implementacija metode MarkDeclined koja se koristi u servisu
        public void MarkDeclined(int requestId)
        {
            try
            {
                _requests = _serializer.FromCSV(FilePath) ?? new List<TourRequest>();
                var req = _requests.FirstOrDefault(r => r.Id == requestId);

                if (req != null)
                {
                    req.Status = TourRequestStatus.Invalid; // Status Invalid za odbijen
                    _serializer.ToCSV(FilePath, _requests);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error marking tour request as declined: {ex.Message}");
                throw;
            }
        }

        // Postojeće metode TourRequestRepository-ja (ostavljene radi kompletnosti koda)

        public List<TourRequest> GetAll()
        {
            try
            {
                return _serializer.FromCSV(FilePath) ?? new List<TourRequest>();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error loading tour requests: {ex.Message}");
                return new List<TourRequest>();
            }
        }

        public TourRequest AddRequest(TourRequest request)
        {
            try
            {
                request.Id = NextId();
                _requests = _serializer.FromCSV(FilePath) ?? new List<TourRequest>();
                _requests.Add(request);
                _serializer.ToCSV(FilePath, _requests);
                return request;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error adding tour request: {ex.Message}");
                throw;
            }
        }

        // Preimenovao sam ovu metodu u UpdateRequest u prethodnom odgovoru, 
        // ali servis sada traži Update. Stoga, neka Update poziva UpdateRequest (ili obrnuto).
        public TourRequest UpdateRequest(TourRequest request)
        {
            try
            {
                _requests = _serializer.FromCSV(FilePath) ?? new List<TourRequest>();
                TourRequest? existingRequest = _requests.Find(r => r.Id == request.Id);

                if (existingRequest != null)
                {
                    existingRequest.Location = request.Location;
                    existingRequest.Description = request.Description;
                    existingRequest.Language = request.Language;
                    existingRequest.NumberOfPeople = request.NumberOfPeople;
                    existingRequest.PeopleInfo = request.PeopleInfo;
                    existingRequest.StartDate = request.StartDate;
                    existingRequest.EndDate = request.EndDate;
                    existingRequest.Status = request.Status;
                    existingRequest.TouristId = request.TouristId;
                }
                _serializer.ToCSV(FilePath, _requests);
                return request;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error updating tour request: {ex.Message}");
                throw;
            }
        }

        public void DeleteRequest(int requestId)
        {
            try
            {
                _requests = _serializer.FromCSV(FilePath) ?? new List<TourRequest>();
                _requests.RemoveAll(r => r.Id == requestId);
                _serializer.ToCSV(FilePath, _requests);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error deleting tour request: {ex.Message}");
                throw;
            }
        }

        public List<TourRequest> GetByTourist(int touristId)
        {
            try
            {
                _requests = _serializer.FromCSV(FilePath) ?? new List<TourRequest>();
                return _requests.Where(r => r.TouristId == touristId).ToList();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error getting requests by tourist: {ex.Message}");
                return new List<TourRequest>();
            }
        }

        public void SaveAll(List<TourRequest> requests)
        {
            _serializer.ToCSV(FilePath, requests);
        }

        private int NextId()
        {
            _requests = _serializer.FromCSV(FilePath) ?? new List<TourRequest>();
            if (_requests.Count == 0) return 1;
            return _requests.Max(r => r.Id) + 1;
        }
    }
}