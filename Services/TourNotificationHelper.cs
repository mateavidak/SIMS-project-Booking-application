using BookingApp.Domain.Models;
using BookingApp.Services;

namespace BookingApp.Services
{
    /// <summary>
    /// Helper klasa za notifikacije kada se kreira nova tura
    /// </summary>
    public static class TourNotificationHelper
    {
        /// <summary>
        /// Pozovi nakon što se tura uspešno sačuva u TourRepository
        /// </summary>
        public static void NotifyRelevantTouristsAboutNewTour(Tour newTour)
        {
            try
            {
                var notificationService = new TourNotificationService();
                notificationService.ProcessNewTourForNotifications(newTour);

                System.Console.WriteLine($"Successfully processed notifications for new tour: {newTour.Name}");
            }
            catch (System.Exception ex)
            {
                System.Console.WriteLine($"Error sending notifications for new tour '{newTour.Name}': {ex.Message}");
            }
        }

        /// <summary>
        /// Skenira sve postojeće ture i kreira notifikacije za relevantne zahteve
        /// Korisno za testiranje ili batch obradu
        /// </summary>
        public static void CheckAllExistingTours()
        {
            try
            {
                var notificationService = new TourNotificationService();
                notificationService.CheckAllToursForNotifications();

                System.Console.WriteLine("Successfully checked all tours for notifications");
            }
            catch (System.Exception ex)
            {
                System.Console.WriteLine($"Error checking all tours for notifications: {ex.Message}");
            }
        }

        /// <summary>
        /// Test metoda za kreiranje notifikacije
        /// </summary>
        public static void CreateTestNotificationForUser(int userId, int tourId)
        {
            try
            {
                var notificationService = new TourNotificationService();
                notificationService.CreateTestNotification(userId, tourId);

                System.Console.WriteLine($"Successfully created test notification for user {userId}, tour {tourId}");
            }
            catch (System.Exception ex)
            {
                System.Console.WriteLine($"Error creating test notification: {ex.Message}");
            }
        }

        /// <summary>
        /// Batch kreiranje test notifikacija za sve korisnike koji imaju aktivne zahteve
        /// </summary>
        public static void CreateTestNotificationsForAllActiveRequests()
        {
            try
            {
                // Za test, kreiraj notifikacije za poznate korisnike i ture
                var testCombinations = new[]
                {
                    (TouristId: 1, TourId: 1), // Belgrade Fortress Walk
                    (TouristId: 2, TourId: 2), // Rome Ancient Wonders
                    (TouristId: 3, TourId: 3), // Budapest Night Cruise
                    (TouristId: 4, TourId: 6), // Rome tour
                    (TouristId: 5, TourId: 1)  // Belgrade Fortress Walk
                };

                var notificationService = new TourNotificationService();

                foreach (var (touristId, tourId) in testCombinations)
                {
                    notificationService.CreateTestNotification(touristId, tourId);
                }

                System.Console.WriteLine($"Created {testCombinations.Length} test notifications");
            }
            catch (System.Exception ex)
            {
                System.Console.WriteLine($"Error creating batch test notifications: {ex.Message}");
            }
        }
    }
}