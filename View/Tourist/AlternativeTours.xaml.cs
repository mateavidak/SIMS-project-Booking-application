using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using BookingApp.Domain.Models;
using BookingApp.Services;
using BookingApp.Services.DTO;

namespace BookingApp.View.Tourist
{
    public partial class AlternativeTours : Window
    {
        public Tour SelectedAlternativeTour { get; private set; }

        public AlternativeTours(TourReservationViewService service, Location lokacija, Tour originalTour, int numberOfPeople)
        {
            InitializeComponent();

            if (lokacija == null || originalTour == null || service == null)
            {
                MessageBox.Show("Invalid data for alternative tours.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                SelectedAlternativeTour = null;
                DialogResult = false; 
                return;
            }

            var alternativeTours = service.GetAlternativeTours(lokacija, originalTour, numberOfPeople);

            if (!alternativeTours.Any())
            {
                MessageBox.Show(
                    "Tour is fully booked. No available alternatives for this destination.",
                    "Notice",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information
                );

                AlternativeTourList.ItemsSource = new List<TourDTO>();
                ChooseButton.IsEnabled = false;
                return;
            }

           
            AlternativeTourList.ItemsSource = alternativeTours.Select(t => new TourDTO(t)).ToList();
        }

  
        private void Choose_Click(object sender, RoutedEventArgs e)
        {
            if (AlternativeTourList.SelectedItem is TourDTO selectedDTO)
            {
                SelectedAlternativeTour = selectedDTO.ToTour();
                DialogResult = true; 
                Close();
            }
            else
            {
                MessageBox.Show("Please select an alternative tour.", "Warning", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            SelectedAlternativeTour = null;
            DialogResult = false; 
            Close();
        }
    }
}
