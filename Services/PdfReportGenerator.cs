using BookingApp.Services.DTO;
using PdfSharp.Drawing;
using PdfSharp.Drawing.Layout;
using PdfSharp.Pdf;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

public static class PdfReportGenerator
{
    public static string GenerateReschedulingReport(List<ReservationReschedulingRequestDTO> requests, DateTime start, DateTime end)
    {
        var doc = CreatePdfDocument("Reservation Rescheduling Requests Report");

        var page = doc.AddPage();
        var gfx = XGraphics.FromPdfPage(page);

        var fonts = CreateFonts();
        DrawReportHeader(gfx, page, start, end, fonts.Header);

        double margin = 20;
        double tableTop = 80;
        double rowHeight = 22;

        double[] colWidths = { 60, 100, 125, 125, 75, 60 };
        string[] headers = { "Guest", "Accommodation", "Current date", "New date", "Availability", "Status" };

        double y = DrawTableHeader(gfx, margin, tableTop, rowHeight, colWidths, headers, fonts.Header);

        y = DrawTableRows(doc, gfx, page, requests, margin, y, rowHeight, colWidths, fonts.Row);

        return SaveDocument(doc);
    }

    private static PdfDocument CreatePdfDocument(string title)
    {
        var doc = new PdfDocument();
        doc.Info.Title = title;
        return doc;
    }

    private static (XFont Header, XFont Row) CreateFonts()
    {
        return (new XFont("Verdana", 10, XFontStyleEx.Bold),
                new XFont("Verdana", 9, XFontStyleEx.Regular));
    }

    private static void DrawReportHeader(XGraphics gfx, PdfPage page, DateTime start, DateTime end, XFont headerFont)
    {
        gfx.DrawString($"Reservation rescheduling requests within {start:dd/MM/yyyy} - {end:dd/MM/yyyy}",
            new XFont("Verdana", 14, XFontStyleEx.Bold), XBrushes.Black,
            new XRect(0, 20, page.Width, 30), XStringFormats.Center);
    }

    private static double DrawTableHeader(XGraphics gfx, double margin, double tableTop, double rowHeight,
                                         double[] colWidths, string[] headers, XFont fontHeader)
    {
        double tableWidth = colWidths.Sum();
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
        return tableTop + rowHeight;
    }

    private static double DrawTableRows(PdfDocument doc, XGraphics gfx, PdfPage page,
                                       List<ReservationReschedulingRequestDTO> requests,
                                       double margin, double y, double rowHeight,
                                       double[] colWidths, XFont fontRow)
    {
        foreach (var r in requests)
        {
            double x = margin;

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

        return y;
    }

    private static string SaveDocument(PdfDocument doc)
    {
        var path = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Desktop),
                                $"ReschedulingReport_{DateTime.Now:yyyyMMddHHmmss}.pdf");
        doc.Save(path);
        return path;
    }

}