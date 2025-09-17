using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.IO;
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

        public Tour CreateTour(TourDTO tourDto)
        {
            ValidateDto(tourDto);

            var savedLocation = _locationService.GetById(tourDto.LocationId);
            var tour = BuildTour(tourDto, savedLocation);

            var savedTour = _tourRepository.Save(tour);
            var tourId = savedTour.Id;

            var kpEntities = (tourDto.KeyPoints ?? Enumerable.Empty<KeyPointDTO>())
                .Select((KeyPointDTO d) => TourMapper.ToEntity(d));

            var tsEntities = (tourDto.TourStartTimes ?? Enumerable.Empty<TourStartTimeDTO>())
                .Select((TourStartTimeDTO d) => TourMapper.ToEntity(d));

            var imgEntities = (tourDto.Images ?? Enumerable.Empty<ImageDTO>())
                .Select((ImageDTO d) => TourMapper.ToEntity(d));



            savedTour.KeyPoints = _keyPointService.AddToTour(tourId, kpEntities).ToList();
            savedTour.TourStartTimes = _tourStartTimeService.AddToTour(tourId, tourDto.MaxTourists, tsEntities).ToList();
            savedTour.Images = _imageService.SaveAll(imgEntities).ToList();

            _tourRepository.Update(savedTour);
            return savedTour;
        }

        private static void ValidateDto(TourDTO dto)
        {
            if (dto is null) throw new ArgumentNullException(nameof(dto), "TourDTO is null.");
            if (!dto.IsValid) throw new ArgumentException("TourDTO is not valid", nameof(dto));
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
            tour.KeyPoints.Add(new KeyPointDTO
            {
                Name = name.Trim(),
                Order = (tour.KeyPoints?.Count ?? 0) + 1
            });
        }

        public void AddStartTime(TourDTO tour, DateTime dateTime)
        {
            (tour.TourStartTimes ??= new System.Collections.ObjectModel.ObservableCollection<TourStartTimeDTO>())
                .Add(new TourStartTimeDTO { DateStart = dateTime });
        }

        public void AddImages(TourDTO tour, IEnumerable<string> fileNames, string relativePrefix)
        {
            foreach (var fullPath in fileNames ?? Enumerable.Empty<string>())
            {
                var fileName = Path.GetFileName(fullPath);
                var relativePath = Path.Combine(relativePrefix, fileName).Replace('\\', '/');
                (tour.Images ??= new System.Collections.ObjectModel.ObservableCollection<ImageDTO>())
                    .Add(new ImageDTO { Path = relativePath });
            }
        }

        public bool IsTourValid(TourDTO tour, out string error)
        {
            var problems = new List<string>();
            if (string.IsNullOrWhiteSpace(tour.TourName)) problems.Add("Name is required.");
            if (string.IsNullOrWhiteSpace(tour.Description)) problems.Add("Description is required.");
            if (string.IsNullOrWhiteSpace(tour.Language)) problems.Add("Language is required.");
            if (tour.LocationId <= 0) problems.Add("Location is required.");
            if (tour.MaxTourists <= 0) problems.Add("Max tourists must be > 0.");
            if (tour.DurationHours <= 0) problems.Add("Duration must be > 0.");
            if (tour.KeyPoints == null || tour.KeyPoints.Count < 2) problems.Add("Add at least 2 key points.");
            if (tour.TourStartTimes == null || tour.TourStartTimes.Count == 0) problems.Add("Add at least 1 start time.");
            if (tour.Images == null || tour.Images.Count == 0) problems.Add("Add at least 1 image.");
            if (problems.Count > 0) { error = string.Join("\n", problems); return false; }
            error = string.Empty;
            return true;
        }
    }
}
