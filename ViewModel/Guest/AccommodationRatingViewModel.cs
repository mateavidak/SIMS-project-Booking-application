using BookingApp.Domain.Models;
using BookingApp.Services;
using BookingApp.ViewModel.Guest;
using BookingApp.ViewModel.Guide;
using BookingApp.ViewModel.Tourist;
using System;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace BookingApp.View.Guest
{
    public class AccommodationRatingViewModel : BaseViewModel
    {
        private readonly AccommodationReservation _reservation;
        private readonly AccommodationRatingService _ratingService;
        private readonly Page _page;

        public ImageGalleryViewModel GalleryVM { get; }

        public string ApartmentName => _reservation.Accommodation.Name;
        public string LocationInfo => $"{_reservation.Accommodation.Location.City}, {_reservation.Accommodation.Location.Country}";
        public string DatesInfo => $"{_reservation.StartDate:dd.MM.yyyy} - {_reservation.EndDate:dd.MM.yyyy}";

        private int _cleanliness;
        public int Cleanliness
        {
            get => _cleanliness;
            set { _cleanliness = value; OnPropertyChanged(); }
        }

        private int _ownerCorrectness;
        public int OwnerCorrectness
        {
            get => _ownerCorrectness;
            set { _ownerCorrectness = value; OnPropertyChanged(); }
        }

        private string _comment;
        public string Comment
        {
            get => _comment;
            set { _comment = value; OnPropertyChanged(); }
        }

        public ObservableCollection<string> ImagePaths { get; set; } = new();     
        public ObservableCollection<string> AvailableImages { get; set; } = new(); 

        public ObservableCollection<string> CleanlinessStars { get; } = new ObservableCollection<string>(Enumerable.Repeat("☆", 5));
        public ObservableCollection<string> OwnerStars { get; } = new ObservableCollection<string>(Enumerable.Repeat("☆", 5));

        public ICommand SetCleanlinessCommand { get; }
        public ICommand SetOwnerCommand { get; }
        public ICommand AddImageCommand { get; }
        public ICommand AddFromGalleryCommand { get; }
        public ICommand RemoveImageCommand { get; }
        public ICommand SubmitRatingCommand { get; }
        public ICommand GoBackCommand { get; }
        public ICommand OpenDrawerCommand { get; }

        public AccommodationRatingViewModel(AccommodationReservation reservation, AccommodationRatingService ratingService, Page page)
        {
            _reservation = reservation ?? throw new ArgumentNullException(nameof(reservation));
            _ratingService = ratingService ?? throw new ArgumentNullException(nameof(ratingService));
            _page = page ?? throw new ArgumentNullException(nameof(page));

            AddImageCommand = new RelayCommand<object?>(_ => AddImage());
            AddFromGalleryCommand = new RelayCommand<string>(AddFromGallery);
            RemoveImageCommand = new RelayCommand<string>(RemoveImage);
            SubmitRatingCommand = new RelayCommand<object?>(_ => SubmitRating());

            SetCleanlinessCommand = new RelayCommand<object?>(starIndex =>
            {
                if (starIndex is int index)
                    SetCleanliness(index + 1); 
            });

            SetOwnerCommand = new RelayCommand<object?>(starIndex =>
            {
                if (starIndex is int index)
                    SetOwner(index + 1);
            });

            GoBackCommand = new RelayCommand<object?>(_ =>
            {
                if (_page.NavigationService != null && _page.NavigationService.CanGoBack)
                    _page.NavigationService.GoBack();
            });

            OpenDrawerCommand = new RelayCommand<object?>(_ =>
            {
                var window = Application.Current.MainWindow as MobileAppWindow;
                if (window != null)
                    window.OpenDrawer(); ; 
            });
            GalleryVM = new ImageGalleryViewModel(AddFromGallery);

            string imagesFolder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Resources", "Images", "Guest");
            if (Directory.Exists(imagesFolder))
            {
                foreach (var file in Directory.GetFiles(imagesFolder, "*.jpg"))
                {
                    string relativePath = $"pack://siteoforigin:,,,/Resources/Images/Guest/{Path.GetFileName(file)}";
                    AvailableImages.Add(relativePath);
                }
            }
        }

        private void AddImage()
        {
            var openFileDialog = new Microsoft.Win32.OpenFileDialog
            {
                Title = "Select an image",
                Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp"
            };

            if (openFileDialog.ShowDialog() == true)
            {
                string absolutePath = openFileDialog.FileName;
                string imagesFolder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Resources", "Images", "Guest");

                if (!Directory.Exists(imagesFolder))
                    Directory.CreateDirectory(imagesFolder);

                string fileName = Path.GetFileName(absolutePath);
                string destinationPath = Path.Combine(imagesFolder, fileName);

                if (!File.Exists(destinationPath))
                    File.Copy(absolutePath, destinationPath);

                string relativePath = $"pack://siteoforigin:,,,/Resources/Images/Guest/{fileName}";
                if (!AvailableImages.Contains(relativePath))
                    AvailableImages.Add(relativePath);

                ImagePaths.Add(relativePath);

            }
        }

        private void AddFromGallery(string imagePath)
        {
            if (!ImagePaths.Contains(imagePath))
                ImagePaths.Add(imagePath);
        }

        private void RemoveImage(string imagePath)
        {
            if (ImagePaths.Contains(imagePath))
                ImagePaths.Remove(imagePath);
        }

        private void SubmitRating()
        {
            if (Cleanliness == 0 || OwnerCorrectness == 0)
            {
                MessageBox.Show("Please select both ratings.");
                return;
            }

            _ratingService.AddRating(
                _reservation,
                Cleanliness,
                OwnerCorrectness,
                Comment,
                new System.Collections.Generic.List<string>(ImagePaths));

            MessageBox.Show("Rating submitted successfully!");

            if (_page.NavigationService != null && _page.NavigationService.CanGoBack)
                _page.NavigationService.GoBack();
        }

        private void SetCleanliness(int stars)
        {
            Cleanliness = stars;
            for (int i = 0; i < 5; i++)
                CleanlinessStars[i] = i < stars ? "★" : "☆";
        }

        private void SetOwner(int stars)
        {
            OwnerCorrectness = stars;
            for (int i = 0; i < 5; i++)
                OwnerStars[i] = i < stars ? "★" : "☆";
        }
    }
}
