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

        public TourRequestRepository()
        {
            _serializer = new Serializer<TourRequest>();
            _requests = _serializer.FromCSV(FilePath);
        }

        public List<TourRequest> GetAll()
        {
            return _serializer.FromCSV(FilePath);
        }

        public TourRequest AddRequest(TourRequest request)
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
            if (_requests.Count < 1)
            {
                return 1;
            }
            return _requests.Max(r => r.Id) + 1;
        }

        public void Delete(TourRequest request)
        {
            _requests = _serializer.FromCSV(FilePath);
            TourRequest founded = _requests.Find(r => r.Id == request.Id);
            _requests.Remove(founded);
            _serializer.ToCSV(FilePath, _requests);
        }

        public TourRequest Update(TourRequest request)
        {
            _requests = _serializer.FromCSV(FilePath);
            TourRequest current = _requests.Find(r => r.Id == request.Id);
            int index = _requests.IndexOf(current);
            _requests.Remove(current);
            _requests.Insert(index, request); 
            _serializer.ToCSV(FilePath, _requests);
            return request;
        }

        public TourRequest? GetById(int id)
        {
            _requests = _serializer.FromCSV(FilePath);
            return _requests.Find(r => r.Id == id);
        }

        public void SaveAll(List<TourRequest> requests)
        {
            _serializer.ToCSV(FilePath, requests);
        }

        public void UpdateStatuses()
        {
            _requests = _serializer.FromCSV(FilePath);
            foreach (var req in _requests)
            {
                if (req.Status == TourRequestStatus.Pending && DateTime.Now > req.StartDate.AddDays(-2))
                {
                    req.Status = TourRequestStatus.Invalid;
                }
            }
            _serializer.ToCSV(FilePath, _requests);
        }


        private void UpdateStatus(int id, TourRequestStatus newStatus)
        {
            _requests = _serializer.FromCSV(FilePath);
            var i = _requests.FindIndex(r => r.Id == id);
            if (i < 0) return;

            _requests[i].Status = newStatus;

            _serializer.ToCSV(FilePath, _requests);
        }


        public void MarkAccepted(int id)
        {
            UpdateStatus(id, TourRequestStatus.Accepted);
        }

        public void MarkDeclined(int id)
        {
            UpdateStatus(id, TourRequestStatus.Invalid);
        }


    }
}
