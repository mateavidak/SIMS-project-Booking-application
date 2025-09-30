using System;
using System.IO;
using System.Linq;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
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

        public DocumentMetadata GetMetadata() => new()
        {
            Title = _style.TitleTopVisited,
            Author = _data.GuideName
        };

        public void Compose(IDocumentContainer container)
        {
            container.Page(page =>
            {
                page.Margin(36);
                page.Background().Background(_style.PageBackground);

                page.Header().Column(h =>
                {
                    h.Item().AlignCenter().Text(_style.TitleTopVisited)
                        .SemiBold().FontSize(24).FontColor(_style.TitleColor);
                    h.Item().AlignCenter().Text($"{_style.LblGuide}: {_data.GuideName}")
                        .FontSize(11).FontColor(_style.MutedTextColor);
                    h.Item().PaddingTop(4).AlignCenter().Text(t =>
                    {
                        t.Span(_style.LblGeneratedOn + " ").FontSize(9).FontColor(_style.MutedTextColor);
                        t.Span(DateTime.Now.ToString("dd.MM.yyyy. HH:mm")).Bold().FontSize(9).FontColor(_style.MutedTextColor);
                    });
                    h.Item().PaddingTop(10).BorderBottom(1).BorderColor(_style.BorderColor);
                });

                page.Content().PaddingTop(12).Column(col =>
                {
                    col.Item().AlignCenter().Container().MaxWidth(520).Column(card =>
                    {
                        card.Item().Border(1).BorderColor(_style.BorderColor).Background(_style.PanelBackground)
                            .Padding(12).AlignCenter().Text($"{_style.LblTopTour}: {_data.TourName}")
                            .Bold().FontSize(16).FontColor(_style.AccentColor);
                        card.Item().AlignCenter().Text(_data.Year.HasValue ? $"{_style.LblYear}: {_data.Year}" : _style.LblAllTime)
                            .FontSize(10).FontColor(_style.MutedTextColor);
                    });

                    if (!string.IsNullOrWhiteSpace(_data.ImagePath) && File.Exists(_data.ImagePath))
                    {
                        col.Item().PaddingTop(16).AlignCenter().Container().MaxWidth(520).Column(imgCol =>
                        {
                            imgCol.Item().Container().MaxWidth(520).MaxHeight(280)
                                .Border(1).BorderColor(_style.BorderColor)
                                .Background(Colors.White)
                                .Padding(2)
                                .Image(_data.ImagePath).FitArea();
                            imgCol.Item().PaddingTop(6).AlignCenter().Text(_style.LblImageCaptionTopVisited)
                                .FontSize(9).FontColor(_style.MutedTextColor);
                        });
                    }

                    if (!string.IsNullOrWhiteSpace(_data.TourDetails))
                    {
                        var parts = _data.TourDetails.Split('•')
                            .Select(p => p.Trim())
                            .Where(p => !string.IsNullOrWhiteSpace(p))
                            .ToArray();

                        col.Item().PaddingTop(14).AlignCenter().Container().MaxWidth(520)
                            .Border(1).BorderColor(_style.BorderColor).Background(_style.CardBackground)
                            .Padding(12).Column(p =>
                            {
                                for (int i = 0; i < parts.Length; i++)
                                {
                                    string icon = i switch
                                    {
                                        0 => "📍",
                                        1 => "🗣",
                                        2 => "⏱",
                                        3 => "👥",
                                        _ => "•"
                                    };

                                    p.Item().Row(r =>
                                    {
                                        r.ConstantItem(18).AlignLeft().Text(icon).FontSize(11);
                                        r.RelativeItem().Text(parts[i]).FontSize(11).FontColor(_style.TextColor);
                                    });
                                }
                            });
                    }

                    col.Item().PaddingTop(16).AlignCenter().Container().MaxWidth(520).Column(stats =>
                    {
                        stats.Item().AlignCenter().Text(_style.LblKeyMetrics)
                            .SemiBold().FontSize(12).FontColor(_style.TitleColor);

                        stats.Item().PaddingTop(8).Table(table =>
                        {
                            table.ColumnsDefinition(cols =>
                            {
                                cols.RelativeColumn(2);
                                cols.RelativeColumn(3);
                            });

                            table.Header(header =>
                            {
                                header.Cell().Element(hc => hc.PaddingVertical(6).PaddingHorizontal(10)
                                    .Background(_style.PanelBackground)
                                    .Border(1).BorderColor(_style.BorderColor))
                                    .AlignLeft().Text(_style.LblMetric).SemiBold().FontSize(10).FontColor(_style.TitleColor);

                                header.Cell().Element(hc => hc.PaddingVertical(6).PaddingHorizontal(10)
                                    .Background(_style.PanelBackground)
                                    .Border(1).BorderColor(_style.BorderColor))
                                    .AlignLeft().Text(_style.LblValue).SemiBold().FontSize(10).FontColor(_style.TitleColor);
                            });

                            AddRow("👥 " + (_style.LblTotalVisitors ?? "Total Visitors"), _data.VisitorsTotal.ToString("N0"));
                            AddRow("🗓 " + (_style.LblPeriod ?? "Period"), _data.Year.HasValue ? _data.Year.ToString()! : _style.LblAllTime);
                            AddRow("🧭 " + (_style.LblTourName ?? "Tour"), _data.TourName);

                            void AddRow(string metric, string value)
                            {
                                table.Cell().Element(c => c.PaddingVertical(6).PaddingHorizontal(10)
                                        .BorderLeft(1).BorderRight(1).BorderBottom(1)
                                        .BorderColor(_style.BorderColor))
                                    .Text(metric).FontSize(10).FontColor(_style.TextColor);

                                table.Cell().Element(c => c.PaddingVertical(6).PaddingHorizontal(10)
                                        .BorderRight(1).BorderBottom(1)
                                        .BorderColor(_style.BorderColor))
                                    .Text(value).FontSize(10).FontColor(_style.TextColor);
                            }
                        });
                    });

                    if (!string.IsNullOrWhiteSpace(_data.Note))
                    {
                        col.Item().PaddingTop(10).AlignCenter().Container().MaxWidth(520).Text(t =>
                        {
                            t.Span(_style.LblNote + " ").SemiBold().FontSize(9).FontColor(_style.TitleColor);
                            t.Span(_data.Note).FontSize(9).FontColor(_style.MutedTextColor);
                        });
                    }
                });

                page.Footer().Row(row =>
                {
                    row.RelativeItem().AlignLeft().Text(_style.AppFooter)
                        .FontSize(9).FontColor(_style.MutedTextColor);
                    row.RelativeItem().AlignRight().Text(txt =>
                    {
                        txt.Span(_style.LblPage + " ").FontSize(9).FontColor(_style.MutedTextColor);
                        txt.CurrentPageNumber().FontSize(9).FontColor(_style.MutedTextColor);
                        txt.Span(" / ").FontSize(9).FontColor(_style.MutedTextColor);
                        txt.TotalPages().FontSize(9).FontColor(_style.MutedTextColor);
                    });
                });
            });
        }
    }
}
