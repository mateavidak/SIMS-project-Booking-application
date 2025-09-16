using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO;
using System.Windows;
using BookingApp.Domain.IRepositories;
using BookingApp.Domain.Models;
using BookingApp.Services;
using BookingApp.Services.DTO;
using BookingApp.ViewModel.Guide; 
namespace BookingApp.ViewModel.Guide
{
    public class CreateTourViewModel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler PropertyChanged;

        private readonly TourCreationService _creationService;

        public User LoggedInUser { get; }
        public TourDTO Tour { get; } = new TourDTO();

        public ObservableCollection<string> Languages { get; } = new();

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

        private string _hourText;
        public string HourText
        {
            get => _hourText;
            set { _hourText = value; OnPropertyChanged(nameof(HourText)); AddStartTimeCommand?.RaiseCanExecuteChanged(); }
        }

        public MyICommand AddKeyPointCommand { get; }
        public MyICommand AddStartTimeCommand { get; }
        public MyICommand AddImagesCommand { get; }
        public MyICommand CreateCommand { get; }
        public MyICommand CancelCommand { get; }

        public CreateTourViewModel(User user)
        {
            LoggedInUser = user ?? throw new ArgumentNullException(nameof(user));

            _creationService = new TourCreationService(Injector.Injector.CreateInstance<ITourRepository>());

            Tour.GuideId = user.Id;

            var csvPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Resources", "Data", "languages.csv");
            foreach (var lang in _creationService.LoadLanguages(csvPath))
                Languages.Add(lang);

            AddKeyPointCommand = new MyICommand(AddKeyPoint_Execute, () => !string.IsNullOrWhiteSpace(NewKeyPointName));
            AddStartTimeCommand = new MyICommand(AddStartTime_Execute, Can_AddStartTime);
            AddImagesCommand = new MyICommand(AddImages_Execute);
            CreateCommand = new MyICommand(Create_Execute);
            CancelCommand = new MyICommand(() => RequestClose?.Invoke());
        }

        private bool Can_AddStartTime()
        {
            if (!SelectedDate.HasValue) return false;
            if (!int.TryParse(HourText, out var hour)) return false;
            return hour >= 0 && hour <= 23;
        }

        private void AddKeyPoint_Execute()
        {
            _creationService.AddKeyPoint(Tour, NewKeyPointName?.Trim());
            NewKeyPointName = string.Empty;
        }

        private void AddStartTime_Execute()
        {
            if (!SelectedDate.HasValue)
            {
                MessageBox.Show("Please select a date.", "Input Required", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (!int.TryParse(HourText, out var hour) || hour < 0 || hour > 23)
            {
                MessageBox.Show("Hour must be an integer between 0 and 23.", "Invalid Hour", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            _creationService.AddStartTime(Tour, SelectedDate.Value.AddHours(hour));
            SelectedDate = null;
            HourText = string.Empty;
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
