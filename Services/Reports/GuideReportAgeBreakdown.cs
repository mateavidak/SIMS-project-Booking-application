using System.IO;
using QuestPDF.Fluent;
using QuestPDF.Infrastructure;

namespace BookingApp.Services.Reports
{
    public sealed class GuideReportAgeBreakdown : IDocument
    {
        private readonly AgeBreakdownData _data;
        private readonly ReportStyle _style;

        public GuideReportAgeBreakdown(AgeBreakdownData data, ReportStyle style)
        {
            _data = data;
            _style = style;
        }

        public DocumentMetadata GetMetadata() => new() { Title = _style.TitleAgeBreakdown, Author = _data.GuideName };

        public void Compose(IDocumentContainer container)
        {
            container.Page(page =>
            {
                page.Margin(36);
                page.Background().Background(_style.PageBackground);

                page.Header().Column(header =>
                {
                    header.Item().AlignCenter().Text(_style.TitleAgeBreakdown).SemiBold().FontSize(20).FontColor(_style.TitleColor);
                    header.Item().PaddingTop(8).AlignCenter().Text($"{_style.LblGuide}: {_data.GuideName}").FontSize(12).FontColor(_style.TextColor);
                });

                page.Content().Column(col =>
                {
                    col.Item().PaddingBottom(10).Text("This report shows the distribution of tourists by age groups for the selected tour.").FontSize(11).FontColor(_style.TextColor);

                    if (!string.IsNullOrWhiteSpace(_data.ImagePath) && File.Exists(_data.ImagePath))
                        col.Item().AlignCenter().PaddingVertical(10).Container().MaxWidth(300).MaxHeight(200).Image(_data.ImagePath).FitArea();

                    if (!string.IsNullOrWhiteSpace(_data.TourDetails))
                        col.Item().Text(_data.TourDetails).Italic().FontSize(11).FontColor(_style.TextColor);

                    col.Item().Text($"{_style.LblTour}: {_data.TourName}").Bold().FontSize(14).FontColor(_style.AccentColor);

                    col.Item().Row(row =>
                    {
                        row.RelativeItem().Column(c =>
                        {
                            c.Item().Text($"{_style.LblUnder18}: {_data.Under18}").FontSize(12).FontColor(_style.TextColor);
                            c.Item().Text($"{_style.Lbl18to50}: {_data.Between18And50}").FontSize(12).FontColor(_style.TextColor);
                            c.Item().Text($"{_style.LblOver50}: {_data.Over50}").FontSize(12).FontColor(_style.TextColor);
                        });
                    });
                });

                page.Footer().AlignCenter().Text(_style.AppFooter).FontSize(10).FontColor(_style.TextColor);
            });
        }
    }
}
