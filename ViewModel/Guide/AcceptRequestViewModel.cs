using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Input;
using BookingApp.Services;
using BookingApp.Services.DTO;
using BookingApp.Domain.Models;
using System.Linq;

namespace BookingApp.ViewModel.Guide
{
    public class AcceptRequestViewModel : INotifyPropertyChanged
    {
        private readonly TourRequestDTO _request;
        private readonly Action<DateTime> _onConfirm;

        public event Action RequestClose;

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

        public ICommand ConfirmCommand { get; }
        public ICommand CancelCommand { get; }
        private readonly User _guide;
        private readonly TourService _tourService;
        private readonly TourRequestService _tourRequestService;
        public AcceptRequestViewModel(TourRequestDTO request, Action<DateTime> onConfirm)
        {
            _request = request;
            _onConfirm = onConfirm;
            RangeText = $"{_request.StartDate:dd.MM.yyyy} - {_request.EndDate:dd.MM.yyyy}";
            BuildDateRange(_request.StartDate.Date, _request.EndDate.Date);
            if (Dates.Count > 0) SelectedDate = Dates[0];
            ConfirmCommand = new RelayCommand(Confirm);
            CancelCommand = new RelayCommand(Cancel);
        }

        private void BuildDateRange(DateTime start, DateTime end)
        {
            if (end < start) return;
            var d = start;
            while (d <= end)
            {
                Dates.Add(d);
                d = d.AddDays(1);
            }
        }



        private void Confirm()
        {
            if (SelectedDate == null) return;

            if (!int.TryParse(Hour, out var h) || h < 0 || h > 23)
            {
                MessageBox.Show("Unesi ispravan sat (0–23).");
                return;
            }
            if (!int.TryParse(Minute, out var m) || m < 0 || m > 59)
            {
                MessageBox.Show("Unesi ispravne minute (0–59).");
                return;
            }

            var when = SelectedDate.Value.Date.AddHours(h).AddMinutes(m);

            if (HasTourOverlap(_guide, when))
            {
                MessageBox.Show("Vodič je zauzet: već postoji tura koja se preklapa sa izabranim terminom.");
                return;
            }

            _onConfirm?.Invoke(when);
            RequestClose?.Invoke();
        }

        private bool HasTourOverlap(User guide, DateTime when)
        {
            var tours = _tourService.GetToursByGuideDTO(guide);
            if (tours == null) return false;

            foreach (var t in tours)
            {
                var durationHours = t.DurationHours;
                var duration = durationHours > 0
                    ? TimeSpan.FromHours(durationHours)
                    : TimeSpan.FromMinutes(1);

                var starts = t.TourStartTimes?
                                .Select(st => st.DateStart)   
                                ?? Enumerable.Empty<DateTime>();

                foreach (var startAt in starts)
                {
                    var endAt = startAt + duration;
                    if (when >= startAt && when < endAt)
                        return true;
                }
            }
            return false;
        }





        private static DateTime TruncateToMinute(DateTime dt) =>
            new DateTime(dt.Year, dt.Month, dt.Day, dt.Hour, dt.Minute, 0, dt.Kind);


        private void Cancel()
        {
            RequestClose?.Invoke();
        }

        public event PropertyChangedEventHandler PropertyChanged;
        private void OnPropertyChanged([CallerMemberName] string n = null) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(n));
    }
}
