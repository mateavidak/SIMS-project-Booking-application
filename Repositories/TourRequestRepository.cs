using BookingApp.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace BookingApp.Repositories
{
    public static class TourRequestRepository
    {
        private static List<TourRequest> _requests = new();

        public static List<TourRequest> GetRequestsForCurrentUser()
        {
            // Za sada vraća sve zahteve
            return _requests;
        }

        public static void AddRequest(TourRequest request)
        {
            request.Id = _requests.Count + 1;
            _requests.Add(request);
        }

        public static void UpdateStatuses()
        {
            foreach (var req in _requests)
            {
                if (req.Status == "na čekanju" && DateTime.Now > req.StartDate.AddDays(-2))
                {
                    req.Status = "nevažeći";
                }
            }
        }
    }
}
