using BookingApp.Domain.Models;
using BookingApp.DTO;
using BookingApp.Repositories;
using BookingApp.View.Tourist;
using BookingApp.ViewModel.Tourist;
using BookingApp.ViewModel; // Za RelayCommand
using BookingApp.Services;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Input;
using Microsoft.Win32;

namespace BookingApp.ViewModel.Tourist
{
    public class MyToursViewModel : INotifyPropertyChanged
    {
        private readonly NavigationWindowTouristViewModel _navigationViewModel;
        private readonly PdfReportService _pdfReportService;

        public ObservableCollection<MyTourCardDto> TourCards { get; } = new();

        // Date properties for PDF report
        private DateTime _fromDate = DateTime.Now.AddMonths(-1);
        private DateTime _toDate = DateTime.Now;

        public DateTime FromDate
        {
            get => _fromDate;
            set
            {
                if (_fromDate != value)
                {
                    _fromDate = value;
                    OnPropertyChanged();
                }
            }
        }

        public DateTime ToDate
        {
            get => _toDate;
            set
            {
                if (_toDate != value)
                {
                    _toDate = value;
                    OnPropertyChanged();
                }
            }
        }

        // Commands
        public ICommand ReviewCommand { get; }
        public ICommand TrackCommand { get; }
        public ICommand PreviousImageCommand { get; }
        public ICommand NextImageCommand { get; }
        public ICommand GeneratePdfReportCommand { get; }

        public MyToursViewModel(NavigationWindowTouristViewModel navigationViewModel = null)
        {
            Console.WriteLine($"MyToursViewModel constructor called with navigationViewModel: {navigationViewModel != null}");
            _navigationViewModel = navigationViewModel;
            _pdfReportService = new PdfReportService();

            ReviewCommand = new RelayCommand(param => Review(param));
            TrackCommand = new RelayCommand(param => Track(param));
            PreviousImageCommand = new RelayCommand(param => PreviousImage(param));
            NextImageCommand = new RelayCommand(param => NextImage(param));
            GeneratePdfReportCommand = new RelayCommand(param => GeneratePdfReport());

            LoadMyTours();
            Console.WriteLine($"MyToursViewModel constructor finished. TourCards count: {TourCards.Count}");
        }

        private void LoadMyTours()
        {
            var repository = new TourReservationRepository();
            var allReservations = repository.GetAll();
            Console.WriteLine($"Loaded {allReservations.Count} reservations from repository");

            TourCards.Clear();
            foreach (var reservation in allReservations)
            {
                var cardDto = new MyTourCardDto
                {
                    TourName = reservation.TourName,
                    ReservationDate = reservation.ReservationDate.ToString("dd.MM.yyyy HH:mm"),
                    TouristName = reservation.Tourists.FirstOrDefault() is Tourists t
                        ? $"{t.FirstName} {t.LastName}"
                        : "Unknown",
                    ImagePath = reservation.Tour?.Images?.FirstOrDefault()?.Path ?? "",
                    OriginalReservation = reservation,
                    Status = GetTourStatus(reservation),
                    IsFinished = GetTourStatus(reservation) == "Finished",

                    // Carousel properties
                    Images = reservation.Tour?.Images?.ToList() ?? new List<Image>(),
                    CurrentImageIndex = 0
                };

                // Inicijalizuj carousel properties
                cardDto.UpdateCarouselProperties();
                TourCards.Add(cardDto);
                Console.WriteLine($"Added tour card: {cardDto.TourName}");
            }
        }

