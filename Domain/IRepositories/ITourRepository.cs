using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BookingApp.Domain.Models;
using BookingApp.Serializer;

namespace BookingApp.Domain.IRepositories
{
    public interface ITourRepository
    {
        public List<Tour> GetAll();
        public Tour Save(Tour tour);

        public int NextId();


        public void Delete(Tour tour);

        public Tour Update(Tour tour);

        public List<Tour> GetByUser(User user);

        public void SaveAll(List<Tour> tours);

        public Tour? GetById(int id);
    }
}
