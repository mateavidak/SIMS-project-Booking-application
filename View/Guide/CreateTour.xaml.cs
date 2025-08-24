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

namespace BookingApp.View.Guide
{
    /// <summary>
    /// Interaction logic for CreateTour.xaml
    /// </summary>
    public partial class CreateTour : Window
    {
        public ObservableCollection<TourStartTime> TourStartTimes { get; set; } = new();
        public ObservableCollection<KeyPoint> KeyPoints { get; set; } = new();
        public ObservableCollection<Domain.Models.Image> Images { get; set; } = new();


        public User LoggedInUser { get; set; }

        public Tour SelectedTour { get; set; }

        private readonly TourService _tourService;

        public TourDTO Tour { get; set; } = new TourDTO();



        public CreateTour(User user)
        {
            InitializeComponent();
            Tour.GuideId = user.Id;

            DataContext = Tour;
            LoggedInUser = user;
            _tourService = new TourService(Injector.Injector.CreateInstance<ITourRepository>());

        }


        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }

        private void AddStartTime_Click(object sender, RoutedEventArgs e)
        {
            if (DatumPicker.SelectedDate.HasValue && int.TryParse(HourTextBox.Text, out int hour))
            {
                if (hour >= 0 && hour <= 23)
                {
                    DateTime dateTime = DatumPicker.SelectedDate.Value.AddHours(hour);

                    Tour.TourStartTimes.Add(new TourStartTime(dateTime));

                    DatumPicker.SelectedDate = null;
                    HourTextBox.Text = string.Empty;
                }
                else
                {
                    MessageBox.Show("Hour must be between 0 and 23.",
                                    "Invalid Hour", MessageBoxButton.OK, MessageBoxImage.Warning);
                }
            }
            else
            {
                MessageBox.Show("Please select a date and enter a valid hour.",
                                "Input Required", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }



        private void AddKeyPoint_Click(object sender, RoutedEventArgs e)
        {
            string tekst = KeyPointInput.Text.Trim();

            if (!string.IsNullOrWhiteSpace(tekst))
            {
                var noviKeyPoint = new KeyPoint
                {
                    Name = tekst,
                    Order = Tour.KeyPoints.Count + 1
                };

                Tour.KeyPoints.Add(noviKeyPoint);
                KeyPointInput.Text = "";
            }
        }




        private void AddImages_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog dialog = new OpenFileDialog
            {
                Multiselect = true,
                Filter = "Image Files (*.jpg;*.jpeg;*.png)|*.jpg;*.jpeg;*.png"
            };

            if (dialog.ShowDialog() == true)
            {
                foreach (string fullPath in dialog.FileNames)
                {
                    string fileName = System.IO.Path.GetFileName(fullPath);
                    string relativePath = "../../Resources/Images/Guide/" + fileName;
                    Tour.Images.Add(new Domain.Models.Image { Path = relativePath });
                }
            }
        }


        private void Add_Click(object sender, RoutedEventArgs e)
        {
            if (Tour.KeyPoints.Count < 2)
            {
                MessageBox.Show("You must add at least two key points.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (!Tour.IsValid)
            {
                MessageBox.Show("Please fill in all required fields correctly.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                var savedTour = _tourService.CreateTour(Tour); 
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error creating tour: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void NotifyPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
