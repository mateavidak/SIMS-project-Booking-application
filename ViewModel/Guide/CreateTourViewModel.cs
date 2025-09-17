using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO;
using System.Windows;
using BookingApp.Domain.IRepositories;
using BookingApp.Domain.Models;
using BookingApp.Services;
using BookingApp.Services.DTO;

namespace BookingApp.ViewModel.Guide
{
    public class CreateTourViewModel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler PropertyChanged;

        private readonly TourCreationService _creationService;

        public User LoggedInUser { get; }
        public TourDTO Tour { get; } = new TourDTO();

        public ObservableCollection<string> Languages { get; } = new();
        public ObservableCollection<LocationDTO> Locations { get; } = new();

        private string _newKeyPointName;
        public string NewKeyPointName
        {
            get => _newKeyPointName;
            set { _newKeyPointName = value; OnPropertyChanged(nameof(NewKeyPointName)); AddKeyPointCommand?.RaiseCanExecuteChanged(); }
        }

        private DateTime? _selectedDate;
        public DateTime? SelectedDate
        {
            get => _selectedDate;
            set { _selectedDate = value; OnPropertyChanged(nameof(SelectedDate)); AddStartTimeCommand?.RaiseCanExecuteChanged(); }
        }

        private int _hourNumber;
        public int HourNumber
        {
            get => _hourNumber;
            set { _hourNumber = value; OnPropertyChanged(nameof(HourNumber)); AddStartTimeCommand?.RaiseCanExecuteChanged(); }
        }

        private int _minuteNumber;
        public int MinuteNumber
        {
            get => _minuteNumber;
            set { _minuteNumber = value; OnPropertyChanged(nameof(MinuteNumber)); AddStartTimeCommand?.RaiseCanExecuteChanged(); }
        }
                
        public RelayCommand AddKeyPointCommand { get; }
        public RelayCommand AddStartTimeCommand { get; }
        public RelayCommand AddImagesCommand { get; }
        public RelayCommand CreateCommand { get; }
        public RelayCommand CancelCommand { get; }

        public CreateTourViewModel(User user)
        {
            LoggedInUser = user ?? throw new ArgumentNullException(nameof(user));

            _creationService = new TourCreationService(Injector.Injector.CreateInstance<ITourRepository>());

            Tour.GuideId = user.Id;

            var langPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Resources", "Data", "languages.csv");
            foreach (var lang in _creationService.LoadLanguages(langPath))
                Languages.Add(lang);

            var locationRepo = Injector.Injector.CreateInstance<ILocationRepository>();
            foreach (var loc in locationRepo.GetAll())
            {
                Locations.Add(new LocationDTO
                {
                    Id = loc.Id,
                    City = loc.City,
                    Country = loc.Country
                });
            }

            AddKeyPointCommand = new RelayCommand(AddKeyPoint_Execute, () => !string.IsNullOrWhiteSpace(NewKeyPointName));
            AddStartTimeCommand = new RelayCommand(AddStartTime_Execute, Can_AddStartTime);
            AddImagesCommand = new RelayCommand(AddImages_Execute);
            CreateCommand = new RelayCommand(Create_Execute);
            CancelCommand = new RelayCommand(() => RequestClose?.Invoke());
        }

        private bool Can_AddStartTime()
        {
            return SelectedDate.HasValue
                   && HourNumber >= 0 && HourNumber <= 23
                   && MinuteNumber >= 0 && MinuteNumber <= 59;
        }

        private void AddKeyPoint_Execute()
        {
            _creationService.AddKeyPoint(Tour, NewKeyPointName?.Trim());
            NewKeyPointName = string.Empty;
        }

        private void AddStartTime_Execute()
        {
            if (!SelectedDate.HasValue) return;

            var dt = SelectedDate.Value.Date.AddHours(HourNumber).AddMinutes(MinuteNumber);
            _creationService.AddStartTime(Tour, dt);

            SelectedDate = null;
            HourNumber = 0;
            MinuteNumber = 0;
        }

        private void AddImages_Execute()
        {
            var dialog = new Microsoft.Win32.OpenFileDialog
            {
                Multiselect = true,
                Filter = "Image Files (*.jpg;*.jpeg;*.png)|*.jpg;*.jpeg;*.png"
            };
            if (dialog.ShowDialog() == true)
            {
                _creationService.AddImages(Tour, dialog.FileNames, "../../Resources/Images/Guide");
            }
        }

        private void Create_Execute()
        {
            if (!_creationService.IsTourValid(Tour, out var error))
            {
                MessageBox.Show(error, "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                _ = _creationService.CreateTour(Tour);
                RequestClose?.Invoke();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error creating tour: {ex.Message}", "Error",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        public event Action RequestClose;

        protected void OnPropertyChanged(string name)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}
