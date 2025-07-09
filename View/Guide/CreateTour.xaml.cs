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
using BookingApp.DTO;
using BookingApp.Model;
using BookingApp.Repository;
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
        public ObservableCollection<Model.Image> Images { get; set; } = new();

        public DateTime? NoviDatumTermina { get; set; } // koristi se za DatePicker


        public User LoggedInUser { get; set; }

        public Tour SelectedTour { get; set; }

        private readonly TourRepository _tourRepository;

        public TourDTO Tour { get; set; } = new TourDTO();



        public CreateTour(User user)
        {
            InitializeComponent();
            Tour.GuideId = user.Id;

            DataContext = Tour;
            LoggedInUser = user;
            _tourRepository = new TourRepository();

        }


        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
        private void Cancel(object sender, RoutedEventArgs e)
        {
            Close();
        }
        private void AddStartTime_Click(object sender, RoutedEventArgs e)
        {
            if (DatumPicker.SelectedDate.HasValue)
            {
                Tour.TourStartTimes.Add(new TourStartTime(DatumPicker.SelectedDate.Value));
                DatumPicker.SelectedDate = null;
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
                    string relativePath = System.IO.Path.Combine("Resources", "Images", fileName);
                    Tour.Images.Add(new Model.Image { Path = relativePath });
                }
            }
        }


        private void Add_Click(object sender, RoutedEventArgs e)
        {
            if (!Tour.IsValid)
            {
                MessageBox.Show("Please fill in all required fields correctly.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var locationRepo = new LocationRepository();
            var timeRepo = new TourStartTimeRepository();
            var keyRepo = new KeyPointRepository();
            var imageRepo = new ImageRepository();

            var savedLocation = locationRepo.Save(Tour.Location);

            var newTour = new Tour(
                Tour.Name1,
                savedLocation,
                Tour.Description,
                Tour.Language,
                Tour.MaxTourists,
                new List<KeyPoint>(),
                Tour.DurationHours,
                Tour.GuideId,
                new List<TourStartTime>(),
                new List<Model.Image>()
            );

            var savedTour = _tourRepository.Save(newTour);
            int tourId = savedTour.Id;

            // KeyPoints
            foreach (var kp in Tour.KeyPoints)
            {
                kp.TourId = tourId;
                var savedKp = keyRepo.Save(kp);
                savedTour.Keypoints.Add(savedKp);
            }

            // Start times
            foreach (var t in Tour.TourStartTimes)
            {
                //t.TourId = tourId;
                var savedTime = timeRepo.Save(t);
                savedTour.TourStartTimes.Add(savedTime);
            }

            // Images
            foreach (var img in Tour.Images)
            {
                //img.TourId = tourId;
                var savedImg = imageRepo.Save(img);
                savedTour.Images.Add(savedImg);
            }

            _tourRepository.Update(savedTour);
            GuideMainWindow.Tours.Add(savedTour);
            Close();
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void NotifyPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
