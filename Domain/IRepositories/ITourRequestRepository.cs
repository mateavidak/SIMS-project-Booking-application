using System.Collections.Generic;
using BookingApp.Domain.Models;
using BookingApp.Serializer;

namespace BookingApp.Domain.IRepositories
{
    public interface ITourRequestRepository
    {
        List<TourRequest> GetAll();
        TourRequest AddRequest(TourRequest request);   
        int NextId();
        void Delete(TourRequest request);
        TourRequest Update(TourRequest request);
        TourRequest? GetById(int id);
        void SaveAll(List<TourRequest> requests);
        void UpdateStatuses();

        public void MarkAccepted(int id);
        public void MarkDeclined(int id);
    }
}
