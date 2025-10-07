using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using BookingApp.DTO;
using BookingApp.Domain.Models;
using iTextSharp.text;
using iTextSharp.text.pdf;

namespace BookingApp.Services
{
    public class PdfReportService
    {
        public void GenerateTourReservationReport(List<MyTourCardDto> tourCards, DateTime fromDate, DateTime toDate, string filePath)
        {
            try
            {
                // Filtriraj ture na osnovu datumskog opsega
                var filteredTours = FilterToursByDateRange(tourCards, fromDate, toDate);

                if (!filteredTours.Any())
                {
                    throw new InvalidOperationException($"No tours found in the selected date range ({fromDate:dd.MM.yyyy} - {toDate:dd.MM.yyyy}).");
                }

                iTextSharp.text.Document document = new iTextSharp.text.Document(PageSize.A4, 50, 50, 25, 25);
                PdfWriter writer = PdfWriter.GetInstance(document, new FileStream(filePath, FileMode.Create));

                document.Open();

                // Header
                AddHeader(document, fromDate, toDate, filteredTours.Count);

                // Summary statistics
                AddSummarySection(document, filteredTours);

                // Tours details table
                AddToursTable(document, filteredTours);

                // Footer
                AddFooter(document);

                document.Close();
                writer.Close();
            }
            catch (Exception ex)
            {
                throw new Exception($"Error generating PDF report: {ex.Message}", ex);
            }
        }

        private List<MyTourCardDto> FilterToursByDateRange(List<MyTourCardDto> tourCards, DateTime fromDate, DateTime toDate)
        {
            return tourCards.Where(tour =>
            {
                try
                {
                    // ReservationDate format je "dd.MM.yyyy HH:mm"
                    if (DateTime.TryParseExact(tour.ReservationDate, "dd.MM.yyyy HH:mm",
                        System.Globalization.CultureInfo.InvariantCulture,
                        System.Globalization.DateTimeStyles.None, out DateTime tourDate))
                    {
                        // Poredi samo datume, ignoriši vreme
                        return tourDate.Date >= fromDate.Date && tourDate.Date <= toDate.Date;
                    }

                    // Fallback - pokušaj da parsiraš samo prvi deo (datum)
                    var datePart = tour.ReservationDate.Split(' ')[0];
                    if (DateTime.TryParseExact(datePart, "dd.MM.yyyy",
                        System.Globalization.CultureInfo.InvariantCulture,
                        System.Globalization.DateTimeStyles.None, out DateTime parsedDate))
                    {
                        return parsedDate.Date >= fromDate.Date && parsedDate.Date <= toDate.Date;
                    }

                    Console.WriteLine($"Could not parse date: {tour.ReservationDate}");
                    return false;
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error parsing date {tour.ReservationDate}: {ex.Message}");
                    return false;
                }
            }).OrderBy(tour =>
            {
                // Sortiranje po datumu
                if (DateTime.TryParseExact(tour.ReservationDate, "dd.MM.yyyy HH:mm",
                    System.Globalization.CultureInfo.InvariantCulture,
                    System.Globalization.DateTimeStyles.None, out DateTime sortDate))
                {
                    return sortDate;
                }
                return DateTime.MinValue;
            }).ToList();
        }

        private void AddHeader(iTextSharp.text.Document document, DateTime fromDate, DateTime toDate, int totalTours)
        {
            // Title
            iTextSharp.text.Font titleFont = new iTextSharp.text.Font(iTextSharp.text.Font.FontFamily.HELVETICA, 18, iTextSharp.text.Font.BOLD, BaseColor.DARK_GRAY);
            Paragraph title = new Paragraph("Tour Reservations Report", titleFont);
            title.Alignment = Element.ALIGN_CENTER;
            title.SpacingAfter = 10f;
            document.Add(title);

            // Date range
            iTextSharp.text.Font subtitleFont = new iTextSharp.text.Font(iTextSharp.text.Font.FontFamily.HELVETICA, 12, iTextSharp.text.Font.NORMAL, BaseColor.GRAY);
            Paragraph dateRange = new Paragraph($"Period: {fromDate:dd.MM.yyyy} - {toDate:dd.MM.yyyy}", subtitleFont);
            dateRange.Alignment = Element.ALIGN_CENTER;
            dateRange.SpacingAfter = 5f;
            document.Add(dateRange);

            // Generation date
            Paragraph generatedDate = new Paragraph($"Generated on: {DateTime.Now:dd.MM.yyyy HH:mm}", subtitleFont);
            generatedDate.Alignment = Element.ALIGN_CENTER;
            generatedDate.SpacingAfter = 20f;
            document.Add(generatedDate);

            // Total count
            iTextSharp.text.Font totalFont = new iTextSharp.text.Font(iTextSharp.text.Font.FontFamily.HELVETICA, 14, iTextSharp.text.Font.BOLD, BaseColor.BLACK);
            Paragraph totalParagraph = new Paragraph($"Total Tours: {totalTours}", totalFont);
            totalParagraph.Alignment = Element.ALIGN_CENTER;
            totalParagraph.SpacingAfter = 20f;
            document.Add(totalParagraph);
        }

