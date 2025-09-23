using BookingApp.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookingApp.Domain.IRepositories
{
    public interface IForumRepository
    {
        List<Forum> GetAll();
        Forum GetById(int id);
        void Save(Forum forum);
        void Update(Forum forum);
    }
}
