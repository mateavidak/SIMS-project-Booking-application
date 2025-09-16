using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using BookingApp.Domain.Models;

namespace BookingApp.ViewModel.Guide
{
    public class TourDetailsViewModel : INotifyPropertyChanged
    {
        public Tour Tour { get; }

        private object? _selectedImage;
        public object? SelectedImage
        {
            get => _selectedImage;
            set { _selectedImage = value; OnPropertyChanged(); }
        }

        public bool HasMultipleImages => Tour?.Images != null && Tour.Images.Count > 1;

        public ObservableCollection<StartTimeRow> StartTimesView { get; } = new();

        public ICommand CloseCommand { get; }
        public ICommand NextImageCommand { get; }
        public ICommand PrevImageCommand { get; }

        public event Action? RequestClose;

        public TourDetailsViewModel(Tour tour)
        {
            Tour = tour ?? throw new ArgumentNullException(nameof(tour));

            if (Tour.Images != null && Tour.Images.Count > 0)
                SelectedImage = Tour.Images[0];

            if (Tour.TourStartTimes != null)
            {
                foreach (var st in Tour.TourStartTimes)
                {
                    var when = st?.DateStart;
                    StartTimesView.Add(new StartTimeRow
                    {
                        WhenFormatted = when.HasValue ? when.Value.ToString("dd.MM.yyyy. HH:mm") : "(unknown)",
                        Extra = ""
                    });
                }
            }

            CloseCommand = new RelayCommand(_ => RequestClose?.Invoke());
            NextImageCommand = new RelayCommand(_ => NextImage());
            PrevImageCommand = new RelayCommand(_ => PrevImage());
        }

        private void NextImage()
        {
            if (Tour?.Images == null || Tour.Images.Count == 0) return;
            int count = Tour.Images.Count;
            int idx = IndexOfSelected();
            SelectedImage = Tour.Images[(idx + 1 + count) % count];
        }

        private void PrevImage()
        {
            if (Tour?.Images == null || Tour.Images.Count == 0) return;
            int count = Tour.Images.Count;
            int idx = IndexOfSelected();
            SelectedImage = Tour.Images[(idx - 1 + count) % count];
        }

        private int IndexOfSelected()
        {
            if (Tour?.Images == null || Tour.Images.Count == 0) return 0;
            if (SelectedImage is Image img)
            {
                int i = Tour.Images.IndexOf(img);
                return i >= 0 ? i : 0;
            }
            return 0;
        }

        public void SelectImage(object domainImage) => SelectedImage = domainImage;

        public class StartTimeRow
        {
            public string WhenFormatted { get; set; } = "";
            public string Extra { get; set; } = "";
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        private void OnPropertyChanged([CallerMemberName] string? prop = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(prop));
    }
}
