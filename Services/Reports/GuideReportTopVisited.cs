using System.IO;
using QuestPDF.Fluent;
using QuestPDF.Infrastructure;

namespace BookingApp.Services.Reports
{
    public sealed class GuideReportTopVisited : IDocument
    {
        private readonly TopVisitedData _data;
        private readonly ReportStyle _style;

        public GuideReportTopVisited(TopVisitedData data, ReportStyle style)
        {
            _data = data;
            _style = style;
        }

        public DocumentMetadata GetMetadata() => new() { Title = _style.TitleTopVisited, Author = _data.GuideName };

        public void Compose(IDocumentContainer container)
        {
            container.Page(page =>
            {
                page.Margin(36);
                page.Background().Background(_style.PageBackground);

                page.Header().Column(header =>
                {
                    header.Item().AlignCenter().Text(_style.TitleTopVisited).SemiBold().FontSize(20).FontColor(_style.TitleColor);
                    header.Item().PaddingTop(8).AlignCenter().Text($"{_style.LblGuide}: {_data.GuideName}").FontSize(12).FontColor(_style.TextColor);
                });

                page.Content().Column(col =>
                {
                    col.Item().PaddingBottom(10).Text("This report highlights the most visited tour in the selected period and summarizes key details.").FontSize(11).FontColor(_style.TextColor);

                    if (!string.IsNullOrWhiteSpace(_data.ImagePath) && File.Exists(_data.ImagePath))
                        col.Item().AlignCenter().PaddingVertical(10).Container().MaxWidth(300).MaxHeight(200).Image(_data.ImagePath).FitArea();

                    if (!string.IsNullOrWhiteSpace(_data.TourDetails))
                        col.Item().Text(_data.TourDetails).Italic().FontSize(11).FontColor(_style.TextColor);

                    col.Item().Text(_data.Year.HasValue ? $"{_style.LblYear}: {_data.Year}" : _style.LblAllTime).FontSize(12).FontColor(_style.TextColor);
                    col.Item().Text($"{_style.LblTopTour}: {_data.TourName}").Bold().FontSize(14).FontColor(_style.AccentColor);
                    col.Item().Text($"{_style.LblTotalVisitors}: {_data.VisitorsTotal}").FontSize(12).FontColor(_style.TextColor);
                });

                page.Footer().AlignCenter().Text(_style.AppFooter).FontSize(10).FontColor(_style.TextColor);
            });
        }
    }
}
