using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BookingApp.Domain.Models;

namespace BookingApp.Domain.IRepositories
{
    public interface IForumRepository
    {
        IEnumerable<Forum> Search(string? country, string? city);
        Forum? GetById(int id);
        Forum Save(Forum forum);
        void Update(Forum forum);
        IEnumerable<Forum> GetAll();
    }
}
