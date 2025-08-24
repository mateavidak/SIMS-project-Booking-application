using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BookingApp.Domain.IRepositories;
using BookingApp.Domain.Models;
using BookingApp.Repositories;

namespace BookingApp.Services
{
    public class TouristService
    {
        private readonly ITouristRepository _touristRepository;


        public TouristService(ITouristRepository touristRepository)
        {
            _touristRepository = touristRepository;

        }
        public List<Tourists> GetAll()
        {
            return _touristRepository.GetAll();
        }

        public Tourists Update(Tourists tourists)
        {
            return _touristRepository.Update(tourists);
        }
    }
}
