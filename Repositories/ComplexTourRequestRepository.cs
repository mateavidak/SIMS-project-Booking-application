// ComplexTourRequestRepository.cs - FIXED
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
        private List<ComplexTourRequest> _requests;

        public ComplexTourRequestRepository()
        {
            _serializer = new Serializer<ComplexTourRequest>();
            _requests = _serializer.FromCSV(FilePath) ?? new List<ComplexTourRequest>();
        }

        public List<ComplexTourRequest> GetAll()
        {
            return _serializer.FromCSV(FilePath) ?? new List<ComplexTourRequest>();
        }

        public List<ComplexTourRequest> GetByTourist(int touristId)
        {
            _requests = _serializer.FromCSV(FilePath) ?? new List<ComplexTourRequest>();
            return _requests.Where(r => r.TouristId == touristId).ToList();
        }

        public ComplexTourRequest? GetById(int id)
        {
            _requests = _serializer.FromCSV(FilePath) ?? new List<ComplexTourRequest>();
            return _requests.Find(r => r.Id == id);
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
                existingRequest.City = request.City;            // Koristite City umesto Location
                existingRequest.Country = request.Country;      // Koristite Country umesto Location
                existingRequest.Language = request.Language;
                existingRequest.NumberOfPeople = request.NumberOfPeople;
                existingRequest.StartDate = request.StartDate;
                existingRequest.EndDate = request.EndDate;
                existingRequest.CreatedAt = request.CreatedAt;
                existingRequest.TourParts = request.TourParts;
            }

            _serializer.ToCSV(FilePath, _requests);
            return request;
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

        private int NextId()
        {
            _requests = _serializer.FromCSV(FilePath) ?? new List<ComplexTourRequest>();
            if (_requests.Count == 0) return 1;
            return _requests.Max(r => r.Id) + 1;
        }
    }
}
