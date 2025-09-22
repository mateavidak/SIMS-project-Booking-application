using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using BookingApp.Domain.IRepositories;
using BookingApp.Domain.Models;

namespace BookingApp.Repositories
{
    public class NotificationRepository : INotificationRepository
    {
        private const string FilePath = "Resources/Data/notifications.csv";
        private readonly List<Notification> _notifications;

        public NotificationRepository()
        {
            _notifications = LoadFromFile();
        }

        public IEnumerable<Notification> GetAll() => _notifications;

        public void Save(Notification notification)
        {
            notification.Id = _notifications.Count > 0 ? _notifications.Max(n => n.Id) + 1 : 1;
            _notifications.Add(notification);
            SaveToFile();
        }

        public void Update(Notification notification)
        {
            var existing = _notifications.FirstOrDefault(n => n.Id == notification.Id);
            if (existing != null)
            {
                existing.OwnerId = notification.OwnerId;
                existing.Message = notification.Message;
                existing.CreatedAt = notification.CreatedAt;
                existing.IsRead = notification.IsRead;
                SaveToFile();
            }
        }

        private List<Notification> LoadFromFile()
        {
            if (!File.Exists(FilePath))
                return new List<Notification>();

            return File.ReadAllLines(FilePath)
                .Where(line => !string.IsNullOrWhiteSpace(line))
                .Select(line =>
                {
                    var parts = line.Split(';');

                    var notification = new Notification
                    {
                        Id = int.Parse(parts[0]),
                        OwnerId = int.Parse(parts[1]),
                        Message = parts[2],
                        CreatedAt = DateTime.Parse(parts[3]),
                        IsRead = bool.Parse(parts[4])
                    };

                    if (parts.Length > 5)
                        notification.ExpirationDate = DateTime.Parse(parts[5]);
                    else
                        notification.ExpirationDate = notification.CreatedAt.AddDays(5);

                    return notification;
                })
                .ToList();
        }

        private void SaveToFile()
        {
            var lines = _notifications.Select(n =>
                $"{n.Id};{n.OwnerId};{n.Message};{n.CreatedAt};{n.IsRead};{n.ExpirationDate}");
            File.WriteAllLines(FilePath, lines);
        }

    }
}
