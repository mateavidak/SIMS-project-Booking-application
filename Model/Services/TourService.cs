using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static BookingApp.DTO.TourSearchDTO;
using BookingApp.Model;
using BookingApp.DTO;

namespace BookingApp.Model.Services
{
    public class TourService
    {
        private List<Tour> _tours;

        public TourService(List<Tour> tours)
        {
            _tours = tours;
        }

        public List<Tour> SearchTours(TourSearchParameters parameters)
        { 
            return _tours.Where(t =>
            (parameters.City == null || t.Location.City.ToLower().Contains(parameters.City.ToLower())) &&
            (parameters.Country == null || t.Location.Country.ToLower().Contains(parameters.Country.ToLower())) &&
            (!parameters.DurationHours.HasValue || t.DurationHours == parameters.DurationHours.Value) &&
            (string.IsNullOrEmpty(parameters.Language) || t.Language.ToLower() == parameters.Language.ToLower()) &&
            (!parameters.NumberOfPeople.HasValue || parameters.NumberOfPeople.Value <= t.MaxTourists)
            ).ToList();
        }
        
    }
}
