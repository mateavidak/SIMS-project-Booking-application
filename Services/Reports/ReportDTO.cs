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
        public string AccentColor { get; init; }
        public string AppFooter { get; init; }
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

        public static ReportStyle FromResources(ResourceDictionary resources, CultureInfo culture)
        {
            var bg = GetHex(resources, "Guide.BackgroundBrush", "#FFFFFF");
            var fg = GetHex(resources, "Guide.ForegroundBrush", "#222222");
            var acc = GetHex(resources, "Guide.AccentBrush", "#0D6EFD");

            var lang = culture?.TwoLetterISOLanguageName?.ToLowerInvariant() ?? "en";
            bool sr = lang == "sr";

            return new ReportStyle
            {
                PageBackground = bg,
                TitleColor = fg,
                TextColor = fg,
                AccentColor = acc,
                AppFooter = "BookingApp",
                LblGuide = sr ? "Vodič" : "Guide",
                LblTour = sr ? "Tura" : "Tour",
                LblYear = sr ? "Godina" : "Year",
                LblAllTime = sr ? "Sve vreme" : "All time",
                LblTopTour = sr ? "Najposećenija tura" : "Top Tour",
                LblTotalVisitors = sr ? "Ukupno posetilaca" : "Total Visitors",
                TitleTopVisited = sr ? "Statistika tura – Najposećenija" : "Tour Statistics – Top Visited",
                TitleAgeBreakdown = sr ? "Statistika turista po starosti" : "Age Breakdown of Tourists",
                LblUnder18 = sr ? "Ispod 18" : "Under 18",
                Lbl18to50 = sr ? "18–50" : "18–50",
                LblOver50 = sr ? "Preko 50" : "Over 50"
            };
        }

        private static string GetHex(ResourceDictionary res, string key, string fallback)
        {
            if (res[key] is SolidColorBrush b)
                return $"#{b.Color.R:X2}{b.Color.G:X2}{b.Color.B:X2}";
            return fallback;
        }
    }

    public record TopVisitedData(string GuideName, int? Year, string TourName, int VisitorsTotal, string? ImagePath, string? TourDetails);
    public record AgeBreakdownData(string GuideName, string TourName, int Under18, int Between18And50, int Over50, string? ImagePath, string? TourDetails);
}
