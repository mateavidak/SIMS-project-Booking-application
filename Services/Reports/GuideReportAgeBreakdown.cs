using System;
using System.IO;
using System.Linq;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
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

        public DocumentMetadata GetMetadata() => new()
        {
            Title = _style.TitleAgeBreakdown,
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
                    h.Item().AlignCenter().Text(_style.TitleAgeBreakdown)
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
                            .Padding(12).AlignCenter().Text($"{_style.LblTour}: {_data.TourName}")
                            .Bold().FontSize(16).FontColor(_style.AccentColor);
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

                    var total = Math.Max(0, _data.Under18 + _data.Between18And50 + _data.Over50);
                    double pct(int x) => total == 0 ? 0 : Math.Round((double)x * 100.0 / total, 1);

                    col.Item().PaddingTop(16).AlignCenter().Container().MaxWidth(520).Column(metrics =>
                    {
                        metrics.Item().AlignCenter().Text(_style.LblKeyMetrics)
                            .SemiBold().FontSize(12).FontColor(_style.TitleColor);

                        metrics.Item().PaddingTop(8).Row(r =>
                        {
                            r.Spacing(8);

                            r.RelativeItem().Container().Border(1).BorderColor(_style.BorderColor).Background(_style.PanelBackground)
                                .Padding(8).Column(c =>
                                {
                                    c.Item().Row(rr =>
                                    {
                                        rr.ConstantItem(16).Text("🧒").FontSize(11);
                                        rr.RelativeItem().Text($"{_style.LblUnder18}").SemiBold().FontSize(10).FontColor(_style.TitleColor);
                                        rr.ConstantItem(60).AlignRight().Text($"{pct(_data.Under18)}%").FontSize(10).FontColor(_style.MutedTextColor);
                                    });
                                    c.Item().PaddingTop(2).Text($"{_style.LblCount}: {_data.Under18}")
                                        .FontSize(9).FontColor(_style.MutedTextColor);
                                });

                            r.RelativeItem().Container().Border(1).BorderColor(_style.BorderColor).Background(_style.PanelBackground)
                                .Padding(8).Column(c =>
                                {
                                    c.Item().Row(rr =>
                                    {
                                        rr.ConstantItem(16).Text("🧑").FontSize(11);
                                        rr.RelativeItem().Text($"{_style.Lbl18to50}").SemiBold().FontSize(10).FontColor(_style.TitleColor);
                                        rr.ConstantItem(60).AlignRight().Text($"{pct(_data.Between18And50)}%").FontSize(10).FontColor(_style.MutedTextColor);
                                    });
                                    c.Item().PaddingTop(2).Text($"{_style.LblCount}: {_data.Between18And50}")
                                        .FontSize(9).FontColor(_style.MutedTextColor);
                                });

                            r.RelativeItem().Container().Border(1).BorderColor(_style.BorderColor).Background(_style.PanelBackground)
                                .Padding(8).Column(c =>
                                {
                                    c.Item().Row(rr =>
                                    {
                                        rr.ConstantItem(16).Text("👴").FontSize(11);
                                        rr.RelativeItem().Text($"{_style.LblOver50}").SemiBold().FontSize(10).FontColor(_style.TitleColor);
                                        rr.ConstantItem(60).AlignRight().Text($"{pct(_data.Over50)}%").FontSize(10).FontColor(_style.MutedTextColor);
                                    });
                                    c.Item().PaddingTop(2).Text($"{_style.LblCount}: {_data.Over50}")
                                        .FontSize(9).FontColor(_style.MutedTextColor);
                                });
                        });

                        metrics.Item().PaddingTop(10).Table(table =>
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
                                    .AlignLeft().Text(_style.LblAge).SemiBold().FontSize(10).FontColor(_style.TitleColor);

                                header.Cell().Element(hc => hc.PaddingVertical(6).PaddingHorizontal(10)
                                    .Background(_style.PanelBackground)
                                    .Border(1).BorderColor(_style.BorderColor))
                                    .AlignLeft().Text(_style.LblCount).SemiBold().FontSize(10).FontColor(_style.TitleColor);
                            });

                            AddRow("🧒 " + _style.LblUnder18, _data.Under18.ToString("N0"));
                            AddRow("🧑 " + _style.Lbl18to50, _data.Between18And50.ToString("N0"));
                            AddRow("👴 " + _style.LblOver50, _data.Over50.ToString("N0"));

                            void AddRow(string left, string right)
                            {
                                table.Cell().Element(c => c.PaddingVertical(6).PaddingHorizontal(10)
                                        .BorderLeft(1).BorderRight(1).BorderBottom(1)
                                        .BorderColor(_style.BorderColor))
                                    .Text(left).FontSize(10).FontColor(_style.TextColor);

                                table.Cell().Element(c => c.PaddingVertical(6).PaddingHorizontal(10)
                                        .BorderRight(1).BorderBottom(1)
                                        .BorderColor(_style.BorderColor))
                                    .Text(right).FontSize(10).FontColor(_style.TextColor);
                            }
                        });

                        metrics.Item().PaddingTop(6).AlignCenter().Text(t =>
                        {
                            t.Span(_style.LblMetric + ": ").FontSize(9).FontColor(_style.MutedTextColor);
                            t.Span("Σ ").FontSize(9).FontColor(_style.MutedTextColor);
                            t.Span(total.ToString("N0")).Bold().FontSize(9).FontColor(_style.MutedTextColor);
                        });
                    });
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
