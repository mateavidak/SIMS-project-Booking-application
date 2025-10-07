// IComplexTourRequestRepository.cs
using System.Collections.Generic;
using BookingApp.Domain.Models;

namespace BookingApp.Domain.IRepositories
{
    public interface IComplexTourRequestRepository
    {
        List<ComplexTourRequest> GetAll();
        ComplexTourRequest Add(ComplexTourRequest request);
        ComplexTourRequest Update(ComplexTourRequest request);
        ComplexTourRequest? GetById(int id);
        List<ComplexTourRequest> GetByTourist(int touristId);
        void SaveAll(List<ComplexTourRequest> requests);
    }
}