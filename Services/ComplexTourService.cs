using System.Collections.Generic;
using System.Linq;
using BookingApp.Domain.IRepositories;
using BookingApp.Services.DTO;

namespace BookingApp.Services
{
    public sealed class ComplexTourService
    {
        private readonly IComplexTourRequestRepository _repo;

        public ComplexTourService()
            : this(Injector.Injector.CreateInstance<IComplexTourRequestRepository>()) { }

        public ComplexTourService(IComplexTourRequestRepository repo)
        {
            _repo = repo;
        }

        public List<ComplexTourRequestDTO> GetAll()
            => (_repo.GetAll() ?? new())
               .Select(m => new ComplexTourRequestDTO(m))
               .ToList();

        public ComplexTourRequestDTO? GetById(int id)
        {
            var m = _repo.GetById(id);
            return m == null ? null : new ComplexTourRequestDTO(m);
        }
    }
}
