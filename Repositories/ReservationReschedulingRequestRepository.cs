using BookingApp.Domain.Models;
using BookingApp.Serializer;
using System.Collections.Generic;
using System.Linq;
using BookingApp.Domain.IRepositories;

namespace BookingApp.Repositories
{
    public class ReservationReschedulingRequestRepository : IReservationReschedulingRequestRepository
    {
        private const string FilePath = "../../../Resources/Data/reservationReschedulingRequests.csv";
        private readonly Serializer<ReservationReschedulingRequest> _serializer = new();
        private List<ReservationReschedulingRequest> _requests;

        public ReservationReschedulingRequestRepository()
        {
            _requests = _serializer.FromCSV(FilePath);
        }

        private int NextId() => _requests.Count == 0 ? 1 : _requests.Max(r => r.Id) + 1;

        public ReservationReschedulingRequest Save(ReservationReschedulingRequest request)
        {
            request.Id = NextId();
            _requests.Add(request);
            _serializer.ToCSV(FilePath, _requests);
            return request;
        }

        public List<ReservationReschedulingRequest> GetByReservation(int reservationId)
        {
            _requests = _serializer.FromCSV(FilePath);
            return _requests.Where(r => r.ReservationId == reservationId).ToList();
        }

        public List<ReservationReschedulingRequest> GetAll()
        {
            return _serializer.FromCSV(FilePath);
        }

        public void Update(ReservationReschedulingRequest request)
        {
            _requests = _serializer.FromCSV(FilePath);
            var index = _requests.FindIndex(r => r.Id == request.Id);
            if (index != -1)
            {
                _requests[index] = request;
                _serializer.ToCSV(FilePath, _requests);
            }
        }
        public ReservationReschedulingRequest GetById(int id)
        {
            return _requests.FirstOrDefault(r => r.Id == id);
        }

    }
}
