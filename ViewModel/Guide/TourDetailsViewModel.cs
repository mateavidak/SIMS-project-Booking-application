using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using System.Collections.Generic;
using BookingApp.Services.DTO;

namespace BookingApp.ViewModel.Guide
{
    public class TourDetailsViewModel : INotifyPropertyChanged
    {
        public TourDTO Tour { get; }

        private object? _selectedImage;
        public object? SelectedImage
        {
            get => _selectedImage;
            set { _selectedImage = value; OnPropertyChanged(); }
        }

        public bool HasMultipleImages
        {
            get
            {
                if (Tour?.Images == null) return false;
                if (Tour.Images is IList<ImageDTO> dtoList) return dtoList.Count > 1;
                if (Tour.Images is IList<string> strList) return strList.Count > 1;
                return false;
            }
        }

        public ObservableCollection<StartTimeRow> StartTimesView { get; } = new();

        public ICommand CloseCommand { get; }
        public ICommand NextImageCommand { get; }
        public ICommand PrevImageCommand { get; }

        public event Action? RequestClose;

        public TourDetailsViewModel(TourDTO tour)
        {
            Tour = tour ?? throw new ArgumentNullException(nameof(tour));

            if (Tour.Images is IList<ImageDTO> dtoList && dtoList.Count > 0)
                SelectedImage = dtoList[0];
            else if (Tour.Images is IList<string> strList && strList.Count > 0)
                SelectedImage = strList[0];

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
            int count = ImagesCount();
            if (count == 0) return;
            int idx = IndexOfSelected();
            SelectedImage = GetImageByIndex((idx + 1 + count) % count);
        }

        private void PrevImage()
        {
            int count = ImagesCount();
            if (count == 0) return;
            int idx = IndexOfSelected();
            SelectedImage = GetImageByIndex((idx - 1 + count) % count);
        }

        private int ImagesCount()
        {
            if (Tour?.Images == null) return 0;
            if (Tour.Images is IList<ImageDTO> dtoList) return dtoList.Count;
            if (Tour.Images is IList<string> strList) return strList.Count;
            return 0;
        }

        private object GetImageByIndex(int index)
        {
            if (Tour?.Images == null) return new object();
            if (Tour.Images is IList<ImageDTO> dtoList) return dtoList[index];
            if (Tour.Images is IList<string> strList) return strList[index];
            return new object();
        }

        private int IndexOfSelected()
        {
            if (Tour?.Images == null || SelectedImage == null) return 0;

            if (Tour.Images is IList<ImageDTO> dtoList)
            {
                if (SelectedImage is ImageDTO img) { var i = dtoList.IndexOf(img); return i >= 0 ? i : 0; }
                return 0;
            }

            if (Tour.Images is IList<string> strList)
            {
                if (SelectedImage is string s) { var i = strList.IndexOf(s); return i >= 0 ? i : 0; }
                return 0;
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
