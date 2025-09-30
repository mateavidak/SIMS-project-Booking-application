using BookingApp.Services.DTO;
using PdfSharp.Drawing;
using PdfSharp.Pdf;
using System;
using System.Collections.Generic;
using System.IO;
using PdfSharp.Drawing.Layout;

public static class PdfReportGenerator
{
    public static string GenerateReschedulingReport(List<ReservationReschedulingRequestDTO> requests, DateTime start, DateTime end)
    {
        var doc = new PdfDocument();
        doc.Info.Title = "Reservation Rescheduling Requests Report";

        var page = doc.AddPage();
        var gfx = XGraphics.FromPdfPage(page);

        var fontHeader = new XFont("Verdana", 10, XFontStyleEx.Bold);
        var fontRow = new XFont("Verdana", 9, XFontStyleEx.Regular);

        gfx.DrawString($"Reservation rescheduling requests within {start:dd/MM/yyyy} - {end:dd/MM/yyyy}",
            new XFont("Verdana", 14, XFontStyleEx.Bold), XBrushes.Black,
            new XRect(0, 20, page.Width, 30), XStringFormats.Center);

        double margin = 20;
        double tableTop = 80;
        double rowHeight = 22;

        double[] colWidths = { 60, 100, 125, 125, 75, 60 };
        string[] headers = { "Guest", "Accommodation", "Current date", "New date", "Availability", "Status" };

        double tableWidth = 0;
        foreach (var w in colWidths) tableWidth += w;

        gfx.DrawRectangle(XBrushes.LightGray, margin, tableTop, tableWidth, rowHeight);

        double x = margin;
        for (int i = 0; i < headers.Length; i++)
        {
            gfx.DrawRectangle(XPens.Black, x, tableTop, colWidths[i], rowHeight);
            gfx.DrawString(headers[i], fontHeader, XBrushes.Black,
                new XRect(x + 4, tableTop + 6, colWidths[i], rowHeight),
                XStringFormats.TopLeft);
            x += colWidths[i];
        }

        double y = tableTop + rowHeight;
        foreach (var r in requests)
        {
            x = margin;

            string[] cells =
            {
                r.GuestUsername,
                r.AccommodationName,
                $"{r.StartDate:dd/MM/yyyy} - {r.EndDate:dd/MM/yyyy}",
                $"{r.NewStartDate:dd/MM/yyyy} - {r.NewEndDate:dd/MM/yyyy}",
                r.Availability ? "Available" : "Not available",
                r.Status
            };

            for (int i = 0; i < cells.Length; i++)
            {
                gfx.DrawRectangle(XPens.Black, x, y, colWidths[i], rowHeight);
                var tf = new XTextFormatter(gfx);
                tf.Alignment = XParagraphAlignment.Left;
                tf.DrawString(cells[i], fontRow, XBrushes.Black,
                    new XRect(x + 2, y + 4, colWidths[i] - 4, rowHeight));
                x += colWidths[i];
            }

            y += rowHeight;

            if (y + rowHeight > page.Height - margin)
            {
                page = doc.AddPage();
                gfx = XGraphics.FromPdfPage(page);
                y = margin;
            }
        }

        var path = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Desktop),
                                $"ReschedulingReport_{DateTime.Now:yyyyMMddHHmmss}.pdf");
        doc.Save(path);
        return path;
    }
}