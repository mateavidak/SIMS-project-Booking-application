using System.Collections.Generic;
using BookingApp.Domain.Models;

namespace BookingApp.Domain.IRepositories
{
    public interface IComplexTourRequestRepository
    {
        List<ComplexTourRequest> GetAll();
        List<ComplexTourRequest> GetByTourist(int touristId);
        ComplexTourRequest? GetById(int id);
        ComplexTourRequest Add(ComplexTourRequest request);
        ComplexTourRequest Update(ComplexTourRequest request);
        void Delete(ComplexTourRequest request);
        void SaveAll(List<ComplexTourRequest> requests);
        int NextId();
    }
}