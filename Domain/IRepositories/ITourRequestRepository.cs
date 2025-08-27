using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using BookingApp.Domain.Models;

namespace BookingApp.Domain.IRepositories
{
    public interface ITourRequestRepository
    {

        List<TourRequest> GetAll();
        List<TourRequest> GetRequestsForUser(int touristId);
        void Add(TourRequest request);
        void Delete(TourRequest request);
        void Save();

    }
}
