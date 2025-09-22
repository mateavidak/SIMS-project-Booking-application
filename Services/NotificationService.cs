using BookingApp.Domain.IRepositories;
using BookingApp.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace BookingApp.Services
{
    public class NotificationService
    {
        private readonly INotificationRepository _notificationRepository;
        private readonly GuestRatingService _guestRatingService;

        public NotificationService(INotificationRepository notificationRepository, GuestRatingService guestRatingService)
        {
            _notificationRepository = notificationRepository;
            _guestRatingService = guestRatingService;
        }

        public void GenerateDailyNotifications(int ownerId)
        {
            var pendingRatings = _guestRatingService.GetPendingRatingsForOwner(ownerId);

            foreach (var reservation in pendingRatings)
            {
                var exists = _notificationRepository.GetAll().Any(n =>
                    n.OwnerId == ownerId &&
                    n.Message.Contains(reservation.GuestUsername) &&
                    n.ExpirationDate > DateTime.Now);

                if (!exists)
                {
                    var notification = new Notification
                    {
                        OwnerId = ownerId,
                        Message = $"Reminder: Please rate guest {reservation.GuestUsername} for reservation {reservation.Period}",
                        CreatedAt = DateTime.Now,
                        ExpirationDate = DateTime.Now.AddDays(5),
                        IsRead = false
                    };
                    _notificationRepository.Save(notification);
                }
            }
        }

        public List<Notification> GetNotificationsForOwner(int ownerId)
        {
            return _notificationRepository
                .GetAll()
                .Where(n => n.OwnerId == ownerId && n.ExpirationDate > DateTime.Now)
                .OrderByDescending(n => n.CreatedAt)
                .ToList();
        }

    }
}