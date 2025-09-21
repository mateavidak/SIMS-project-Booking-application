using BookingApp.Domain.Models;
using BookingApp.Services;
using BookingApp.ViewModel.Guide;
using BookingApp.ViewModel.Tourist;
using Microsoft.Win32;
using System;
using System.Collections.ObjectModel;
using System.IO;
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

        public ICommand AddImageCommand { get; }
        public ICommand SubmitRatingCommand { get; }

        public AccommodationRatingViewModel(AccommodationReservation reservation, AccommodationRatingService ratingService, Page page)
        {
            _reservation = reservation ?? throw new ArgumentNullException(nameof(reservation));
            _ratingService = ratingService ?? throw new ArgumentNullException(nameof(ratingService));
            _page = page ?? throw new ArgumentNullException(nameof(page));

            AddImageCommand = new RelayCommand<object?>(_ => AddImage());
            SubmitRatingCommand = new RelayCommand<object?>(_ => SubmitRating());
        }

        private void AddImage()
        {
            OpenFileDialog openFileDialog = new OpenFileDialog
            {
                Title = "Select an image",
                Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp",
                InitialDirectory = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Resources", "Images", "Guest")
            };

            if (openFileDialog.ShowDialog() == true)
            {
                string absolutePath = openFileDialog.FileName;

                string baseDir = AppDomain.CurrentDomain.BaseDirectory;
                string relativePath = absolutePath.StartsWith(baseDir)
                    ? absolutePath.Substring(baseDir.Length)
                    : absolutePath;

                ImagePaths.Add(relativePath);
            }
        }

        private void SubmitRating()
        {
            if (Cleanliness == 0 || OwnerCorrectness == 0)
            {
                MessageBox.Show("Please select both ratings.");
                return;
            }

            _ratingService.AddRating(_reservation, Cleanliness, OwnerCorrectness, Comment, new System.Collections.Generic.List<string>(ImagePaths));

            MessageBox.Show("Rating submitted successfully!");

            if (_page.NavigationService != null && _page.NavigationService.CanGoBack)
                _page.NavigationService.GoBack();
        }
    }
}
