using BookingApp.Domain.Models;
using BookingApp.Repositories;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace BookingApp.Services
{
    public class TourRequestNotificationService
    {
        private const string NotificationsFilePath = "../../../Resources/Data/tour_notifications.csv";
        private const string TourRequestsFilePath = "../../../Resources/Data/tour_requests.csv";
        private readonly TourRequestRepository _tourRequestRepository;

        public TourRequestNotificationService()
        {
            _tourRequestRepository = new TourRequestRepository(); // Pretpostavljam da postoji
        }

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

        private List<int> FindTouristsWithMatchingRequests(Tour newTour)
        {
            var matchingTourists = new List<int>();

            try
            {
                // Pokušaj prvo sa repository-jem ako postoji
                /*
                var tourRequests = _tourRequestRepository.GetAll();
                
                foreach (var request in tourRequests)
                {
                    // Proveri da li je zahtev još uvek aktivan (nije odbačen ili obrađen)
                    if (request.Status == TourRequestStatus.Pending)
                    {
                        bool matches = CheckTourMatchesRequest(newTour, request);
                        if (matches && !matchingTourists.Contains(request.TouristId))
                        {
                            matchingTourists.Add(request.TouristId);
                        }
                    }
                }
                */

                // Fallback na CSV čitanje ako nema repository-ja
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
                    if (parts.Length < 8) continue; // Pretpostavljam format tour request-a

                    try
                    {
                        var touristId = int.Parse(parts[1]); // Pretpostavljam da je TouristId druga kolona
                        var requestLocationCity = parts[2]; // Grad zahteva
                        var requestLocationCountry = parts[3]; // Zemlja zahteva  
                        var requestLanguage = parts[4]; // Jezik zahteva
                        var status = parts.Length > 7 ? parts[7] : "Pending"; // Status zahteva

                        // Proverava da li je zahtev još uvek aktivan
                        if (status.ToLower() == "accepted" ||
                            status.ToLower() == "completed" ||
                            status.ToLower() == "rejected") continue;

                        // Proverava poklapanje lokacije
                        bool locationMatch = false;
                        if (newTour.Location != null)
                        {
                            locationMatch = (!string.IsNullOrEmpty(requestLocationCity) &&
                                           requestLocationCity.ToLower().Trim() == newTour.Location.City?.ToLower().Trim()) ||
                                          (!string.IsNullOrEmpty(requestLocationCountry) &&
                                           requestLocationCountry.ToLower().Trim() == newTour.Location.Country?.ToLower().Trim());
                        }

                        // Proverava poklapanje jezika
                        bool languageMatch = !string.IsNullOrEmpty(requestLanguage) &&
                                           !string.IsNullOrEmpty(newTour.Language) &&
                                           requestLanguage.ToLower().Trim() == newTour.Language.ToLower().Trim();

                        if ((locationMatch || languageMatch) && !matchingTourists.Contains(touristId))
                        {
                            matchingTourists.Add(touristId);
                            Console.WriteLine($"Tourist {touristId} matches - Location: {locationMatch}, Language: {languageMatch}");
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

        private void CreateNotificationForTourist(Tour newTour, int touristId)
        {
            try
            {
                var notificationId = GetNextNotificationId();
                var title = "New Tour Available!";

                // Kreacije personalizovane poruke na osnovu poklapanja
                var message = GeneratePersonalizedMessage(newTour, touristId);

                var csvLine = $"{notificationId}|{touristId}|{newTour.Id}|{title}|{message}|{DateTime.Now:yyyy-MM-dd HH:mm:ss}|False";

                // Osiguraj da direktorijum postoji
                var directory = Path.GetDirectoryName(NotificationsFilePath);
                if (!Directory.Exists(directory))
                {
                    Directory.CreateDirectory(directory);
                }

                // Dodaj notifikaciju u fajl
                File.AppendAllText(NotificationsFilePath, csvLine + Environment.NewLine);

                Console.WriteLine($"Created notification {notificationId} for tourist {touristId} about tour: {newTour.Name}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error creating notification for tourist {touristId}: {ex.Message}");
            }
        }

        private string GeneratePersonalizedMessage(Tour newTour, int touristId)
        {
            try
            {
                // Pokušaj da pronađeš šta je tačno poklapalo
                var matchDetails = GetMatchDetails(newTour, touristId);

                var message = $"Great news! A new tour '{newTour.Name}' has been created that matches your previous requests. ";

                if (!string.IsNullOrEmpty(matchDetails))
                {
                    message += matchDetails;
                }

                message += " Don't miss this opportunity to book your perfect tour!";

                return message;
            }
            catch
            {
                // Fallback poruka
                return $"A new tour '{newTour.Name}' has been created based on tour requests. This tour matches your previous requests and interests. Check it out!";
            }
        }

        private string GetMatchDetails(Tour newTour, int touristId)
        {
            // Ova metoda može da se proširi da da specifične detalje o tome šta se poklopilo
            var details = "";

            if (newTour.Location != null)
            {
                details += $"This tour is located in {newTour.Location.City}, {newTour.Location.Country}";
            }

            if (!string.IsNullOrEmpty(newTour.Language))
            {
                if (!string.IsNullOrEmpty(details))
                    details += " and ";
                details += $"is conducted in {newTour.Language} language";
            }

            if (!string.IsNullOrEmpty(details))
            {
                details += ".";
            }

            return details;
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
        public void CreateAcceptedRequestNotification(TourRequest req, Tour tourIfKnown = null)
        {
            try
            {
                var notificationId = GetNextNotificationId();
                var title = "Your tour has been accepted";

                var tourId = tourIfKnown?.Id ?? 0;
                var tourName = tourIfKnown?.Name ?? "your tour";
                var whenStr = req?.StartDate.ToString("yyyy-MM-dd HH:mm") ?? "";

                var message = $"Good news! {tourName} has been accepted for {whenStr}. See details in your bookings.";

                var csvLine = $"{notificationId}|6|{tourId}|{title}|{message}|{DateTime.Now:yyyy-MM-dd HH:mm:ss}|False";

                var directory = Path.GetDirectoryName(NotificationsFilePath);
                if (!Directory.Exists(directory))
                {
                    Directory.CreateDirectory(directory);
                }

                if (File.Exists(NotificationsFilePath))
                {
                    var lastText = File.ReadAllText(NotificationsFilePath);
                    if (!lastText.EndsWith(Environment.NewLine))
                    {
                        File.AppendAllText(NotificationsFilePath, Environment.NewLine);
                    }
                }

                File.AppendAllText(NotificationsFilePath, csvLine + Environment.NewLine, System.Text.Encoding.UTF8);
                Console.WriteLine($"Created ACCEPTED notification {notificationId} (req #{req.Id})");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error creating ACCEPTED notification for tourist : {ex.Message}");
            }
        }

        /// <summary>
        /// Test metoda za kreiranje notifikacije za određenog turista
        /// </summary>
        public void CreateTestNotification(int touristId, int tourId)
        {
            try
            {
                var tourRepo = new TourRepository();
                var tour = tourRepo.GetById(tourId);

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