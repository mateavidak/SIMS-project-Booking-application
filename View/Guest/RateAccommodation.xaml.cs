using BookingApp.Domain.Models;
using BookingApp.Repositories;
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

namespace BookingApp.View.Guest
{
    /// <summary>
    /// Interaction logic for RateAccommodation.xaml
    /// </summary>
    public partial class RateAccommodation : Window
    {
        private readonly AccommodationReservation _reservation;
        private readonly List<string> _imagePaths = new List<string>();

        public RateAccommodation(AccommodationReservation reservation)
        {
            InitializeComponent();
            _reservation = reservation;
        }

        private void AddImage_Click(object sender, RoutedEventArgs e)
        {
            string path = ImagePathTextBox.Text.Trim();
            if (!string.IsNullOrWhiteSpace(path))
            {
                _imagePaths.Add(path);
                ImagesListBox.Items.Add(path);
                ImagePathTextBox.Clear();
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

            var repository = new AccommodationRatingRepository();
            int newId = repository.GetAll().Count + 1;

            var rating = new AccommodationRating(
                newId,
                _reservation.Accommodation,
                _reservation.Guest,
                cleanliness,
                ownerCorrectness,
                comment,
                _imagePaths
            );

            repository.Add(rating);
            MessageBox.Show("Rating submitted successfully!");
            this.Close();
        }
    }
}
