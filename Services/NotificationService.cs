using BookingApp.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace BookingApp.Services
{
    public class NotificationService
    {
        private readonly GuestRatingService _guestRatingService;

        private readonly List<Notification> _forumNotifications = new();

        public NotificationService(GuestRatingService guestRatingService)
        {
            _guestRatingService = guestRatingService;
        }

        public List<Notification> GetNotificationsForOwner(int ownerId)
        {
            var ratingReminders = _guestRatingService.GetPendingRatingsForOwner(ownerId)
                .Select(r => new Notification
                {
                    Id = Guid.NewGuid().GetHashCode(),
                    OwnerId = ownerId,
                    Message = $"Don't forget to rate guest {r.GuestUsername} for {r.Period} in accommodation {r.AccommodationName}.",
                    CreatedAt = DateTime.Now,
                    ExpirationDate = DateTime.Now.AddDays(5),
                    IsRead = false
                });

            var forumNotes = _forumNotifications.Where(n => n.OwnerId == ownerId);

            return ratingReminders.Concat(forumNotes)
                                  .OrderByDescending(n => n.CreatedAt)
                                  .ToList();
        }

        public Notification AddForumNotification(int ownerId, string message)
        {
            var n = new Notification
            {
                Id = Guid.NewGuid().GetHashCode(),
                OwnerId = ownerId,
                Message = message,
                CreatedAt = DateTime.Now,
                ExpirationDate = DateTime.Now.AddDays(7),
                IsRead = false
            };
            _forumNotifications.Add(n);
            return n;
        }
    }
}