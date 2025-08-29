using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BookingApp.Domain.IRepositories;
using BookingApp.Domain.Models;
using BookingApp.Services.DTO;

namespace BookingApp.Services
{
    public class TourCreationService
    {
        private readonly ITourRepository _tourRepository;
        private readonly KeyPointService _keyPointService;
        private readonly LocationService _locationService;
        private readonly ImageService _imageService;
        private readonly TourStartTimeService _tourStartTimeService;
        public TourCreationService(ITourRepository tourRepository)
        {
            _tourRepository = tourRepository;
            _keyPointService = new KeyPointService(Injector.Injector.CreateInstance<IKeyPointRepository>());
            _locationService = new LocationService(Injector.Injector.CreateInstance<ILocationRepository>());
            _imageService = new ImageService(Injector.Injector.CreateInstance<IImageRepository>());
            _tourStartTimeService = new TourStartTimeService(Injector.Injector.CreateInstance<ITourStartTimeRepository>(), Injector.Injector.CreateInstance<ITourRepository>());

        }
        public Tour Create(TourDTO dto)
        {
            if (dto is null) throw new ArgumentNullException(nameof(dto), "TourDTO is null.");
            if (!dto.IsValid) throw new ArgumentException("TourDTO is not valid", nameof(dto));

            var savedLocation = _locationService.Save(dto.Location);

            var tour = new Tour(
                dto.TourName,
                savedLocation,
                dto.Description,
                dto.Language,
                dto.MaxTourists,
                new List<KeyPoint>(),
                dto.DurationHours,
                dto.GuideId,
                new List<TourStartTime>(),
                new List<Image>());

            var savedTour = _tourRepository.Save(tour);
            var tourId = savedTour.Id;

            savedTour.Keypoints = _keyPointService
                .AddToTour(tourId, dto.KeyPoints ?? Enumerable.Empty<KeyPoint>())
                .ToList();

            savedTour.TourStartTimes = _tourStartTimeService
                .AddToTour(tourId, dto.MaxTourists, dto.TourStartTimes ?? Enumerable.Empty<TourStartTime>())
                .ToList();

            savedTour.Images = _imageService
                .SaveAll(dto.Images ?? Enumerable.Empty<Image>())
                .ToList();

            _tourRepository.Update(savedTour);
            return savedTour;
        }
    }
}
