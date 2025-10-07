using BookingApp.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using BookingApp.Services.DTO;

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
            var ratingReminders = GetRatingReminders(ownerId);
            var manualNotes = GetManualNotifications(ownerId);
            var forumNotes = GetForumNotifications(ownerId);

            return ratingReminders
                .Concat(manualNotes)
                .Concat(forumNotes)
                .OrderByDescending(n => n.CreatedAt)
                .ToList();
        }
        private IEnumerable<Notification> GetRatingReminders(int ownerId)
        {
            return _guestRatingService.GetPendingRatingsForOwner(ownerId)
                .Select(r => new Notification
                {
                    Id = Guid.NewGuid().GetHashCode(),
                    OwnerId = ownerId,
                    Message = $"Don't forget to rate guest {r.GuestUsername} for {r.Period} in accommodation {r.AccommodationName}.",
                    CreatedAt = DateTime.Now,
                    ExpirationDate = DateTime.Now.AddDays(5),
                    IsRead = false
                });
        }

        private IEnumerable<Notification> GetManualNotifications(int ownerId)
        {
            return _manualNotifications.Where(n => n.OwnerId == ownerId);
        }

        private IEnumerable<Notification> GetForumNotifications(int ownerId)
        {
            if (_forumService == null)
                return Enumerable.Empty<Notification>();

            var openForums = _forumService.GetAll()
                .Where(f => !f.IsClosed)
                .Where(f => _forumService.OwnerHasAccommodation(ownerId, f.LocationId));

            var forumNotifications = new List<Notification>();

            foreach (var forum in openForums)
            {
                var details = _forumService.GetForumDetails(forum.Id, ownerId);
                int commentsCount = details?.Comments.Count ?? 0;
                bool onlyOpened = commentsCount == 0;

                string message = BuildForumMessage(forum, onlyOpened);
                forumNotifications.Add(CreateForumNotification(ownerId, message));
            }

            return forumNotifications;
        }

        private static string BuildForumMessage(ForumDTO forum, bool onlyOpened)
        {
            return onlyOpened
                ? $"Forum \"{forum.Title}\" in {forum.City}, {forum.Country} has been opened by {forum.Creator}."
                : $"Forum \"{forum.Title}\" in {forum.City}, {forum.Country} is still open.";
        }

        private static Notification CreateForumNotification(int ownerId, string message)
        {
            return new Notification
            {
                Id = Guid.NewGuid().GetHashCode(),
                OwnerId = ownerId,
                Message = message,
                CreatedAt = DateTime.Now,
                ExpirationDate = DateTime.Now.AddDays(7),
                IsRead = false
            };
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
