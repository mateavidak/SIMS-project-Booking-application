using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using BookingApp.Domain.Models;
using BookingApp.Services.DTO;

namespace BookingApp.View.Tourist
{
    public partial class AlternativeTours : Window
    {
        private List<Tour> alternativeTours;
        public Tour SelectedAlternativeTour { get; private set; }

        public AlternativeTours(Location lokacija, List<Tour> sveTure, Tour originalTour, int brojOsoba)
        {
            InitializeComponent();
            alternativeTours = sveTure
                .Where(t =>
                    t.Id != originalTour.Id &&
                    t.Location.City.Trim().ToLower() == lokacija.City.Trim().ToLower() &&
                    t.Location.Country.Trim().ToLower() == lokacija.Country.Trim().ToLower() &&
                    t.TourStartTimes.Any(st => st.EmptySpots >= brojOsoba)
                )
                .ToList();

            if (alternativeTours.Count == 0)
            {
                MessageBox.Show("Unfortunately, there are no available alternatives for this destination.",
                                "Notice", MessageBoxButton.OK, MessageBoxImage.Information);
                this.Close();
                return;
            }

            AlternativeTourList.ItemsSource = alternativeTours.Select(t => new TourDTO(t)).ToList();
        }

        private void Choose_Click(object sender, RoutedEventArgs e)
        {
            if (AlternativeTourList.SelectedItem is TourDTO izabranaDTO)
            {
                SelectedAlternativeTour = izabranaDTO.ToTour();
                DialogResult = true;
                Close();
            }
            else
            {
                MessageBox.Show("Please select an alternative tour.", "Warning", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void Cancel_Click(object sender, RoutedEventArgs e) => this.Close();
    }
}
