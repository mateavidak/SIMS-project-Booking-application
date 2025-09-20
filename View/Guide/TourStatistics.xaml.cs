using System.Windows;
using System.Windows.Controls;
using BookingApp.Domain.Models;
using BookingApp.ViewModel.Guide;

namespace BookingApp.View.Guide
{
    public partial class TourStatistics : UserControl
    {
        private TourStatisticsViewModel _vm;

        public TourStatistics(User guide)
        {
            InitializeComponent();

            _vm = new TourStatisticsViewModel(guide);
            DataContext = _vm;
        }

        private void YearFilter_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (_vm == null) return;

            if (sender is not ComboBox { SelectedItem: ComboBoxItem item }) return;

            var text = item.Content?.ToString();
            int? year = text == "All Time" ? (int?)null
                      : int.TryParse(text, out var y) ? y
                      : null;

            _vm.ApplyYearFilter(year);
        }
    }
}
