using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;
using BookingApp.Domain.Models;
using BookingApp.Services;
using BookingApp.Services.DTO;
using BookingApp.Services.Reports;
using BookingApp.View.Guide;

namespace BookingApp.ViewModel.Guide
{
    public class TourStatsCardDTO
    {
        public TourDTO Tour { get; }
        public TourAgeStatsDTO Stats { get; }

        public TourStatsCardDTO(TourDTO tour, TourAgeStatsDTO stats)
        {
            Tour = tour;
            Stats = stats;
        }
    }

    public record MostVisitedSummaryDTO(TourDTO Tour, int AttendedCount, ObservableCollection<TourStartTimeDTO> StartTimes);

    public class TourStatisticsViewModel : INotifyPropertyChanged
    {
        private readonly User _guide;
        private readonly TourStatisticsService _statsService;
        private readonly IPdfExporter _pdfExporter = new PdfExporter();

        private MostVisitedSummaryDTO _mostVisited;
        public MostVisitedSummaryDTO MostVisited
        {
            get => _mostVisited;
            set { _mostVisited = value; OnPropertyChanged(); }
        }

        public ObservableCollection<TourDTO> FinishedTours { get; } = new();
        public ObservableCollection<TourStartTimeDTO> FinishedToursStartTimes { get; } = new();
        public ObservableCollection<TourStatsCardDTO> FinishedTourCards { get; } = new();

        private TourDTO _selectedTour;
        public TourDTO SelectedTour
        {
            get => _selectedTour;
            set { _selectedTour = value; OnPropertyChanged(); }
        }

        private int? _selectedYear;
        public int? SelectedYear
        {
            get => _selectedYear;
            set { _selectedYear = value; OnPropertyChanged(); }
        }

        public ICommand GeneratePdfCommand { get; }

        public TourStatisticsViewModel(User guide)
        {
            _guide = guide ?? throw new ArgumentNullException(nameof(guide));
            _statsService = new TourStatisticsService(
                Injector.Injector.CreateInstance<BookingApp.Domain.IRepositories.ITourRepository>());
            LoadFinishedTours(null);
            FindMostVisitedTour();
            GeneratePdfCommand = new RelayCommand<object>(_ => GeneratePdf());
        }

        public void ApplyYearFilter(int? year)
        {
            SelectedYear = year;
            LoadFinishedTours(year);
            FindMostVisitedTour();
        }

        private void LoadFinishedTours(int? year)
        {
            FinishedTours.Clear();
            FinishedToursStartTimes.Clear();
            FinishedTourCards.Clear();

            var (tours, startTimes) = _statsService.GetFinishedToursDto(year);
            bool BelongsToGuide(TourDTO t) => t != null && t.GuideId == _guide.Id;

            var filteredTours = tours.Where(BelongsToGuide).ToList();
            var tourIds = filteredTours.Select(t => t.Id).ToHashSet();
            var filteredStartTimes = startTimes.Where(st => tourIds.Contains(st.TourId)).ToList();

            foreach (var t in filteredTours) FinishedTours.Add(t);
            foreach (var st in filteredStartTimes) FinishedToursStartTimes.Add(st);

            foreach (var tour in FinishedTours)
            {
                var st = tour.TourStartTimes?.FirstOrDefault(s => s.Finished)
                         ?? FinishedToursStartTimes.FirstOrDefault(s => s.Finished && s.TourId == tour.Id);
                if (st == null) continue;

                var (_date, under18, between18And50, over50, attended) = _statsService.GetTourStatisticsDto(tour, st);
                var stats = new TourAgeStatsDTO { Under18 = under18, Between18And50 = between18And50, Over50 = over50, Attended = attended };
                FinishedTourCards.Add(new TourStatsCardDTO(tour, stats));
            }
        }

        private void FindMostVisitedTour()
        {
            var result = _statsService.GetMostVisitedTourWithStatsDto(FinishedTours.ToList(), FinishedToursStartTimes.ToList());
            if (result == null) { MostVisited = null; return; }
            var (tour, startTimes, attendedCount) = result.Value;
            MostVisited = new MostVisitedSummaryDTO(tour, attendedCount, new ObservableCollection<TourStartTimeDTO>(startTimes));
        }

