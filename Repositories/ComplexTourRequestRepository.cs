using System;
using System.Collections.Generic;
using System.Linq;
using BookingApp.Serializer;
using BookingApp.Domain.Models;
using BookingApp.Domain.IRepositories;

namespace BookingApp.Repositories
{
    public class ComplexTourRequestRepository : IComplexTourRequestRepository
    {
        private const string FilePath = "../../../Resources/Data/complex_tour_requests.csv";
        private readonly Serializer<ComplexTourRequest> _serializer;
        private readonly TourRequestRepository _tourRequestRepo;
        private List<ComplexTourRequest> _requests;

        public ComplexTourRequestRepository()
        {
            _serializer = new Serializer<ComplexTourRequest>();
            _tourRequestRepo = new TourRequestRepository();
            _requests = _serializer.FromCSV(FilePath) ?? new List<ComplexTourRequest>();
        }

        private void LoadTourRequests(ComplexTourRequest request)
        {
            if (request == null || request.TourRequestIds == null || !request.TourRequestIds.Any())
            {
                request.TourRequests = new List<TourRequest>();
                return;
            }

            var allTourRequests = _tourRequestRepo.GetAll();
            request.TourRequests = allTourRequests
                .Where(tr => request.TourRequestIds.Contains(tr.Id))
                .ToList();

            Console.WriteLine($"Loaded {request.TourRequests.Count} tour requests for complex request {request.Id}");
        }

        public List<ComplexTourRequest> GetAll()
        {
            var requests = _serializer.FromCSV(FilePath) ?? new List<ComplexTourRequest>();
            foreach (var req in requests)
            {
                LoadTourRequests(req);
            }
            return requests;
        }

        public List<ComplexTourRequest> GetByTourist(int touristId)
        {
            var allRequests = GetAll();
            return allRequests.Where(r => r.TouristId == touristId).ToList();
        }

        public ComplexTourRequest? GetById(int id)
        {
            var requests = GetAll();
            return requests.FirstOrDefault(r => r.Id == id);
        }

        public ComplexTourRequest Add(ComplexTourRequest request)
        {
            request.Id = NextId();
            _requests = _serializer.FromCSV(FilePath) ?? new List<ComplexTourRequest>();
            _requests.Add(request);
            _serializer.ToCSV(FilePath, _requests);
            return request;
        }

        public ComplexTourRequest Update(ComplexTourRequest request)
        {
            _requests = _serializer.FromCSV(FilePath) ?? new List<ComplexTourRequest>();
            ComplexTourRequest? existingRequest = _requests.Find(r => r.Id == request.Id);

            if (existingRequest != null)
            {
                existingRequest.TouristId = request.TouristId;
                existingRequest.Status = request.Status;
                existingRequest.Description = request.Description;
                existingRequest.CreatedAt = request.CreatedAt;
                existingRequest.TourRequestIds = request.TourRequestIds;
            }

            _serializer.ToCSV(FilePath, _requests);

            var updated = GetById(request.Id);
            return updated ?? request;
        }

        public void Delete(ComplexTourRequest request)
        {
            _requests = _serializer.FromCSV(FilePath) ?? new List<ComplexTourRequest>();
            _requests.RemoveAll(r => r.Id == request.Id);
            _serializer.ToCSV(FilePath, _requests);
        }

        public void SaveAll(List<ComplexTourRequest> requests)
        {
            _serializer.ToCSV(FilePath, requests);
        }

        public int NextId()
        {
            _requests = _serializer.FromCSV(FilePath) ?? new List<ComplexTourRequest>();
            if (_requests.Count == 0) return 1;
            return _requests.Max(r => r.Id) + 1;
        }
    }
}