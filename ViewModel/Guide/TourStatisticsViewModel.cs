using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Input;
using BookingApp.Domain.Models;            
using BookingApp.Services;
using BookingApp.Services.DTO;
using BookingApp.ViewModel;                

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

    public record MostVisitedSummaryDTO(
        TourDTO Tour,
        int AttendedCount,
        ObservableCollection<TourStartTimeDTO> StartTimes
    );

    public class TourStatisticsViewModel : INotifyPropertyChanged
    {
        private readonly User _guide;
        private readonly TourStatisticsService _statsService;

        private MostVisitedSummaryDTO _mostVisited;
        public MostVisitedSummaryDTO MostVisited
        {
            get => _mostVisited;
            set { _mostVisited = value; OnPropertyChanged(); }
        }

        public ObservableCollection<TourDTO> FinishedTours { get; } = new();
        public ObservableCollection<TourStartTimeDTO> FinishedToursStartTimes { get; } = new();
        public ObservableCollection<TourStatsCardDTO> FinishedTourCards { get; } = new();

        public ICommand GeneratePdfCommand { get; }

        public TourStatisticsViewModel(User guide)
        {
            _guide = guide ?? throw new ArgumentNullException(nameof(guide));
            _statsService = new TourStatisticsService(
                Injector.Injector.CreateInstance<BookingApp.Domain.IRepositories.ITourRepository>());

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

            var (tours, startTimes) = _statsService.GetFinishedToursDto(year);

            bool BelongsToGuide(TourDTO t) =>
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

                var (_date, under18, between18And50, over50, attended) =
                    _statsService.GetTourStatisticsDto(tour, st);

                var stats = new TourAgeStatsDTO
                {
                    Under18 = under18,
                    Between18And50 = between18And50,
                    Over50 = over50,
                    Attended = attended
                };

                FinishedTourCards.Add(new TourStatsCardDTO(tour, stats));
            }
        }

        private void FindMostVisitedTour()
        {
            var result = _statsService.GetMostVisitedTourWithStatsDto(
                FinishedTours.ToList(),
                FinishedToursStartTimes.ToList());

            if (result == null)
            {
                MostVisited = null;
                return;
            }

            var (tour, startTimes, attendedCount) = result.Value;

            MostVisited = new MostVisitedSummaryDTO(
                Tour: tour,
                AttendedCount: attendedCount,
                StartTimes: new ObservableCollection<TourStartTimeDTO>(startTimes)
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
