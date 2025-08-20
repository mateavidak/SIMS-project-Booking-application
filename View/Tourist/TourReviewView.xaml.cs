using BookingApp.Domain.Models;
using BookingApp.Repositories;
using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows;

namespace BookingApp.View.Tourist
{
    /// <summary>
    /// Interaction logic for TourReviewView.xaml
    /// </summary>
    public partial class TourReviewView : Window
    {
        private readonly TourReservation _reservation;
        private readonly TourReviewRepository _reviewRepo = new();

        public TourReviewView(TourReservation reservation)
        {
            InitializeComponent();
            _reservation = reservation;
            LoadTourData();
        }

        private void LoadTourData()
        {
            TourNameText.Text = _reservation.TourName;
            LocationText.Text = _reservation.Tour.Location?.ToString() ?? "Unknown";
            DurationText.Text = $"{_reservation.Tour.DurationHours}h";
            MaxText.Text = _reservation.Tour.MaxTourists.ToString();
        }

        private void AddPhoto_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new OpenFileDialog();
            dialog.Filter = "Images (*.jpg;*.png)|*.jpg;*.png";
            if (dialog.ShowDialog() == true)
            {
                var repo = new ImageRepository();
                var image = repo.AddTouristImage(dialog.FileName); // koristi novu metodu
                ImageList.Items.Add(image.Id);
            }
        }

        private void Finish_Click(object sender, RoutedEventArgs e)
        {
            if (_reviewRepo.HasReview(_reservation.TourReservationId))
            {
                MessageBox.Show("You have already reviewed this tour.");
                return;
            }

            var review = new TourReview
            {
                TourReservationId = _reservation.TourReservationId,
                GuideKnowledge = (int)KnowledgeSlider.Value,
                GuideLanguage = (int)LanguageSlider.Value,
                TourInterest = (int)InterestSlider.Value,
                Comment = CommentBox.Text,
                ImageIds = ImageList.Items.Cast<int>().ToList()
            };

            _reviewRepo.Save(review);
            MessageBox.Show("Review saved successfully.");
            this.Close();
        }
    }
}