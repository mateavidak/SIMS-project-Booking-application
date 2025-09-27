// ITourRequestRepository.cs (AŽURIRAN)
using System.Collections.Generic;
using BookingApp.Domain.Models;

namespace BookingApp.Domain.IRepositories
{
    public interface ITourRequestRepository
    {
        List<TourRequest> GetAll();
        TourRequest AddRequest(TourRequest request);
        TourRequest UpdateRequest(TourRequest request);
        void DeleteRequest(int requestId);
        List<TourRequest> GetByTourist(int touristId);
        void SaveAll(List<TourRequest> requests);

        // NOVE METODE KOJE SU POTREBNE ZA SERVIS:
        TourRequest Update(TourRequest request); // Potrebno za Accept metodu u servisu
        void MarkDeclined(int requestId); // Potrebno za Decline metodu u servisu
    }
}