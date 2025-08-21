using BookingApp.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookingApp.Domain.IRepositories
{
    public interface IUserRepository
    {
        User GetByUsername(string username);
        int NextId();
        void Add(User newUser);
        User? GetById(int id);
    }
}
