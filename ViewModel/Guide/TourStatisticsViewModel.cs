using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Input;
using BookingApp.Domain.IRepositories;
using BookingApp.Domain.Models;
using BookingApp.Services;
using BookingApp.Services.DTO;
using BookingApp.ViewModel; 

namespace BookingApp.ViewModel.Guide
{
    public class TourStatsCard
    {
        public Tour Tour { get; }
        public string Under18Text { get; }
        public string Between18And50Text { get; }
        public string Over50Text { get; }
        public string AttendedText { get; }

        public TourStatsCard(Tour tour, int under18, int between18And50, int over50, int attended)
        {
            Tour = tour;
            Under18Text = $"Under 18: {under18}";
            Between18And50Text = $"Between 18 and 50: {between18And50}";
            Over50Text = $"Over 50: {over50}";
            AttendedText = $"{attended}";
        }
    }

    public class TourStatisticsViewModel : INotifyPropertyChanged
    {
        private readonly User _guide;
        private readonly TourStatisticsService _statsService;

        private MostVisitedSummary _mostVisited;
        public MostVisitedSummary MostVisited
        {
            get => _mostVisited;
            set { _mostVisited = value; OnPropertyChanged(); }
        }

        public ObservableCollection<Tour> FinishedTours { get; } = new();
        public ObservableCollection<TourStartTime> FinishedToursStartTimes { get; } = new();
        public ObservableCollection<TourStatsCard> FinishedTourCards { get; } = new();

        public ICommand GeneratePdfCommand { get; }

        // ⇩ prima usera
        public TourStatisticsViewModel(User guide)
        {
            _guide = guide ?? throw new ArgumentNullException(nameof(guide));
            _statsService = new TourStatisticsService(Injector.Injector.CreateInstance<ITourRepository>());

            LoadFinishedTours(year: null);
            FindMostVisitedTour();

            //GeneratePdfCommand = new RelayCommand(GeneratePdf_Execute);
        }

        public void ApplyYearFilter(int? year)
        {
            LoadFinishedTours(year);
            FindMostVisitedTour();
        }

        private void LoadFinishedTours(int? year)
        {
            FinishedTours.Clear();
            FinishedToursStartTimes.Clear();
            FinishedTourCards.Clear();

            var (tours, startTimes) = _statsService.GetFinishedTours(year);

            bool BelongsToGuide(Tour t) =>

                (t?.GuideId != 0 && t.GuideId == _guide.Id);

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

                var (_date, under18, between18And50, over50, attended) = _statsService.GetTourStatistics(tour, st);
                FinishedTourCards.Add(new TourStatsCard(tour, under18, between18And50, over50, attended));
            }
        }

        private void FindMostVisitedTour()
        {
            var result = _statsService.GetMostVisitedTourWithStats(
                FinishedTours.ToList(),
                FinishedToursStartTimes.ToList());

            if (result == null)
            {
                MostVisited = null;
                return;
            }

            var (tour, startTimes, attendedCount) = result.Value;

            MostVisited = new MostVisitedSummary(
                Tour: tour,
                AttendedCount: attendedCount,
                StartTimes: new ObservableCollection<TourStartTime>(startTimes)
            );
        }

        private void GeneratePdf_Execute()
        {
            MessageBox.Show("PDF generation not implemented yet.");
        }

        public event PropertyChangedEventHandler PropertyChanged;
        private void OnPropertyChanged([CallerMemberName] string name = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}
