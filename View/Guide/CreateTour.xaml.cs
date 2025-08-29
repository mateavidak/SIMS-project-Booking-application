using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using BookingApp.Domain.IRepositories;
using BookingApp.Domain.Models;
using BookingApp.Repositories;
using BookingApp.Services;
using BookingApp.Services.DTO;
using Microsoft.Win32;
using System.IO; 

namespace BookingApp.View.Guide
{
    /// <summary>
    /// Interaction logic for CreateTour.xaml
    /// </summary>
    public partial class CreateTour : Window
    {
        public User LoggedInUser { get; set; }
        public TourDTO Tour { get; set; } = new TourDTO();
        public ObservableCollection<string> Languages { get; } = new();
        private readonly TourCreationService _creationService;
        public CreateTour(User user)
        {
            InitializeComponent();
            Tour.GuideId = user.Id;
            DataContext = Tour;
            LoggedInUser = user;
            _creationService = new TourCreationService(Injector.Injector.CreateInstance<ITourRepository>());
            var csvPath = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"Resources", "Data", "languages.csv");
            foreach (var lang in _creationService.LoadLanguages(csvPath))
                Languages.Add(lang);
        }
        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
        private void AddStartTime_Click(object sender, RoutedEventArgs e)
        {
            if (!DatumPicker.SelectedDate.HasValue)
            {
                MessageBox.Show("Please select a date.", "Input Required", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (!int.TryParse(HourTextBox.Text, out var hour) || hour is < 0 or > 23)
            {
                MessageBox.Show("Hour must be an integer between 0 and 23.", "Invalid Hour", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            _creationService.AddStartTime(Tour, DatumPicker.SelectedDate.Value.AddHours(hour));
            DatumPicker.SelectedDate = null;
            HourTextBox.Text = string.Empty;
        }

        private void AddKeyPoint_Click(object sender, RoutedEventArgs e)
        {
            _creationService.AddKeyPoint(Tour, KeyPointInput.Text);
            KeyPointInput.Text = string.Empty;
        }

        private void AddImages_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new OpenFileDialog
            {
                Multiselect = true,
                Filter = "Image Files (*.jpg;*.jpeg;*.png)|*.jpg;*.jpeg;*.png"
            };
            if (dialog.ShowDialog() != true) return;

            _creationService.AddImages(Tour, dialog.FileNames, "../../Resources/Images/Guide");
        }

        private void Add_Click(object sender, RoutedEventArgs e)
        {
            if (!_creationService.IsTourValid(Tour, out var error))
            {
                MessageBox.Show(error, "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                _ = _creationService.CreateTour(Tour);
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error creating tour: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}
