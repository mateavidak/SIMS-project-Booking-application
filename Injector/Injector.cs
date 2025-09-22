using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BookingApp.Domain.IRepositories;
using BookingApp.Repositories;

namespace BookingApp.Injector
{
    public class Injector
    {
        private static Dictionary<Type, object> _implementations = new Dictionary<Type, object>
  {
    { typeof(IUserRepository), new UserRepository() },
    { typeof(ITourRepository), new TourRepository() },
    { typeof(ITourReservationRepository), new TourReservationRepository() },
    { typeof(ITourReviewRepository), new TourReviewRepository() },
    { typeof(ITourStartTimeRepository), new TourStartTimeRepository() },
    { typeof(ITouristRepository), new TouristRepository() },
    { typeof(ILocationRepository), new LocationRepository() },
    { typeof(IImageRepository), new ImageRepository() },
    { typeof(IKeyPointRepository), new KeyPointRepository() },
    { typeof(ITourRequestRepository), new TourRequestRepository() },
    { typeof(IComplexTourRequestRepository), new ComplexTourRequestRepository() },

  };

        public static T CreateInstance<T>()
        {
            Type type = typeof(T);

            if (_implementations.ContainsKey(type))
            {
                return (T)_implementations[type];
            }

            throw new ArgumentException($"No implementation found for type {type}");
        }
    }
}
