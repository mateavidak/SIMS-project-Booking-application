using BookingApp.Domain.Models;
using BookingApp.Repositories;
using BookingApp.ViewModel; // Za RelayCommand
using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Input;

namespace BookingApp.ViewModel.Tourist
{
    public class TourReviewViewModel : INotifyPropertyChanged
    {
        private readonly TourReservation _reservation;
        private readonly TourReviewRepository _reviewRepo = new();
        private readonly ImageRepository _imageRepo = new();
        private readonly NavigationWindowTouristViewModel _navigationViewModel;

        public string TourName => _reservation?.TourName ?? "Unknown Tour";
        public string Location => _reservation?.Tour?.Location?.ToString() ?? "Unknown";
        public string Duration => $"{_reservation?.Tour?.DurationHours ?? 0}h";
        public string MaxPeople => _reservation?.Tour?.MaxTourists.ToString() ?? "0";

        // Rating properties
        private string _guideKnowledge = "";
        public string GuideKnowledge
        {
            get => _guideKnowledge;
            set { _guideKnowledge = value; OnPropertyChanged(); }
        }

        private string _guideLanguage = "";
        public string GuideLanguage
        {
            get => _guideLanguage;
            set { _guideLanguage = value; OnPropertyChanged(); }
        }

        private string _tourInterest = "";
        public string TourInterest
        {
            get => _tourInterest;
            set { _tourInterest = value; OnPropertyChanged(); }
        }

        private string _comment = "Comment here";
        public string Comment
        {
            get => _comment;
            set { _comment = value; OnPropertyChanged(); }
        }

        // Tour Images Carousel properties
        public ObservableCollection<Image> TourImages { get; }

        private int _currentTourImageIndex = 0;
        public int CurrentTourImageIndex
        {
            get => _currentTourImageIndex;
            set
            {
                if (TourImages.Count > 0)
                {
                    _currentTourImageIndex = Math.Max(0, Math.Min(TourImages.Count - 1, value));
                    OnPropertyChanged();
                    OnPropertyChanged(nameof(CurrentTourImage));
                    OnPropertyChanged(nameof(TourImageCounterText));
                }
            }
        }

        public string CurrentTourImage => TourImages.Count > 0 ? TourImages[CurrentTourImageIndex].Path : "../../Resources/Images/default_tour.jpg";
        public string TourImageCounterText => TourImages.Count > 0 ? $"{CurrentTourImageIndex + 1} / {TourImages.Count}" : "1 / 1";
        public bool HasMultipleTourImages => TourImages.Count > 1;

        // User Photos management properties
        public ObservableCollection<string> ImagePaths { get; } = new();

        private int _currentImageIndex = 0;
        public int CurrentImageIndex
        {
            get => _currentImageIndex;
            set
            {
                if (ImagePaths.Count > 0)
                {
                    _currentImageIndex = Math.Max(0, Math.Min(ImagePaths.Count - 1, value));
                    OnPropertyChanged();
                    OnPropertyChanged(nameof(CurrentImage));
                    OnPropertyChanged(nameof(ImageIndexDisplay));
                }
            }
        }

        public string CurrentImage => ImagePaths.Count > 0 ? $"{CurrentImageIndex + 1}. {Path.GetFileName(ImagePaths[CurrentImageIndex])}" : "No images added";
        public string ImageIndexDisplay => ImagePaths.Count > 0 ? $"{CurrentImageIndex + 1} / {ImagePaths.Count}" : "0 / 0";
        public bool HasImages => ImagePaths.Count > 0;

        // Tour completion check
        public bool CanReview => IsTourCompleted();
        public bool ShowWarning => !CanReview;

        // Commands for tour images carousel
        public ICommand PreviousTourImageCommand { get; }
        public ICommand NextTourImageCommand { get; }

        // Commands for user photos
        public ICommand AddPhotoCommand { get; }
        public ICommand RemoveCurrentImageCommand { get; }
        public ICommand PreviousImageCommand { get; }
        public ICommand NextImageCommand { get; }

        // General commands
        public ICommand FinishReviewCommand { get; }
        public ICommand CancelCommand { get; }

        public TourReviewViewModel(TourReservation reservation, NavigationWindowTouristViewModel navigationViewModel = null)
        {
            Console.WriteLine("Creating TourReviewViewModel...");

            _reservation = reservation ?? throw new ArgumentNullException(nameof(reservation));
            _navigationViewModel = navigationViewModel;

            // Initialize tour images
            TourImages = new ObservableCollection<Image>(_reservation?.Tour?.Images ?? new List<Image>());

            Console.WriteLine($"Tour: {TourName}, Location: {Location}");
            Console.WriteLine($"Tour has {TourImages.Count} images");

            // Initialize commands for tour images carousel
            PreviousTourImageCommand = new RelayCommand(_ => PreviousTourImage(), _ => HasMultipleTourImages);
            NextTourImageCommand = new RelayCommand(_ => NextTourImage(), _ => HasMultipleTourImages);

            // Initialize commands for user photos
            AddPhotoCommand = new RelayCommand(_ => AddPhoto());
            RemoveCurrentImageCommand = new RelayCommand(_ => RemoveCurrentImage(), _ => HasImages);
            PreviousImageCommand = new RelayCommand(_ => PreviousImage(), _ => HasImages);
            NextImageCommand = new RelayCommand(_ => NextImage(), _ => HasImages);

            // General commands
            FinishReviewCommand = new RelayCommand(_ => FinishReview(), _ => CanReview);
            CancelCommand = new RelayCommand(_ => Cancel());

            // Subscribe to collection changes for user photos
            ImagePaths.CollectionChanged += (s, e) =>
            {
                OnPropertyChanged(nameof(HasImages));
                OnPropertyChanged(nameof(CurrentImage));
                OnPropertyChanged(nameof(ImageIndexDisplay));
                if (ImagePaths.Count == 0) CurrentImageIndex = 0;
                CommandManager.InvalidateRequerySuggested();
            };

            Console.WriteLine("TourReviewViewModel created successfully");
        }

