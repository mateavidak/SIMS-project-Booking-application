using BookingApp.Domain.Models;
using System;
using System.IO;
using System.Linq;
using System.Text;

namespace BookingApp.Services
{
    public class NotificationFileHandler
    {
        private const string NotificationsPath = "../../../Resources/Data/tour_notifications.csv";

        public void SaveNotification(int touristId, Tour tour, string title, string message)
        {
            try
            {
                var notificationId = GetNextId();
                var line = FormatNotificationLine(notificationId, touristId, tour.Id, title, message);

                EnsureDirectoryExists();
                AppendToFile(line);

                Console.WriteLine($"Notification {notificationId} created for tourist {touristId}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error saving notification: {ex.Message}");
            }
        }

        public bool Exists(int touristId, int tourId)
        {
            if (!File.Exists(NotificationsPath)) return false;

            try
            {
                return File.ReadAllLines(NotificationsPath)
                    .Where(line => !string.IsNullOrWhiteSpace(line))
                    .Select(line => line.Split('|'))
                    .Where(parts => parts.Length >= 3)
                    .Any(parts => MatchesIds(parts, touristId, tourId));
            }
            catch
            {
                return false;
            }
        }

        private bool MatchesIds(string[] parts, int touristId, int tourId)
        {
            return int.TryParse(parts[1], out int tid) &&
                   int.TryParse(parts[2], out int toid) &&
                   tid == touristId && toid == tourId;
        }

        private string FormatNotificationLine(int id, int touristId, int tourId, string title, string message)
        {
            return $"{id}|{touristId}|{tourId}|{title}|{message}|{DateTime.Now:yyyy-MM-dd HH:mm:ss}|False";
        }

        private int GetNextId()
        {
            if (!File.Exists(NotificationsPath)) return 1;

            try
            {
                var maxId = File.ReadAllLines(NotificationsPath)
                    .Where(line => !string.IsNullOrWhiteSpace(line))
                    .Select(line => line.Split('|')[0])
                    .Where(idStr => int.TryParse(idStr, out _))
                    .Select(int.Parse)
                    .DefaultIfEmpty(0)
                    .Max();

                return maxId + 1;
            }
            catch
            {
                return 1;
            }
        }

        private void EnsureDirectoryExists()
        {
            var directory = Path.GetDirectoryName(NotificationsPath);
            if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
                Directory.CreateDirectory(directory);
        }

        private void AppendToFile(string line)
        {
            if (File.Exists(NotificationsPath))
            {
                var lastText = File.ReadAllText(NotificationsPath);
                if (!lastText.EndsWith(Environment.NewLine))
                    File.AppendAllText(NotificationsPath, Environment.NewLine);
            }

            File.AppendAllText(NotificationsPath, line + Environment.NewLine, Encoding.UTF8);
        }
    }
}