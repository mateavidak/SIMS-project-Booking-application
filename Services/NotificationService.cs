using BookingApp.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace BookingApp.Services
{
    public class NotificationService
    {
        private readonly GuestRatingService _guestRatingService;
        private ForumService _forumService;

        private static readonly List<Notification> _manualNotifications = new();

        public NotificationService(GuestRatingService guestRatingService, ForumService forumService = null)
        {
            _guestRatingService = guestRatingService;
            _forumService = forumService;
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

            var manualNotes = _manualNotifications.Where(n => n.OwnerId == ownerId);

            var openForumNotes = new List<Notification>();
            if (_forumService != null)
            {
                var forums = _forumService.GetAll()
                    .Where(f => !f.IsClosed)
                    .Where(f => _forumService.OwnerHasAccommodation(ownerId, f.LocationId));

                foreach (var forum in forums)
                {
                    var details = _forumService.GetForumDetails(forum.Id, ownerId);
                    var commentsCount = details?.Comments.Count ?? 0;

                    bool onlyOpened = commentsCount == 0;

                    string message = onlyOpened
                        ? $"Forum \"{forum.Title}\" in {forum.City}, {forum.Country} has been opened by {forum.Creator}."
                        : $"Forum \"{forum.Title}\" in {forum.City}, {forum.Country} is still open.";

                    openForumNotes.Add(new Notification
                    {
                        Id = Guid.NewGuid().GetHashCode(),
                        OwnerId = ownerId,
                        Message = message,
                        CreatedAt = DateTime.Now,
                        ExpirationDate = DateTime.Now.AddDays(7),
                        IsRead = false
                    });
                }
            }

            return ratingReminders
                .Concat(manualNotes)   
                .Concat(openForumNotes) 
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
            _manualNotifications.Add(n);
            return n;
        }

        public Notification AddCancellationNotification(int ownerId, string message)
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
            _manualNotifications.Add(n);
            return n;
        }

        public void SetForumService(ForumService forumService)
        {
            _forumService = forumService;
        }
    }
}