        private ReportStyle BuildStyle()
        {
            var owner = Application.Current.Windows.OfType<MainWindowGuide>().FirstOrDefault();
            var res = owner?.Resources ?? Application.Current.Resources;
            return ReportStyle.FromResources(res, CultureInfo.CurrentUICulture);
        }

        private void GeneratePdf()
        {
            var style = BuildStyle();

            string BuildTourDetails(TourDTO t)
            {
                var city = t.City;
                var country = t.Country;
                var loc = (!string.IsNullOrWhiteSpace(city) || !string.IsNullOrWhiteSpace(country))
                    ? $"{city}, {country}".Trim().Trim(',', ' ')
                    : null;
                var lang = string.IsNullOrWhiteSpace(t.Language) ? null : t.Language;
                var dur = t.DurationHours > 0 ? $"{t.DurationHours:0.#} h" : null;
                var cap = t.MaxTourists > 0 ? $"{t.MaxTourists} " : null;
                return string.Join(" • ", new[] { loc, lang, dur, cap }.Where(s => !string.IsNullOrWhiteSpace(s)));
            }

            string ResolveImagePath(string raw)
            {
                if (string.IsNullOrWhiteSpace(raw)) return null;

                try
                {
                    if (System.IO.Path.IsPathRooted(raw) && System.IO.File.Exists(raw))
                        return raw;

                    var baseDir = AppDomain.CurrentDomain.BaseDirectory;

                    var candidates = new[]
                    {
                raw,
                System.IO.Path.GetFullPath(System.IO.Path.Combine(baseDir, raw)),
                System.IO.Path.Combine(baseDir, "Resources", "Images", raw),
                System.IO.Path.Combine(baseDir, "Resources", raw),
                System.IO.Path.Combine(baseDir, "..", "..", "..", raw),
                System.IO.Path.Combine(baseDir, "..", "..", "..", "Resources", "Images", System.IO.Path.GetFileName(raw)),
            };

                    foreach (var c in candidates)
                        if (!string.IsNullOrWhiteSpace(c) && System.IO.File.Exists(c))
                            return System.IO.Path.GetFullPath(c);
                }
                catch { }

                return null;
            }

            if (SelectedTour != null)
            {
                var st = SelectedTour.TourStartTimes?.FirstOrDefault(s => s.Finished)
                         ?? FinishedToursStartTimes.FirstOrDefault(s => s.Finished && s.TourId == SelectedTour.Id);
                if (st == null) return;

                var (_date, under18, between18And50, over50, _attended) = _statsService.GetTourStatisticsDto(SelectedTour, st);
                var firstImagePath = ResolveImagePath(SelectedTour.Images?.FirstOrDefault()?.Path);
                var details = BuildTourDetails(SelectedTour);
                var dataAge = new AgeBreakdownData(_guide.Username, SelectedTour.Name ?? "—", under18, between18And50, over50, firstImagePath, details);
                var docAge = new GuideReportAgeBreakdown(dataAge, style);
                var pathAge = _pdfExporter.Export(docAge, $"AgeBreakdown_{SelectedTour.Id}");
                ShowPdf(pathAge);
                return;
            }

            if (MostVisited == null || MostVisited.Tour == null) return;

            var mvTour = MostVisited.Tour;
            var mvImage = ResolveImagePath(mvTour.Images?.FirstOrDefault()?.Path);
            var mvDetails = BuildTourDetails(mvTour);
            var dataTop = new TopVisitedData(
                _guide.Username,
                SelectedYear,
                mvTour.Name ?? "—",
                MostVisited.AttendedCount,
                mvImage,
                mvDetails,
                null 
            );
            var docTop = new GuideReportTopVisited(dataTop, style);
            var pathTop = _pdfExporter.Export(docTop, $"TopVisited_{(SelectedYear?.ToString() ?? "AllTime")}");
            ShowPdf(pathTop);
        }


        private void ShowPdf(string path)
        {
            var win = new PdfPreviewWindow(path);
            win.ShowDialog();
        }

        public event PropertyChangedEventHandler PropertyChanged;
        private void OnPropertyChanged([CallerMemberName] string name = null) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}
