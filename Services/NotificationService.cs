using BookingApp.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace BookingApp.Services
{
    public class NotificationService
    {
        private readonly GuestRatingService _guestRatingService;

        public NotificationService(GuestRatingService guestRatingService)
        {
            _guestRatingService = guestRatingService;
        }

        public List<Notification> GetNotificationsForOwner(int ownerId)
        {
            return _guestRatingService.GetPendingRatingsForOwner(ownerId)
            .Select(r => new Notification
            {
                OwnerId = ownerId,
                Message = $"Don't forget to rate guest {r.GuestUsername} for {r.Period}",
                CreatedAt = DateTime.Now
            })
            .ToList();
        }

    }
}