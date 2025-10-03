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

        private static readonly List<Notification> _ownerNotifications = new();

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
            var generalNotes = _ownerNotifications.Where(n => n.OwnerId == ownerId);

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
                    if (commentsCount >= 1)
                    {
                        openForumNotes.Add(new Notification
                        {
                            Id = Guid.NewGuid().GetHashCode(),
                            OwnerId = ownerId,
                            Message = $"Forum \"{forum.Title}\" in {forum.City}, {forum.Country} has been opened by {forum.Creator}.",
                            CreatedAt = DateTime.Now,
                            ExpirationDate = DateTime.Now.AddDays(7),
                            IsRead = false
                        });
                    }
                }
            }

            return ratingReminders
                .Concat(generalNotes)   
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
            _ownerNotifications.Add(n);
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
            _ownerNotifications.Add(n);
            return n;
        }

        public void SetForumService(ForumService forumService) => _forumService = forumService;
    }

}
