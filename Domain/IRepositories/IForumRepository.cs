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
        List<Forum> GetAll();
        Forum GetById(int id);
        void Save(Forum forum);
        void Update(Forum forum);
        IEnumerable<Forum> Search(string? country, string? city);

    }
}
