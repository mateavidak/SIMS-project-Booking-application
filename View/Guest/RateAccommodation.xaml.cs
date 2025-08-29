using BookingApp.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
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
using BookingApp.Services;
using Microsoft.Win32;

namespace BookingApp.View.Guest
{
    /// <summary>
    /// Interaction logic for RateAccommodation.xaml
    /// </summary>
    public partial class RateAccommodation : Window
    {
        private readonly AccommodationReservation _reservation;
        private readonly RateAccommodationService _ratingService;
        private readonly List<string> _imagePaths = new List<string>();

        public RateAccommodation(AccommodationReservation reservation, RateAccommodationService ratingService)
        {
            InitializeComponent();
            _reservation = reservation ?? throw new ArgumentNullException(nameof(reservation));
            _ratingService = ratingService ?? throw new ArgumentNullException(nameof(ratingService));
        }

        private void AddImage_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog
            {
                Title = "Select an image",
                Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp",
                InitialDirectory = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Resources", "Images", "Guest")
            };

            if (openFileDialog.ShowDialog() == true)
            {
                string absolutePath = openFileDialog.FileName;

                string baseDir = AppDomain.CurrentDomain.BaseDirectory;

                string relativePath;
                if (absolutePath.StartsWith(baseDir))
                {
                    relativePath = absolutePath.Substring(baseDir.Length);
                }
                else
                {
                    relativePath = absolutePath;
                }

                _imagePaths.Add(relativePath);
                ImagesListBox.Items.Add(relativePath);
            }
        }


        private void SubmitRating_Click(object sender, RoutedEventArgs e)
        {
            if (CleanlinessComboBox.SelectedItem == null || OwnerCorrectnessComboBox.SelectedItem == null)
            {
                MessageBox.Show("Please select both ratings.");
                return;
            }

            int cleanliness = int.Parse(((ComboBoxItem)CleanlinessComboBox.SelectedItem).Content.ToString());
            int ownerCorrectness = int.Parse(((ComboBoxItem)OwnerCorrectnessComboBox.SelectedItem).Content.ToString());
            string comment = CommentTextBox.Text;

            _ratingService.AddRating(_reservation, cleanliness, ownerCorrectness, comment, _imagePaths);

            MessageBox.Show("Rating submitted successfully!");
            this.Close();
        }
    }
}
