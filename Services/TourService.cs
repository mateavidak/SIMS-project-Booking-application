using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using BookingApp.Domain.IRepositories;
using BookingApp.Domain.Models;
using BookingApp.Repositories;
using BookingApp.Services.DTO;
using BookingApp.View;
using static BookingApp.Services.DTO.TourSearchDTO;

namespace BookingApp.Services
{
    public class TourService
    {
        private readonly ITourRepository _tourRepository;
        private readonly TourReservationService _tourReservationService;
        private readonly TourStartTimeService _tourStartTimeService;
        private readonly TourReviewService _tourReviewService;
        private readonly TouristService _touristService;


        public TourService(ITourRepository tourRepository)
        {
            _tourRepository = tourRepository;
            _tourReservationService = new TourReservationService(Injector.Injector.CreateInstance<ITourReservationRepository>());
            _tourStartTimeService = new TourStartTimeService(Injector.Injector.CreateInstance<ITourStartTimeRepository>());
            _tourReviewService = new TourReviewService(Injector.Injector.CreateInstance<ITourReviewRepository>());
            _touristService = new TouristService(Injector.Injector.CreateInstance<ITouristRepository>());



        }
        private List<Tour> _tours;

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
        public ObservableCollection<Tour> GetFinishedTours(ObservableCollection<Tour> allTours)
        {
            var finishedTours = new ObservableCollection<Tour>();
            var finishedToursStartTimes = new ObservableCollection<TourStartTime>();

            foreach (var tour in allTours)
            {
                var finishedStartTime = tour.TourStartTimes?.FirstOrDefault(st => st.Finished);
                if (finishedStartTime != null)
                {
                    finishedTours.Add(tour);
                    finishedToursStartTimes.Add(finishedStartTime);
                }
            }

            return finishedTours;
        }

        public ObservableCollection<Tour> FilterToursByYear(ObservableCollection<Tour> allTours, int? year)
        {
            var filtered = allTours.Where(t =>
                t.TourStartTimes.Any(st => st.Finished && (!year.HasValue || st.DateStart.Year == year.Value)))
                .ToList();

            var filteredTours = new ObservableCollection<Tour>();

            foreach (var tour in filtered)
            {
                var finishedStartTime = tour.TourStartTimes?.FirstOrDefault(st => st.Finished);
                if (finishedStartTime != null)
                {
                    filteredTours.Add(tour);
                }
            }

            return filteredTours;
        }

        public Tour GetMostVisitedTour(List<Tour> finishedTours, List<TourStartTime> filteredStartTimes)
        {
            if (finishedTours == null || !finishedTours.Any())
                return null;

            return finishedTours
                .OrderByDescending(t => t.TourStartTimes
                    .Where(st => filteredStartTimes.Contains(st))
                    .SelectMany(st => _tourReservationService.GetByTourId(t.Id))
                    .SelectMany(r => r.Turisti)
                    .Count(tu => tu.HasArrived))
                .FirstOrDefault();
        }

        public (List<Tour> tours, List<TourStartTime> startTimes) GetFinishedTours(int? year)
        {
            var allTours = _tourRepository.GetAll();

            var finishedTours = new List<Tour>();
            var finishedStartTimes = new List<TourStartTime>();

            foreach (var tour in allTours)
            {
                var finished = tour.TourStartTimes?
                    .Where(st => st.Finished && (!year.HasValue || st.DateStart.Year == year.Value))
                    .ToList();

                if (finished != null && finished.Any())
                {
                    tour.TourStartTimes = finished;

                    finishedTours.Add(tour);
                    finishedStartTimes.AddRange(finished);
                }
            }

            return (finishedTours, finishedStartTimes);
        }

