// IComplexTourPartRepository.cs
using System.Collections.Generic;
using BookingApp.Domain.Models;

namespace BookingApp.Domain.IRepositories
{
    public interface IComplexTourPartRepository
    {
        List<ComplexTourPart> GetAll();
        List<ComplexTourPart> GetByComplexRequest(int complexRequestId);
        ComplexTourPart Add(ComplexTourPart part);
        ComplexTourPart Update(ComplexTourPart part);
        void SaveAll(List<ComplexTourPart> parts);
    }
}