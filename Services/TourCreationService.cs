using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BookingApp.Domain.IRepositories;
using BookingApp.Domain.Models;
using BookingApp.Services.DTO;
using System.IO;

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
        public Tour CreateTour(TourDTO tourDto)
        {
            ValidateDto(tourDto);

            var savedLocation = _locationService.Save(tourDto.Location);
            var tour = BuildTour(tourDto, savedLocation);

            var savedTour = _tourRepository.Save(tour);
            var tourId = savedTour.Id;

            savedTour.KeyPoints = _keyPointService.AddToTour(tourId, tourDto.KeyPoints ?? Enumerable.Empty<KeyPoint>()).ToList();
            savedTour.TourStartTimes = _tourStartTimeService.AddToTour(tourId, tourDto.MaxTourists, tourDto.TourStartTimes ?? Enumerable.Empty<TourStartTime>()).ToList();
            savedTour.Images = _imageService.SaveAll(tourDto.Images ?? Enumerable.Empty<Image>()).ToList();

            _tourRepository.Update(savedTour);
            return savedTour;
        }

        private static void ValidateDto(TourDTO dto)
        {
            if (dto is null)
                throw new ArgumentNullException(nameof(dto), "TourDTO is null.");
            if (!dto.IsValid)
                throw new ArgumentException("TourDTO is not valid", nameof(dto));
        }

        private static Tour BuildTour(TourDTO tourDto, Location savedLocation)
        {
            return new Tour(
                tourDto.TourName,
                savedLocation,
                tourDto.Description,
                tourDto.Language,
                tourDto.MaxTourists,
                new List<KeyPoint>(),
                tourDto.DurationHours,
                tourDto.GuideId,
                new List<TourStartTime>(),
                new List<Image>());
        }


        public IEnumerable<string> LoadLanguages(string csvPath)
        {
            if (!File.Exists(csvPath)) yield break;

            foreach (var line in File.ReadAllLines(csvPath, Encoding.UTF8))
            {
                var trimmed = line.Trim();
                if (!string.IsNullOrWhiteSpace(trimmed))
                    yield return trimmed;
            }
        }

        public void AddKeyPoint(TourDTO tour, string name)
        {
            if (string.IsNullOrWhiteSpace(name)) return;

            tour.KeyPoints.Add(new KeyPoint
            {
                Name = name.Trim(),
                Order = tour.KeyPoints.Count + 1
            });
        }

        public void AddStartTime(TourDTO tour, DateTime dateTime)
        {
            tour.TourStartTimes.Add(new TourStartTime(dateTime));
        }


        public void AddImages(TourDTO tour, IEnumerable<string> fileNames, string relativePrefix)
        {
            foreach (var fullPath in fileNames ?? Enumerable.Empty<string>())
            {
                var fileName = Path.GetFileName(fullPath);
                var relativePath = Path.Combine(relativePrefix, fileName).Replace('\\', '/');
                tour.Images.Add(new BookingApp.Domain.Models.Image { Path = relativePath });
            }
        }

        public bool IsTourValid(TourDTO tour, out string error)
        {
            if (tour.KeyPoints.Count < 2)
            {
                error = "You must add at least two key points.";
                return false;
            }
            if (!tour.IsValid)
            {
                error = "Please fill in all required fields correctly.";
                return false;
            }
            error = string.Empty;
            return true;
        }
    }
}
