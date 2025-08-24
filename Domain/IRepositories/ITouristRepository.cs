using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BookingApp.Domain.Models;
using BookingApp.Repositories;

namespace BookingApp.Domain.IRepositories
{
    public interface ITouristRepository
    {
        public List<Tourists> GetAll();

        public Tourists Update(Tourists tourists);

    }
}
