using BookingApp.Services;
using BookingApp.ViewModel.Guide;
using LiveCharts;
using LiveCharts.Wpf;
using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using System.Windows.Media;

namespace BookingApp.ViewModel.Owner
{
    public class GuestReviewsChartsViewModel : INotifyPropertyChanged
    {
        private SeriesCollection _cleanlinessSeries;
        public SeriesCollection CleanlinessSeries
        {
            get => _cleanlinessSeries;
            set { _cleanlinessSeries = value; OnPropertyChanged(); }
        }

        private SeriesCollection _correctnessSeries;
        public SeriesCollection CorrectnessSeries
        {
            get => _correctnessSeries;
            set { _correctnessSeries = value; OnPropertyChanged(); }
        }

        public ObservableCollection<LegendItemVm> Legend { get; } = new ObservableCollection<LegendItemVm>();

        public ICommand CloseCommand { get; }

        private static readonly Brush Color5 = (Brush)new SolidColorBrush((Color)ColorConverter.ConvertFromString("#2D8CFF")); // plava
        private static readonly Brush Color4 = (Brush)new SolidColorBrush((Color)ColorConverter.ConvertFromString("#FF6B6B")); // crvena
        private static readonly Brush Color3 = (Brush)new SolidColorBrush((Color)ColorConverter.ConvertFromString("#FFD166")); // žuta
        private static readonly Brush Color2 = (Brush)new SolidColorBrush((Color)ColorConverter.ConvertFromString("#06D6A0")); // zelena
        private static readonly Brush Color1 = (Brush)new SolidColorBrush((Color)ColorConverter.ConvertFromString("#A78BFA")); // ljubičasta

        private static Brush BrushFor(int rating) => rating switch
        {
            5 => Color5,
            4 => Color4,
            3 => Color3,
            2 => Color2,
            1 => Color1,
            _ => Brushes.Gray
        };

        public GuestReviewsChartsViewModel(int ownerId, GuestReviewService service, Action onClose)
        {
            var reviews = service.GetReviewsForOwner(ownerId);

            var presentRatings = reviews
                .SelectMany(r => new[] { r.Cleanliness, r.Correctness })
                .Where(v => v >= 1 && v <= 5)
                .Distinct()
                .OrderByDescending(v => v)
                .ToList();

            CleanlinessSeries = new SeriesCollection();
            foreach (var rating in new[] { 5, 4, 3, 2, 1 })
            {
                var count = reviews.Count(r => r.Cleanliness == rating);
                if (count > 0)
                {
                    CleanlinessSeries.Add(new PieSeries
                    {
                        Title = $"⭐{rating}",
                        Values = new ChartValues<double> { count },
                        DataLabels = true,
                        Fill = BrushFor(rating),
                        StrokeThickness = 0
                    });
                }
            }

            CorrectnessSeries = new SeriesCollection();
            foreach (var rating in new[] { 5, 4, 3, 2, 1 })
            {
                var count = reviews.Count(r => r.Correctness == rating);
                if (count > 0)
                {
                    CorrectnessSeries.Add(new PieSeries
                    {
                        Title = $"⭐{rating}",
                        Values = new ChartValues<double> { count },
                        DataLabels = true,
                        Fill = BrushFor(rating),
                        StrokeThickness = 0
                    });
                }
            }

            Legend.Clear();
            foreach (var rating in presentRatings)
                Legend.Add(new LegendItemVm { Label = $"⭐{rating}", Color = BrushFor(rating) });

            CloseCommand = new RelayCommand(_ => onClose());

            OnPropertyChanged(nameof(CleanlinessSeries));
            OnPropertyChanged(nameof(CorrectnessSeries));
            OnPropertyChanged(nameof(Legend));
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string name = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }

    public class LegendItemVm
    {
        public string Label { get; set; }
        public Brush Color { get; set; }
    }
}