        public (int under18, int between18And50, int over50) GetTouristAgeCategories(Tour tour, TourStartTime startTime)
        {
            var reservations = _tourReservationService.GetByTourId(tour.Id)
                .Where(r => r.Tour.TourStartTimes.Any(st => st.Id == startTime.Id))
                .ToList();

            var tourists = reservations.SelectMany(r => r.Turisti)
                                       .Where(t => t.HasArrived)
                                       .ToList();

            int under18 = tourists.Count(t => t.Age < 18);
            int between18And50 = tourists.Count(t => t.Age >= 18 && t.Age <= 50);
            int over50 = tourists.Count(t => t.Age > 50);

            return (under18, between18And50, over50);
        }

        public (Tour tour, List<TourStartTime> startTimes, int attendedCount)? GetMostVisitedTourWithStats(
            List<Tour> tours,
            List<TourStartTime> startTimes,
            ITourReservationRepository reservationRepo)
        {
            Tour bestTour = null;
            List<TourStartTime> bestTourStartTimes = null;
            int maxAttended = -1;

            foreach (var tour in tours)
            {
                var finishedStartTimes = tour.TourStartTimes
                    .Where(st => startTimes.Contains(st))
                    .ToList();

                if (!finishedStartTimes.Any()) continue;

                var reservations = reservationRepo.GetByTourId(tour.Id)
                    .Where(r => r.Tour.TourStartTimes.Any(st => finishedStartTimes.Any(fs => fs.Id == st.Id)))
                    .ToList();

                var attendedCount = reservations
                    .SelectMany(r => r.Turisti)
                    .Count(t => t.HasArrived);

                if (attendedCount > maxAttended)
                {
                    maxAttended = attendedCount;
                    bestTour = tour;
                    bestTourStartTimes = finishedStartTimes;
                }
            }

            if (bestTour == null) return null;

            return (bestTour, bestTourStartTimes, maxAttended);
        }




        public (DateTime date, int under18, int between18And50, int over50, int attendedCount) GetTourStatistics(
            Tour tour,
            TourStartTime startTime,
            ITourReservationRepository reservationRepo)
        {
            var (under18, between18And50, over50) = GetTouristAgeCategories(tour, startTime);

            var reservations = reservationRepo.GetByTourId(tour.Id)
                .Where(r => r.Tour.TourStartTimes.Any(st => st.Id == startTime.Id))
                .ToList();

            var attendedCount = reservations
                .SelectMany(r => r.Turisti)
                .Count(t => t.HasArrived);

            return (startTime.DateStart, under18, between18And50, over50, attendedCount);
        }


        public Tour CreateTour(TourDTO tourDto)
        {

           if (!tourDto.IsValid)
               throw new ArgumentException("TourDTO is not valid");

            var locationRepo = new LocationRepository();
            var timeRepo = new TourStartTimeRepository();
            var keyRepo = new KeyPointRepository();
            var imageRepo = new ImageRepository();

            var savedLocation = locationRepo.Save(tourDto.Location);

            var newTour = new Tour(
                tourDto.Name1,
                savedLocation,
                tourDto.Description,
                tourDto.Language,
                tourDto.MaxTourists,
                new List<KeyPoint>(),
                tourDto.DurationHours,
                tourDto.GuideId,
                new List<TourStartTime>(),
                new List<Domain.Models.Image>()
            );

            var savedTour = _tourRepository.Save(newTour);
            int tourId = savedTour.Id;

            foreach (var kp in tourDto.KeyPoints)
            {
                kp.TourId = tourId;
                var savedKp = keyRepo.Save(kp);
                savedTour.Keypoints.Add(savedKp);
            }

            foreach (var t in tourDto.TourStartTimes)
            {
                t.TourId = tourId;
                t.EmptySpots = tourDto.MaxTourists;
                var savedTime = timeRepo.Save(t);
                savedTour.TourStartTimes.Add(savedTime);
                timeRepo.Update(savedTime);
            }

            foreach (var img in tourDto.Images)
            {
               // img.TourId = tourId;
                var savedImg = imageRepo.Save(img);
                savedTour.Images.Add(savedImg);
            }

            _tourRepository.Update(savedTour);

            return savedTour;
        }

