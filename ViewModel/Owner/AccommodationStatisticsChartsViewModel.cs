using BookingApp.Domain.Models;
using BookingApp.Services;
using BookingApp.ViewModel.Guide;
using LiveCharts;
using LiveCharts.Wpf;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace BookingApp.ViewModel.Owner
{
    public class AccommodationStatisticsChartsViewModel : INotifyPropertyChanged
    {
        public SeriesCollection ReservationSeries { get; set; }
        public string[] Labels { get; set; }
        public Func<double, string> Formatter { get; set; }

        public ICommand CloseCommand { get; }

        public AccommodationStatisticsChartsViewModel(int ownerId, StatisticsService statisticsService, Action onClose)
        {
            var allAccommodations = statisticsService.GetAccommodationsByOwner(ownerId);

            var allReservations = statisticsService.ReservationService
                .GetAllReservations()
                .Where(r => r.Accommodation.OwnerId == ownerId &&
                            (r.Status == ReservationStatus.Active ||
                             r.Status == ReservationStatus.Past))
                .ToList();

            var reservations = allAccommodations
                .GroupJoin(
                    allReservations,
                    acc => acc.Id,
                    r => r.Accommodation.Id,
                    (acc, res) => new
                    {
                        Name = acc.Name,
                        Count = res.Count()
                    }
                )
                .OrderByDescending(x => x.Count)
                .ToList();

            Labels = reservations.Select(r => r.Name).ToArray();

            ReservationSeries = new SeriesCollection
            {
                new ColumnSeries
                {
                    Title = "Reservations",
                    Values = new ChartValues<int>(reservations.Select(r => r.Count))
                }
            };

            Formatter = value => value.ToString("N0");

            CloseCommand = new RelayCommand(_ => onClose());
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string name = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}
