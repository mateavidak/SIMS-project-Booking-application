using BookingApp.Domain.Models;
using System.Collections.Generic;

namespace BookingApp.Domain.IRepositories
{
    public interface IKeyPointRepository
    {
        List<KeyPoint> GetAll();
        KeyPoint GetById(int id);
        KeyPoint Save(KeyPoint keyPoint);
        KeyPoint Update(KeyPoint keyPoint);
        void Delete(KeyPoint keyPoint);
        List<KeyPoint> GetByIds(IEnumerable<int> ids);
        int NextId();
    }
}