        private void AddSummarySection(iTextSharp.text.Document document, List<MyTourCardDto> filteredTours)
        {
            // Summary header
            iTextSharp.text.Font sectionFont = new iTextSharp.text.Font(iTextSharp.text.Font.FontFamily.HELVETICA, 14, iTextSharp.text.Font.BOLD, BaseColor.DARK_GRAY);
            Paragraph summaryHeader = new Paragraph("Summary", sectionFont);
            summaryHeader.SpacingBefore = 10f;
            summaryHeader.SpacingAfter = 10f;
            document.Add(summaryHeader);

            // Status statistics
            var statusCounts = filteredTours.GroupBy(t => t.Status)
                                           .ToDictionary(g => g.Key, g => g.Count());

            iTextSharp.text.Font normalFont = new iTextSharp.text.Font(iTextSharp.text.Font.FontFamily.HELVETICA, 11, iTextSharp.text.Font.NORMAL, BaseColor.BLACK);

            foreach (var status in statusCounts)
            {
                string statusText = $"• {status.Key}: {status.Value} tours";
                Paragraph statusParagraph = new Paragraph(statusText, normalFont);
                statusParagraph.IndentationLeft = 20f;
                statusParagraph.SpacingAfter = 5f;
                document.Add(statusParagraph);
            }

            // Most popular tours
            var popularTours = filteredTours.GroupBy(t => t.TourName)
                                          .OrderByDescending(g => g.Count())
                                          .Take(3)
                                          .ToList();

            if (popularTours.Any())
            {
                Paragraph popularHeader = new Paragraph("\nMost Popular Tours:", sectionFont);
                popularHeader.SpacingBefore = 15f;
                popularHeader.SpacingAfter = 10f;
                document.Add(popularHeader);

                foreach (var tour in popularTours)
                {
                    string tourText = $"• {tour.Key}: {tour.Count()} reservations";
                    Paragraph tourParagraph = new Paragraph(tourText, normalFont);
                    tourParagraph.IndentationLeft = 20f;
                    tourParagraph.SpacingAfter = 5f;
                    document.Add(tourParagraph);
                }
            }

            document.Add(new Paragraph("\n"));
        }

        private void AddToursTable(iTextSharp.text.Document document, List<MyTourCardDto> filteredTours)
        {
            // Table header
            iTextSharp.text.Font sectionFont = new iTextSharp.text.Font(iTextSharp.text.Font.FontFamily.HELVETICA, 14, iTextSharp.text.Font.BOLD, BaseColor.DARK_GRAY);
            Paragraph tableHeader = new Paragraph("Tour Details", sectionFont);
            tableHeader.SpacingBefore = 20f;
            tableHeader.SpacingAfter = 15f;
            document.Add(tableHeader);

            // Create table
            PdfPTable table = new PdfPTable(4);
            table.WidthPercentage = 100f;
            table.SetWidths(new float[] { 35f, 25f, 25f, 15f });

            // Table header cells
            iTextSharp.text.Font headerFont = new iTextSharp.text.Font(iTextSharp.text.Font.FontFamily.HELVETICA, 10, iTextSharp.text.Font.BOLD, BaseColor.WHITE);
            iTextSharp.text.Font cellFont = new iTextSharp.text.Font(iTextSharp.text.Font.FontFamily.HELVETICA, 9, iTextSharp.text.Font.NORMAL, BaseColor.BLACK);

            // Header row
            AddTableHeaderCell(table, "Tour Name", headerFont);
            AddTableHeaderCell(table, "Tourist", headerFont);
            AddTableHeaderCell(table, "Reservation Date", headerFont);
            AddTableHeaderCell(table, "Status", headerFont);

            // Data rows
            foreach (var tour in filteredTours)
            {
                AddTableCell(table, tour.TourName, cellFont);
                AddTableCell(table, tour.TouristName, cellFont);
                AddTableCell(table, tour.ReservationDate, cellFont);

                // Status cell with color coding
                PdfPCell statusCell = new PdfPCell(new Phrase(tour.Status, cellFont));
                statusCell.HorizontalAlignment = Element.ALIGN_CENTER;
                statusCell.VerticalAlignment = Element.ALIGN_MIDDLE;
                statusCell.Padding = 8f;

                // Color code based on status
                switch (tour.Status)
                {
                    case "Finished":
                        statusCell.BackgroundColor = new BaseColor(212, 237, 218); // Light green
                        break;
                    case "Started":
                        statusCell.BackgroundColor = new BaseColor(255, 243, 205); // Light yellow
                        break;
                    case "Has Not Started":
                        statusCell.BackgroundColor = new BaseColor(248, 215, 218); // Light red
                        break;
                }

                table.AddCell(statusCell);
            }

            document.Add(table);
        }

        private void AddTableHeaderCell(PdfPTable table, string text, iTextSharp.text.Font font)
        {
            PdfPCell cell = new PdfPCell(new Phrase(text, font));
            cell.BackgroundColor = new BaseColor(52, 58, 64); // Dark gray
            cell.HorizontalAlignment = Element.ALIGN_CENTER;
            cell.VerticalAlignment = Element.ALIGN_MIDDLE;
            cell.Padding = 10f;
            table.AddCell(cell);
        }

        private void AddTableCell(PdfPTable table, string text, iTextSharp.text.Font font)
        {
            PdfPCell cell = new PdfPCell(new Phrase(text, font));
            cell.HorizontalAlignment = Element.ALIGN_LEFT;
            cell.VerticalAlignment = Element.ALIGN_MIDDLE;
            cell.Padding = 8f;
            table.AddCell(cell);
        }

        private void AddFooter(iTextSharp.text.Document document)
        {
            iTextSharp.text.Font footerFont = new iTextSharp.text.Font(iTextSharp.text.Font.FontFamily.HELVETICA, 8, iTextSharp.text.Font.ITALIC, BaseColor.GRAY);
            Paragraph footer = new Paragraph($"\n\nReport generated by BookingApp on {DateTime.Now:dd.MM.yyyy HH:mm:ss}", footerFont);
            footer.Alignment = Element.ALIGN_CENTER;
            footer.SpacingBefore = 30f;
            document.Add(footer);
        }
    }
}