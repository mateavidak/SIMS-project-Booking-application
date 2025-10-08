using BookingApp.Domain.Models;
using BookingApp.Repositories;
using System;

namespace BookingApp.Services
{
    public class TourNotificationService
    {
        private readonly TourRepository _tourRepo;
        private readonly TourRequestMatcher _matcher;
        private readonly NotificationFileHandler _fileHandler;
        private readonly NotificationMessageBuilder _messageBuilder;

        public TourNotificationService()
        {
            _tourRepo = new TourRepository();
            _matcher = new TourRequestMatcher();
            _fileHandler = new NotificationFileHandler();
            _messageBuilder = new NotificationMessageBuilder();
        }

        public void ProcessNewTour(Tour newTour)
        {
            if (!ValidateTour(newTour)) return;

            try
            {
                Console.WriteLine($"\n=== ProcessNewTour: {newTour.Name} ===");

                var matchingTourists = _matcher.FindMatchingTourists(newTour);
                CreateNotificationsForTourists(newTour, matchingTourists);

                Console.WriteLine($"=== COMPLETED: {matchingTourists.Count} notifications created ===\n");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"ERROR in ProcessNewTour: {ex.Message}");
            }
        }

        public void CheckAllTours()
        {
            try
            {
                Console.WriteLine("\n=== CheckAllTours STARTED ===");

                var allTours = _tourRepo.GetAll();
                int totalNotifications = ProcessAllTours(allTours);

                Console.WriteLine($"=== CheckAllTours COMPLETED: {totalNotifications} new notifications ===\n");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"ERROR in CheckAllTours: {ex.Message}");
            }
        }

        public void CreateAcceptedRequestNotification(TourRequest request, Tour tour = null)
        {
            try
            {
                var title = "Your tour request has been accepted";
                var message = _messageBuilder.BuildAcceptedRequestMessage(tour, request.StartDate);

                _fileHandler.SaveNotification(request.TouristId, tour ?? new Tour { Id = 0 }, title, message);

                Console.WriteLine($"Accepted request notification created for tourist {request.TouristId}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error creating accepted request notification: {ex.Message}");
            }
        }

        private bool ValidateTour(Tour tour)
        {
            if (tour == null)
            {
                Console.WriteLine("ERROR: Tour is NULL!");
                return false;
            }

            if (tour.Location == null)
            {
                Console.WriteLine("ERROR: Tour has no Location!");
                return false;
            }

            return true;
        }

        private int ProcessAllTours(System.Collections.Generic.List<Tour> tours)
        {
            int count = 0;

            foreach (var tour in tours)
            {
                if (tour.Location == null) continue;

                var matchingTourists = _matcher.FindMatchingTourists(tour);
                count += CreateUniqueNotifications(tour, matchingTourists);
            }

            return count;
        }

        private void CreateNotificationsForTourists(Tour tour, System.Collections.Generic.List<int> touristIds)
        {
            foreach (var touristId in touristIds)
            {
                CreateNewTourNotification(tour, touristId);
            }
        }

        private int CreateUniqueNotifications(Tour tour, System.Collections.Generic.List<int> touristIds)
        {
            int count = 0;

            foreach (var touristId in touristIds)
            {
                if (!_fileHandler.Exists(touristId, tour.Id))
                {
                    CreateNewTourNotification(tour, touristId);
                    count++;
                }
            }

            return count;
        }

        private void CreateNewTourNotification(Tour tour, int touristId)
        {
            var title = "New Tour Available!";
            var message = _messageBuilder.BuildNewTourMessage(tour);
            _fileHandler.SaveNotification(touristId, tour, title, message);
        }
    }
}