        // Tour images carousel methods
        private void PreviousTourImage()
        {
            if (HasMultipleTourImages && CurrentTourImageIndex > 0)
            {
                CurrentTourImageIndex--;
                Console.WriteLine($"Previous tour image: {CurrentTourImageIndex + 1}/{TourImages.Count}");
            }
        }

        private void NextTourImage()
        {
            if (HasMultipleTourImages && CurrentTourImageIndex < TourImages.Count - 1)
            {
                CurrentTourImageIndex++;
                Console.WriteLine($"Next tour image: {CurrentTourImageIndex + 1}/{TourImages.Count}");
            }
        }

        // Existing methods remain unchanged
        private bool IsTourCompleted()
        {
            // Za sada uvek dozvolji review za testiranje
            return true;
        }

        private void AddPhoto()
        {
            Console.WriteLine("AddPhoto called");

            if (!CanReview)
            {
                MessageBox.Show("You can only add photos to reviews for completed tours.",
                               "Tour Not Completed", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var dialog = new OpenFileDialog
            {
                Filter = "Images (*.jpg;*.jpeg;*.png;*.bmp)|*.jpg;*.jpeg;*.png;*.bmp",
                Multiselect = true,
                Title = "Select Images"
            };

            if (dialog.ShowDialog() == true)
            {
                foreach (string fileName in dialog.FileNames)
                {
                    if (!ImagePaths.Contains(fileName))
                    {
                        ImagePaths.Add(fileName);
                        Console.WriteLine($"Added image: {fileName}");
                    }
                }

                // Set current index to the last added image
                if (ImagePaths.Count > 0)
                {
                    CurrentImageIndex = ImagePaths.Count - 1;
                }
            }
        }

        private void RemoveCurrentImage()
        {
            if (HasImages)
            {
                string removedImage = ImagePaths[CurrentImageIndex];
                ImagePaths.RemoveAt(CurrentImageIndex);
                Console.WriteLine($"Removed image: {removedImage}");

                if (ImagePaths.Count > 0 && CurrentImageIndex >= ImagePaths.Count)
                {
                    CurrentImageIndex = ImagePaths.Count - 1;
                }
                else if (ImagePaths.Count == 0)
                {
                    CurrentImageIndex = 0;
                }
            }
        }

        private void PreviousImage()
        {
            if (HasImages && CurrentImageIndex > 0)
            {
                CurrentImageIndex--;
            }
        }

        private void NextImage()
        {
            if (HasImages && CurrentImageIndex < ImagePaths.Count - 1)
            {
                CurrentImageIndex++;
            }
        }

        private void FinishReview()
        {
            Console.WriteLine("FinishReview called");

            if (!CanReview)
            {
                MessageBox.Show("You can only review tours that have been completed.",
                               "Tour Not Completed", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // Validation
            if (!int.TryParse(GuideKnowledge, out int knowledgeRating) || knowledgeRating < 1 || knowledgeRating > 5 ||
                !int.TryParse(GuideLanguage, out int languageRating) || languageRating < 1 || languageRating > 5 ||
                !int.TryParse(TourInterest, out int interestRating) || interestRating < 1 || interestRating > 5)
            {
                MessageBox.Show("Please enter ratings between 1 and 5 for all categories.",
                               "Invalid Rating", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(Comment) || Comment.Trim() == "Comment here")
            {
                MessageBox.Show("Please enter a comment for your review.",
                               "Comment Required", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                // Simulacija čuvanja review-a
                var reviewPreview = $"REVIEW PREVIEW:\n\n" +
                                   $"Tour: {TourName}\n" +
                                   $"Knowledge: {knowledgeRating}/5\n" +
                                   $"Language: {languageRating}/5\n" +
                                   $"Interest: {interestRating}/5\n" +
                                   $"Comment: {Comment}\n" +
                                   $"Photos: {ImagePaths.Count}";

                var result = MessageBox.Show($"{reviewPreview}\n\nDo you want to save this review?",
                                           "Confirm Review", MessageBoxButton.YesNo, MessageBoxImage.Question);

                if (result == MessageBoxResult.Yes)
                {
                    Console.WriteLine("Review saved successfully");
                    MessageBox.Show("Review saved successfully! Thank you for your feedback.",
                                   "Success", MessageBoxButton.OK, MessageBoxImage.Information);

                    GoBack();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error saving review: {ex.Message}");
                MessageBox.Show($"Error saving review: {ex.Message}",
                               "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Cancel()
        {
            MessageBoxResult result = MessageBox.Show("Are you sure you want to cancel? All changes will be lost.",
                                                     "Confirm Cancel", MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                GoBack();
            }
        }

        private void GoBack()
        {
            Console.WriteLine("Going back to reservations...");

            if (_navigationViewModel != null)
            {
                _navigationViewModel.ReservationsCommand.Execute(null);
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}