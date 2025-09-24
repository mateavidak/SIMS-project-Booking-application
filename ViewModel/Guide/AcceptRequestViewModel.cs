using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using BookingApp.Services.DTO;

namespace BookingApp.ViewModel.Guide
{
    public class AcceptRequestViewModel : INotifyPropertyChanged
    {
        private readonly TourRequestDTO _request;
        private readonly Action<DateTime> _onConfirm;

        public event Action RequestClose;
        public event PropertyChangedEventHandler PropertyChanged;
        void OnPropertyChanged([CallerMemberName] string n = null) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(n));

        public string RangeText { get; }
        public ObservableCollection<DateTime> Dates { get; } = new();

        private DateTime? _selectedDate;
        public DateTime? SelectedDate
        {
            get => _selectedDate;
            set { _selectedDate = value; OnPropertyChanged(); }
        }

        private string _hour = "09";
        public string Hour
        {
            get => _hour;
            set { _hour = value; OnPropertyChanged(); }
        }

        private string _minute = "00";
        public string Minute
        {
            get => _minute;
            set { _minute = value; OnPropertyChanged(); }
        }

        public string LocationText => string.IsNullOrWhiteSpace(_request.City) && string.IsNullOrWhiteSpace(_request.Country)
            ? string.Empty
            : $"{_request.City}, {_request.Country}";

        public string Language => _request.Language;
        public string Description => _request.Description;

        public ICommand ConfirmCommand { get; }
        public ICommand CancelCommand { get; }

        public AcceptRequestViewModel(TourRequestDTO request, Action<DateTime> onConfirm)
        {
            _request = request;
            _onConfirm = onConfirm;

            RangeText = $"{request.StartDate:dd.MM.yyyy} - {request.EndDate:dd.MM.yyyy}";

            for (var d = request.StartDate.Date; d <= request.EndDate.Date; d = d.AddDays(1))
                Dates.Add(d);
            if (Dates.Count > 0) SelectedDate = Dates[0];

            ConfirmCommand = new RelayCommand(Confirm);
            CancelCommand = new RelayCommand(Close);
        }

        private void Confirm()
        {
            if (SelectedDate.HasValue)
            {
                var dt = new DateTime(
                    SelectedDate.Value.Year, SelectedDate.Value.Month, SelectedDate.Value.Day,
                    int.TryParse(Hour, out var h) ? h : 0,
                    int.TryParse(Minute, out var m) ? m : 0, 0);
                _onConfirm?.Invoke(dt);
                RequestClose?.Invoke();
            }
        }

        private void Close() => RequestClose?.Invoke();
    }
}