        public ObservableCollection<Tour> GetToursByGuide(User guide)
        {
            return new ObservableCollection<Tour>(_tourRepository.GetByUser(guide));
        }

        public ObservableCollection<Tour> GetTodayTours(User guide)
        {
            var todayTours = new ObservableCollection<Tour>();

            foreach (var tour in _tourRepository.GetByUser(guide))
            {
                var todayStartTime = tour.TourStartTimes
                    .FirstOrDefault(d => d.DateStart.Date == DateTime.Today);

                if (todayStartTime != null)
                {
                    tour.TourStartTimes = new List<TourStartTime> { todayStartTime };
                    todayTours.Add(tour);
                }
            }

            return todayTours;
        }

        public ObservableCollection<Tour> GetFinishedTours(User guide)
        {
            var finishedTours = new ObservableCollection<Tour>();

            foreach (var tour in _tourRepository.GetByUser(guide))
            {
                var finishedStartTimes = tour.TourStartTimes
                    .Where(st => st.Finished)
                    .ToList();

                if (finishedStartTimes.Any())
                {
                    tour.TourStartTimes = finishedStartTimes;
                    finishedTours.Add(tour);
                }
            }

            return finishedTours;
        }
        public ObservableCollection<Tour> GetUpcomingTours(User guide)
        {
            var upcomingTours = new ObservableCollection<Tour>();

            foreach (var tour in _tourRepository.GetByUser(guide))
            {
                var upcomingStartTimes = tour.TourStartTimes?
                    .Where(st => st.DateStart.Date > DateTime.Today && !st.Started && !st.Finished)
                    .ToList();

                if (upcomingStartTimes != null && upcomingStartTimes.Any())
                {
                    tour.TourStartTimes = upcomingStartTimes;
                    upcomingTours.Add(tour);
                }
            }

            return upcomingTours;
        }



        public void DeleteTour(Tour tour)
        {
            _tourRepository.Delete(tour);
        }

        public bool CanStartTour(User guide, Tour selectedTour, out string message)
        {
            message = "";

            if (selectedTour == null)
            {
                message = "Please select tour.";
                return false;
            }

            TourStartTime todayStartTime = selectedTour.TourStartTimes
                .First(t => t.DateStart.Date == DateTime.Today);

            var allStartTimes = _tourStartTimeService.GetAll();

            bool guideAlreadyActive = allStartTimes.Any(t =>
                t.TourId != todayStartTime.TourId &&
                t.Started && !t.Finished &&
                _tourRepository.GetById(t.TourId)?.GuideId == guide.Id);

            if (guideAlreadyActive)
            {
                message = "You can't start two tours at the same time.";
                return false;
            }

            if (todayStartTime.Finished)
            {
                message = "Tour already finished";
                return false;
            }

            if (todayStartTime.EmptySpots == selectedTour.MaxTourists)
            {
                message = "You have no reservations";
                return false;
            }

            return true;
        }

        public TourStartTime StartTour(Tour selectedTour)
        {
            TourStartTime todayStartTime = selectedTour.TourStartTimes
                .First(t => t.DateStart.Date == DateTime.Today);

            todayStartTime.Started = true;
            _tourStartTimeService.Update(todayStartTime);

            return todayStartTime;
        }

        public (List<TourReview>, List<Tourists>, List<KeyPoint>, List<TourReservation>)
            GetTourReviewsData(Tour finishedTour)
        {
            var allReviews = _tourReviewService.GetAll();
            var allTourists = _touristService.GetAll();
            var keypoints = finishedTour.Keypoints.ToList();
            var allReservations = _tourReservationService.GetAll();

            return (allReviews, allTourists, keypoints, allReservations);
        }


        public ObservableCollection<KeyPoint> LoadKeypoints(Tour tour)
        {
            var keypoints = new ObservableCollection<KeyPoint>(tour.Keypoints);
            if (keypoints.Count > 0)
            {
                keypoints[0].IsVisited = true; 
            }
            return keypoints;
        }

