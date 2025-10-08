using BookingApp.Domain.Models;

namespace BookingApp.Services
{
    public static class TourNotificationHelper
    {
        // Pozovi nakon što se tura uspešno sačuva
        public static void NotifyRelevantTourists(Tour newTour)
        {
            System.Console.WriteLine($"=== TourNotificationHelper.NotifyRelevantTourists CALLED ===");
            System.Console.WriteLine($"Tour: {newTour?.Name}, ID: {newTour?.Id}");

            try
            {
                var service = new TourNotificationService();
                System.Console.WriteLine("TourNotificationService created");

                service.ProcessNewTour(newTour);
                System.Console.WriteLine($"Notifications sent for tour: {newTour.Name}");
            }
            catch (System.Exception ex)
            {
                System.Console.WriteLine($"ERROR in NotifyRelevantTourists: {ex.Message}");
                System.Console.WriteLine($"Stack trace: {ex.StackTrace}");
            }
        }

        // Skenira sve postojeće ture
        public static void CheckAllExistingTours()
        {
            System.Console.WriteLine("=== CheckAllExistingTours CALLED ===");

            try
            {
                var service = new TourNotificationService();
                service.CheckAllTours();
                System.Console.WriteLine("All tours checked for notifications");
            }
            catch (System.Exception ex)
            {
                System.Console.WriteLine($"Error checking tours: {ex.Message}");
            }
        }
    }
}