using BookingApp.Domain.Models;
using BookingApp.Repositories;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace BookingApp.Services
{
    public class TourNotificationService
    {
        private const string NotificationsFilePath = "../../../Resources/Data/tour_notifications.csv";
        private const string TourRequestsFilePath = "../../../Resources/Data/tour_requests.csv";
        private const string ToursFilePath = "../../../Resources/Data/tours.csv";
        private const string LocationsFilePath = "../../../Resources/Data/locations.csv";

        /// <summary>
        /// Pozovi ovu metodu kada se kreira nova tura
        /// </summary>
        public void ProcessNewTourForNotifications(Tour newTour)
        {
            try
            {
                Console.WriteLine($"Processing new tour '{newTour.Name}' for notifications...");

                // Pronađi turiste sa odgovarajućim zahtevima
                var matchingTourists = FindTouristsWithMatchingRequests(newTour);

                Console.WriteLine($"Found {matchingTourists.Count} tourists with matching requests");

                // Kreiraj notifikacije za sve odgovarajuće turiste
                foreach (var touristId in matchingTourists)
                {
                    CreateNotificationForTourist(newTour, touristId);
                }

                Console.WriteLine($"Created notifications for {matchingTourists.Count} tourists");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error processing new tour for notifications: {ex.Message}");
            }
        }

        /// <summary>
        /// Skenira postojeće ture i kreira notifikacije za sve relevantne
        /// </summary>
        public void CheckAllToursForNotifications()
        {
            try
            {
                Console.WriteLine("Checking all tours for potential notifications...");

                var allTours = LoadAllTours();
                var processedTours = 0;

                foreach (var tour in allTours)
                {
                    var matchingTourists = FindTouristsWithMatchingRequests(tour);

                    foreach (var touristId in matchingTourists)
                    {
                        // Proveri da li već postoji notifikacija za ovog turista i ovu turu
                        if (!NotificationAlreadyExists(touristId, tour.Id))
                        {
                            CreateNotificationForTourist(tour, touristId);
                            processedTours++;
                        }
                    }
                }

                Console.WriteLine($"Processed {processedTours} tour-tourist matches for notifications");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error checking tours for notifications: {ex.Message}");
            }
        }

        private List<Tour> LoadAllTours()
        {
            var tours = new List<Tour>();

            try
            {
                if (!File.Exists(ToursFilePath))
                {
                    Console.WriteLine("Tours file not found");
                    return tours;
                }

                var locations = LoadAllLocations();
                var lines = File.ReadAllLines(ToursFilePath);

                foreach (var line in lines)
                {
                    if (string.IsNullOrWhiteSpace(line)) continue;

                    var parts = line.Split('|');
                    if (parts.Length < 7) continue;

                    try
                    {
                        var tour = new Tour
                        {
                            Id = int.Parse(parts[0]),
                            Name = parts[1],
                            Location = locations.FirstOrDefault(l => l.Id == int.Parse(parts[2])),
                            Description = parts[3],
                            Language = parts[4],
                            MaxTourists = int.Parse(parts[5]),
                            DurationHours = double.Parse(parts[6])
                        };

                        tours.Add(tour);
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Error parsing tour line '{line}': {ex.Message}");
                        continue;
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error loading tours: {ex.Message}");
            }

            return tours;
        }

        private List<Location> LoadAllLocations()
        {
            var locations = new List<Location>();

            try
            {
                if (!File.Exists(LocationsFilePath))
                {
                    Console.WriteLine("Locations file not found, creating basic locations");
                    // Dodaj osnovne lokacije ako nema fajla
                    return new List<Location>
                    {
                        new Location { Id = 1, City = "Belgrade", Country = "Serbia" },
                        new Location { Id = 2, City = "Novi Sad", Country = "Serbia" },
                        new Location { Id = 3, City = "Niš", Country = "Serbia" },
                        new Location { Id = 4, City = "Kragujevac", Country = "Serbia" },
                        new Location { Id = 5, City = "Subotica", Country = "Serbia" },
                        new Location { Id = 6, City = "Paris", Country = "France" },
                        new Location { Id = 10, City = "Rome", Country = "Italy" },
                        new Location { Id = 11, City = "Budapest", Country = "Hungary" },
                        new Location { Id = 12, City = "Athens", Country = "Greece" }
                    };
                }

                var lines = File.ReadAllLines(LocationsFilePath);

                foreach (var line in lines)
                {
                    if (string.IsNullOrWhiteSpace(line)) continue;

                    var parts = line.Split('|');
                    if (parts.Length < 3) continue;

                    try
                    {
                        var location = new Location
                        {
                            Id = int.Parse(parts[0]),
                            City = parts[1],
                            Country = parts[2]
                        };

                        locations.Add(location);
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Error parsing location line '{line}': {ex.Message}");
                        continue;
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error loading locations: {ex.Message}");
            }

            return locations;
        }

        private List<int> FindTouristsWithMatchingRequests(Tour tour)
        {
            var matchingTourists = new List<int>();

            try
            {
                if (!File.Exists(TourRequestsFilePath))
                {
                    Console.WriteLine("Tour requests file not found");
                    return matchingTourists;
                }

                var lines = File.ReadAllLines(TourRequestsFilePath);

                foreach (var line in lines)
                {
                    if (string.IsNullOrWhiteSpace(line)) continue;

                    var parts = line.Split('|');
                    if (parts.Length < 8) continue;

                    try
                    {
                        var requestId = int.Parse(parts[0]);
                        var locationId = int.Parse(parts[1]);
                        var description = parts[2];
                        var requestLanguage = parts[3];
                        var numberOfPeople = int.Parse(parts[4]);
                        var startDate = DateTime.Parse(parts[5]);
                        var endDate = DateTime.Parse(parts[6]);
                        var status = parts[7];

                        // Proverava da li je zahtev još uvek aktivan
                        if (status.Equals("Accepted", StringComparison.OrdinalIgnoreCase) ||
                            status.Equals("Invalid", StringComparison.OrdinalIgnoreCase))
                            continue;

                        // Pronađi turista ID na osnovu zahteva - možda treba adaptirati na osnovu tvoje logike
                        int touristId = GetTouristIdFromRequest(requestId, description);
                        if (touristId <= 0) continue;

                        // Proverava poklapanje lokacije
                        bool locationMatch = tour.Location != null && tour.Location.Id == locationId;

                        // Proverava poklapanje jezika
                        bool languageMatch = !string.IsNullOrEmpty(requestLanguage) &&
                                           !string.IsNullOrEmpty(tour.Language) &&
                                           requestLanguage.Equals(tour.Language, StringComparison.OrdinalIgnoreCase);

                        // Proverava poklapanje po opisu (grad ili zemlja)
                        bool descriptionMatch = false;
                        if (tour.Location != null && !string.IsNullOrEmpty(description))
                        {
                            var descLower = description.ToLower();
                            descriptionMatch = descLower.Contains(tour.Location.City?.ToLower() ?? "") ||
                                             descLower.Contains(tour.Location.Country?.ToLower() ?? "");
                        }

                        if ((locationMatch || languageMatch || descriptionMatch) &&
                            !matchingTourists.Contains(touristId))
                        {
                            matchingTourists.Add(touristId);
                            Console.WriteLine($"Tourist {touristId} matches tour '{tour.Name}' - Location: {locationMatch}, Language: {languageMatch}, Description: {descriptionMatch}");
                        }
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Error parsing tour request line: {ex.Message}");
                        continue;
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error finding matching tourists: {ex.Message}");
            }

            return matchingTourists;
        }

        private int GetTouristIdFromRequest(int requestId, string description)
        {
            // Ovo može biti različito u zavisnosti od tvoje logike
            // Za sada ću koristiti jednostavan pristup - možda imaš vezu između request ID i tourist ID
            // ili možeš dodati tourist ID kao dodatnu kolonu u tour_requests.csv

            // Privremeno: koristim request ID kao tourist ID - ovo treba da prilagodiš
            // U stvarnosti, ovo bi trebalo da bude pravi tourist ID iz korisničkog sistema
            return requestId;
        }

        private bool NotificationAlreadyExists(int touristId, int tourId)
        {
            try
            {
                if (!File.Exists(NotificationsFilePath)) return false;

                var lines = File.ReadAllLines(NotificationsFilePath);

                foreach (var line in lines)
                {
                    if (string.IsNullOrWhiteSpace(line)) continue;

                    var parts = line.Split('|');
                    if (parts.Length >= 3)
                    {
                        if (int.TryParse(parts[1], out int existingTouristId) &&
                            int.TryParse(parts[2], out int existingTourId) &&
                            existingTouristId == touristId && existingTourId == tourId)
                        {
                            return true;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error checking existing notifications: {ex.Message}");
            }

            return false;
        }

        private void CreateNotificationForTourist(Tour tour, int touristId)
        {
            try
            {
                var notificationId = GetNextNotificationId();
                var title = "New Tour Available!";

                // Kreiranje personalizovane poruke na osnovu poklapanja
                var message = GeneratePersonalizedMessage(tour, touristId);

                var csvLine = $"{notificationId}|{touristId}|{tour.Id}|{title}|{message}|{DateTime.Now:yyyy-MM-dd HH:mm:ss}|False";

                // Osiguraj da direktorijum postoji
                var directory = Path.GetDirectoryName(NotificationsFilePath);
                if (!Directory.Exists(directory))
                {
                    Directory.CreateDirectory(directory);
                }

                // Dodaj notifikaciju u fajl
                File.AppendAllText(NotificationsFilePath, csvLine + Environment.NewLine);

                Console.WriteLine($"Created notification {notificationId} for tourist {touristId} about tour: {tour.Name}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error creating notification for tourist {touristId}: {ex.Message}");
            }
        }

        private string GeneratePersonalizedMessage(Tour tour, int touristId)
        {
            try
            {
                var message = $"Great news! A new tour '{tour.Name}' has been created that matches your previous requests. ";

                if (tour.Location != null)
                {
                    message += $"This tour is located in {tour.Location.City}, {tour.Location.Country}";
                }

                if (!string.IsNullOrEmpty(tour.Language))
                {
                    if (tour.Location != null)
                        message += " and ";
                    message += $"is conducted in {tour.Language} language";
                }

                if (tour.Location != null || !string.IsNullOrEmpty(tour.Language))
                {
                    message += ". ";
                }

                message += "Don't miss this opportunity to book your perfect tour!";

                return message;
            }
            catch
            {
                // Fallback poruka
                return $"A new tour '{tour.Name}' has been created based on tour requests. This tour matches your previous requests and interests. Check it out!";
            }
        }

        private int GetNextNotificationId()
        {
            try
            {
                if (!File.Exists(NotificationsFilePath)) return 1;

                var lines = File.ReadAllLines(NotificationsFilePath);
                int maxId = 0;

                foreach (var line in lines)
                {
                    if (string.IsNullOrWhiteSpace(line)) continue;
                    var parts = line.Split('|');
                    if (parts.Length >= 1 && int.TryParse(parts[0], out int id))
                    {
                        maxId = Math.Max(maxId, id);
                    }
                }

                return maxId + 1;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error getting next notification ID: {ex.Message}");
                return 1;
            }
        }

        /// <summary>
        /// Test metoda za kreiranje notifikacije za određenog turista
        /// </summary>
        public void CreateTestNotification(int touristId, int tourId)
        {
            try
            {
                var allTours = LoadAllTours();
                var tour = allTours.FirstOrDefault(t => t.Id == tourId);

                if (tour != null)
                {
                    CreateNotificationForTourist(tour, touristId);
                    Console.WriteLine($"Created test notification for tourist {touristId}");
                }
                else
                {
                    Console.WriteLine($"Tour with ID {tourId} not found");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error creating test notification: {ex.Message}");
            }
        }
    }
}