using System.Collections.Generic;
using BookingApp.Domain.Models;

namespace BookingApp.Domain.IRepositories
{
    public interface IComplexTourRequestRepository
    {
        List<ComplexTourRequest> GetAll();
        ComplexTourRequest Add(ComplexTourRequest request);
        int NextId();
        void Delete(ComplexTourRequest request);
        ComplexTourRequest Update(ComplexTourRequest request);
        ComplexTourRequest? GetById(int id);
        void SaveAll(List<ComplexTourRequest> requests);
    }
}
