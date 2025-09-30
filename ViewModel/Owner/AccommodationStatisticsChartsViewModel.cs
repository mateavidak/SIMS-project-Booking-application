using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using BookingApp.ViewModel.Guide;
using System.Threading.Tasks;
using BookingApp.Services;
using LiveCharts;
using LiveCharts.Wpf;
using System.Windows.Input;
using System.ComponentModel;
using System.Runtime.CompilerServices;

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

            var reservations = allAccommodations
                .GroupJoin(
                    statisticsService.GetReservationsByOwner(ownerId),
                    acc => acc.Id,
                    r => r.Accommodation.Id,
                    (acc, res) => new { Name = acc.Name, Count = res.Count() }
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
