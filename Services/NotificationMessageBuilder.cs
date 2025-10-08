using BookingApp.Domain.Models;
using System.Collections.Generic;

namespace BookingApp.Services
{
    public class NotificationMessageBuilder
    {
        public string BuildNewTourMessage(Tour tour)
        {
            var parts = new List<string>
            {
                $"Great news! A new tour '{tour.Name}' has been created that matches your previous requests."
            };

            if (tour.Location != null)
                parts.Add($"This tour is located in {tour.Location.City}, {tour.Location.Country}");

            if (!string.IsNullOrEmpty(tour.Language))
                parts.Add($"is conducted in {tour.Language} language");

            parts.Add("Don't miss this opportunity to book your perfect tour!");

            return string.Join(" ", parts);
        }

        public string BuildAcceptedRequestMessage(Tour tour, System.DateTime startDate)
        {
            var tourName = tour?.Name ?? "your requested tour";
            var whenStr = startDate.ToString("yyyy-MM-dd HH:mm");

            return $"Good news! {tourName} has been accepted for {whenStr}. See details in your bookings.";
        }
    }
}