        private void GeneratePdfReport()
        {
            try
            {
                Console.WriteLine("Generating PDF report...");

                // Validacija datuma
                if (FromDate > ToDate)
                {
                    MessageBox.Show("Start date cannot be later than end date.", "Invalid Date Range",
                                   MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                // Otvori Save File Dialog
                SaveFileDialog saveFileDialog = new SaveFileDialog
                {
                    Filter = "PDF files (*.pdf)|*.pdf",
                    Title = "Save Tour Reservations Report",
                    FileName = $"TourReservationsReport_{FromDate:yyyyMMdd}_{ToDate:yyyyMMdd}.pdf"
                };

                if (saveFileDialog.ShowDialog() == true)
                {
                    string filePath = saveFileDialog.FileName;
                    
                    // Generiši PDF izvještaj
                    _pdfReportService.GenerateTourReservationReport(
                        TourCards.ToList(), 
                        FromDate, 
                        ToDate, 
                        filePath);

                    MessageBox.Show($"PDF report successfully generated!\n\nSaved to: {filePath}", 
                                   "Report Generated", 
                                   MessageBoxButton.OK, 
                                   MessageBoxImage.Information);

                    // Optionally open the PDF file
                    var result = MessageBox.Show("Would you like to open the generated report?", 
                                               "Open Report", 
                                               MessageBoxButton.YesNo, 
                                               MessageBoxImage.Question);

                    if (result == MessageBoxResult.Yes)
                    {
                        try
                        {
                            System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
                            {
                                FileName = filePath,
                                UseShellExecute = true
                            });
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show($"Could not open the PDF file: {ex.Message}", 
                                           "Error Opening File", 
                                           MessageBoxButton.OK, 
                                           MessageBoxImage.Warning);
                        }
                    }
                }
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(ex.Message, "No Data Found", 
                               MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error generating PDF report: {ex.Message}");
                MessageBox.Show($"An error occurred while generating the PDF report:\n\n{ex.Message}", 
                               "Error", 
                               MessageBoxButton.OK, 
                               MessageBoxImage.Error);
            }
        }

        private string GetTourStatus(TourReservation reservation)
        {
            var now = DateTime.Now;
            var tourStartTime = reservation.Tour?.TourStartTimes?.FirstOrDefault();

            if (tourStartTime == null)
                return "Has Not Started";

            // Tura je "Started" (aktivna) samo ako vodič nije označio da je završena
            // I ako je prošlo start vrijeme
            if (!tourStartTime.Finished && tourStartTime.DateStart <= now)
            {
                // Provjeri da li je tura stvarno aktivna (vodič je pokrenuo)
                // Ako ima ključne tačke koje su označene kao posjećene, znači da je aktivna
                if (reservation.Tour.KeyPoints?.Any(kp => kp.IsVisited) == true)
                {
                    return "Started";
                }
                // Ako je prošlo start vrijeme ali nema posjećenih tačaka, još uvijek čeka vodič
                return "Has Not Started";
            }

            // Tura je završena ako je vodič označio ili je prošlo sve vrijeme
            if (tourStartTime.Finished || (tourStartTime.DateStart.AddHours(reservation.Tour.DurationHours) < now))
                return "Finished";

            // Inače nije još počela
            return "Has Not Started";
        }

        private void Review(object param)
        {
            Console.WriteLine("=== Review method called! ===");
            Console.WriteLine($"Parameter type: {param?.GetType().Name ?? "null"}");
            Console.WriteLine($"Navigation VM is null: {_navigationViewModel == null}");

            if (param is MyTourCardDto card)
            {
                Console.WriteLine($"Card found: {card.TourName}");
                Console.WriteLine($"Is finished: {card.IsFinished}");

                if (!card.IsFinished)
                {
                    MessageBox.Show(
                        "You can only rate and leave a review for tours that have been completed.",
                        "Tour Not Completed",
                        MessageBoxButton.OK,
                        MessageBoxImage.Information);
                    return;
                }

                if (card.OriginalReservation != null)
                {
                    if (_navigationViewModel != null)
                    {
                        Console.WriteLine("Calling OpenTourReview...");
                        _navigationViewModel.OpenTourReview(card.OriginalReservation);
                    }
                    else
                    {
                        Console.WriteLine("NavigationViewModel is null!");
                        MessageBox.Show("Cannot open review - navigation error.", "Error",
                                       MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
                else
                {
                    Console.WriteLine("OriginalReservation is null!");
                    MessageBox.Show("Cannot open review - reservation data missing.", "Error",
                                   MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
            else
            {
                Console.WriteLine($"Invalid parameter type: {param?.GetType().Name ?? "null"}");
            }
        }

        private void Track(object param)
        {
            Console.WriteLine("Track method called");
            if (param is MyTourCardDto card && card.OriginalReservation?.Tour != null)
            {
                try
                {
                    var tour = card.OriginalReservation.Tour;

                    // Provjeri status ture - mora biti aktivna (Started) da bi mogla da se prati
                    if (card.Status != "Started")
                    {
                        string message = "";
                        switch (card.Status)
                        {
                            case "Has Not Started":
                                message = "Tour tracking is only available for tours that have already started. Please wait for the guide to begin the tour.";
                                break;
                            case "Finished":
                                message = "This tour has already been completed and can no longer be tracked.";
                                break;
                            default:
                                message = "Tour tracking is not available for this tour at the moment.";
                                break;
                        }

                        MessageBox.Show(message, "Tour Tracking Unavailable",
                                       MessageBoxButton.OK, MessageBoxImage.Information);
                        return;
                    }

                    if (_navigationViewModel != null)
                    {
                        Console.WriteLine($"Opening tour tracking for active tour: {tour.Name}");
                        _navigationViewModel.OpenTourTracking(tour);
                    }
                    else
                    {
                        Console.WriteLine("NavigationViewModel is null!");
                        MessageBox.Show("Cannot open tracking - navigation error.", "Error",
                                       MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error opening tracking view: {ex.Message}");
                    MessageBox.Show($"Error opening tracking view: {ex.Message}", "Error",
                                   MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void PreviousImage(object param)
        {
            Console.WriteLine("PreviousImage method called!");
            if (param is MyTourCardDto card && card.Images != null && card.Images.Count > 0)
            {
                Console.WriteLine($"Moving from image {card.CurrentImageIndex + 1} to previous");
                card.CurrentImageIndex = (card.CurrentImageIndex - 1 + card.Images.Count) % card.Images.Count;
                card.UpdateCarouselProperties();
                Console.WriteLine($"Now showing image {card.CurrentImageIndex + 1}");
            }
            else
            {
                Console.WriteLine("Condition not met - no images available");
            }
        }

        private void NextImage(object param)
        {
            Console.WriteLine("NextImage method called!");
            if (param is MyTourCardDto card && card.Images != null && card.Images.Count > 0)
            {
                Console.WriteLine($"Moving from image {card.CurrentImageIndex + 1} to next");
                card.CurrentImageIndex = (card.CurrentImageIndex + 1) % card.Images.Count;
                card.UpdateCarouselProperties();
                Console.WriteLine($"Now showing image {card.CurrentImageIndex + 1}");
            }
            else
            {
                Console.WriteLine("Condition not met - no images available");
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}