        public ObservableCollection<Tourists> LoadTourists(Tour tour)
        {
            return new ObservableCollection<Tourists>(
                _tourReservationService.GetAll()
                    .Where(r => r.TourId == tour.Id)
                    .SelectMany(r => r.Turisti)
                    .Select(t =>
                    {
                        var keypoint = tour.Keypoints.FirstOrDefault(k => k.Id == t.JoinedKeyPoint);
                        t.JoinedKeyPointName = keypoint != null ? keypoint.Name : "Unknown";
                        return t;
                    })
            );
        }

        public bool TryVisitKeypoint(ObservableCollection<KeyPoint> keypoints, ref int currentKeypointIndex, KeyPoint item)
        {
            int index = keypoints.IndexOf(item);

            if (item.IsVisited)
                return true; 

            if (index == currentKeypointIndex)
            {
                item.IsVisited = true;
                currentKeypointIndex++;
                return true;
            }

            return false;
        }

        public void MarkTouristArrivedt(Tourists tourist, ObservableCollection<KeyPoint> keypoints)
        {
            var lastVisitedKeypoint = keypoints.LastOrDefault(kp => kp.IsVisited);
            if (lastVisitedKeypoint != null)
            {
                tourist.HasArrived = true;
                tourist.JoinedKeyPoint = lastVisitedKeypoint.Id;
                tourist.JoinedKeyPointName = lastVisitedKeypoint.Name;
                _touristService.Update(tourist);
            }
        }

        public bool CanEndTour(ICollection<KeyPoint> keypoints)
        {
            return keypoints.All(kp => kp.IsVisited);
        }

        public void EndTour(TourStartTime tourStartTime)
        {
            tourStartTime.Finished = true;
            tourStartTime.Started = false;
            _tourStartTimeService.Update(tourStartTime);
        }

        /*
                public bool CancelUpcomingTour(Tour tour)
                {
                    if (tour == null)
                        throw new ArgumentNullException(nameof(tour));

                    var nextStart = tour.TourStartTimes
                        .Where(st => st.DateStart > DateTime.Now && !st.Started && !st.Finished)
                        .OrderBy(st => st.DateStart)
                        .FirstOrDefault();

                    if (nextStart == null)
                        throw new InvalidOperationException("This tour has no upcoming start time.");

                    if ((nextStart.DateStart - DateTime.Now).TotalHours < 48)
                        throw new InvalidOperationException("You can only cancel a tour at least 48 hours before it starts.");

                    _tourStartTimeService.Delete(nextStart);

                    tour.TourStartTimes.Remove(nextStart);

                    if (!tour.TourStartTimes.Any())
                    {
                        _tourRepository.Delete(tour);
                        return true;
                    }

                    return false; 
                }*/

        public bool CancelUpcomingTour(Tour tour, TourStartTime? selectedStart = null)
        {
            if (tour == null)
                throw new ArgumentNullException(nameof(tour));

            var upcomingStarts = tour.TourStartTimes
                .Where(st => st.DateStart > DateTime.Now && !st.Started && !st.Finished)
                .OrderBy(st => st.DateStart)
                .ToList();

            if (!upcomingStarts.Any())
                throw new InvalidOperationException("This tour has no upcoming start times.");

            TourStartTime startToCancel;

            startToCancel = selectedStart;

            if ((startToCancel.DateStart - DateTime.Now).TotalHours < 48)
                throw new InvalidOperationException($"You can only cancel a tour at least 48 hours before it starts (Start: {startToCancel.DateStart:dd.MM.yyyy HH:mm}).");

            _tourStartTimeService.Delete(startToCancel);
            tour.TourStartTimes.Remove(startToCancel);

            if (!tour.TourStartTimes.Any())
            {
                _tourRepository.Delete(tour);
                return true; 
            }

            return false;
        }


    }
}

