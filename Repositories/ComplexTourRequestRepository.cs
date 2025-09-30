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
            _requests = _serializer.FromCSV(FilePath);
        }

        public List<ComplexTourRequest> GetAll()
        {
            return _serializer.FromCSV(FilePath);
        }

        public ComplexTourRequest Add(ComplexTourRequest request)
        {
            request.Id = NextId();
            _requests = _serializer.FromCSV(FilePath);
            _requests.Add(request);
            _serializer.ToCSV(FilePath, _requests);
            return request;
        }

        public int NextId()
        {
            _requests = _serializer.FromCSV(FilePath);
            if (_requests.Count < 1) return 1;
            return _requests.Max(r => r.Id) + 1;
        }

        public void Delete(ComplexTourRequest request)
        {
            _requests = _serializer.FromCSV(FilePath);
            var found = _requests.Find(r => r.Id == request.Id);
            if (found != null)
            {
                _requests.Remove(found);
                _serializer.ToCSV(FilePath, _requests);
            }
        }

        public ComplexTourRequest Update(ComplexTourRequest request)
        {
            _requests = _serializer.FromCSV(FilePath);
            var current = _requests.Find(r => r.Id == request.Id);
            if (current == null) return request;
            int index = _requests.IndexOf(current);
            _requests.RemoveAt(index);
            _requests.Insert(index, request);
            _serializer.ToCSV(FilePath, _requests);
            return request;
        }

        public ComplexTourRequest? GetById(int id)
        {
            _requests = _serializer.FromCSV(FilePath);
            return _requests.Find(r => r.Id == id);
        }

        public void SaveAll(List<ComplexTourRequest> requests)
        {
            _serializer.ToCSV(FilePath, requests);
        }
    }
}
