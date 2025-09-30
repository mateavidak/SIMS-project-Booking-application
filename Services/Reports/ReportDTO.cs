using System.Globalization;
using System.Windows;
using System.Windows.Media;

namespace BookingApp.Services.Reports
{
    public sealed class ReportStyle
    {
        public string PageBackground { get; init; }
        public string TitleColor { get; init; }
        public string TextColor { get; init; }
        public string MutedTextColor { get; init; }
        public string AccentColor { get; init; }
        public string BorderColor { get; init; }
        public string PanelBackground { get; init; }
        public string CardBackground { get; init; }

        public string AppFooter { get; init; }
        public string LblPage { get; init; }
        public string LblGeneratedOn { get; init; }

        public string LblMetric { get; init; }
        public string LblValue { get; init; }
        public string LblDetails { get; init; }
        public string LblKeyMetrics { get; init; }
        public string LblNote { get; init; }
        public string LblPeriod { get; init; }
        public string LblTourName { get; init; }

        public string LblGuide { get; init; }
        public string LblTour { get; init; }
        public string LblYear { get; init; }
        public string LblAllTime { get; init; }
        public string LblTopTour { get; init; }
        public string LblTotalVisitors { get; init; }

        public string TitleTopVisited { get; init; }
        public string TitleAgeBreakdown { get; init; }

        public string LblUnder18 { get; init; }
        public string Lbl18to50 { get; init; }
        public string LblOver50 { get; init; }
        public string LblAge { get; init; }
        public string LblCount { get; init; }

        public string LblImageCaptionTopVisited { get; init; }
        public string IntroTopVisited { get; init; }

        public static ReportStyle FromResources(ResourceDictionary resources, CultureInfo culture)
        {
            var bg = GetHex(resources, "Guide.BackgroundBrush", "#FFFFFF");
            var fg = GetHex(resources, "Guide.ForegroundBrush", "#222222");
            var muted = GetHex(resources, "Guide.ForegroundMutedBrush", "#6B7280");
            var acc = GetHex(resources, "Guide.AccentBrush", "#0D6EFD");
            var border = GetHex(resources, "Guide.BorderBrush", "#E5E7EB");
            var panel = GetHex(resources, "Guide.PanelBrush", "#F7F7FA");
            var card = GetHex(resources, "Guide.CardBrush", "#FFFFFF");

            var lang = culture?.TwoLetterISOLanguageName?.ToLowerInvariant() ?? "en";
            bool sr = lang is "sr" or "bs" or "hr"; 

            return new ReportStyle
            {
                PageBackground = bg,
                TitleColor = fg,
                TextColor = fg,
                MutedTextColor = muted,
                AccentColor = acc,
                BorderColor = border,
                PanelBackground = panel,
                CardBackground = card,

                AppFooter = "BookingApp",
                LblPage = sr ? "Strana" : "Page",
                LblGeneratedOn = sr ? "Generisano:" : "Generated:",

                LblMetric = sr ? "Metrika" : "Metric",
                LblValue = sr ? "Vrijednost" : "Value",
                LblDetails = sr ? "Detalji" : "Details",
                LblKeyMetrics = sr ? "Ključne metrike" : "Key Metrics",
                LblNote = sr ? "Napomena:" : "Note:",
                LblPeriod = sr ? "Period" : "Period",
                LblTourName = sr ? "Tura" : "Tour",

                LblGuide = sr ? "Vodič" : "Guide",
                LblTour = sr ? "Tura" : "Tour",
                LblYear = sr ? "Godina" : "Year",
                LblAllTime = sr ? "Sve vreme" : "All time",
                LblTopTour = sr ? "Najposećenija tura" : "Top Tour",
                LblTotalVisitors = sr ? "Ukupno posetilaca" : "Total Visitors",

                TitleTopVisited = sr ? "Statistika tura – Najposjećenija" : "Tour Statistics – Top Visited",
                TitleAgeBreakdown = sr ? "Statistika turista po starosti" : "Age Breakdown of Tourists",

                LblUnder18 = sr ? "Ispod 18" : "Under 18",
                Lbl18to50 = "18–50",
                LblOver50 = sr ? "Preko 50" : "Over 50",
                LblAge = sr ? "Starost" : "Age",
                LblCount = sr ? "Broj" : "Count",

                LblImageCaptionTopVisited = sr ? "Prikaz najposećenije ture" : "Most visited tour preview",
                IntroTopVisited = sr
                    ? "Ovaj izveštaj ističe najposećeniju turu u izabranom periodu i sumira ključne detalje."
                    : "This report highlights the most visited tour in the selected period and summarizes key details."
            };
        }

        private static string GetHex(ResourceDictionary res, string key, string fallback)
        {
            if (res.Contains(key) && res[key] is SolidColorBrush b)
                return $"#{b.Color.R:X2}{b.Color.G:X2}{b.Color.B:X2}";
            return fallback;
        }
    }

    public record TopVisitedData(
        string GuideName,
        int? Year,
        string TourName,
        int VisitorsTotal,
        string? ImagePath,
        string? TourDetails,
        string? Note 
    );

    public record AgeBreakdownData(
        string GuideName,
        string TourName,
        int Under18,
        int Between18And50,
        int Over50,
        string? ImagePath,
        string? TourDetails
    );
}
