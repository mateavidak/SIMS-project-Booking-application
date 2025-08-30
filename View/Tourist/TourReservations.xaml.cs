using BookingApp.Domain.Models;
using BookingApp.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;

namespace BookingApp.View.Tourist
{
    public partial class TourReservations : Window
    {
        private readonly Tour selectedTour;
        private int numberOfPeople;
        private readonly List<Tourists> eneteredTourists = new();
        private readonly TourReservationViewService _service;
        private readonly List<Tour> allTours;


        public TourReservations(Tour tour, TourReservationViewService service)
        {
            InitializeComponent();
			selectedTour = tour;
            _service = service;
            allTours = new List<Tour>();
            InitUI();
        }


        public TourReservations(Tour newReservation, TourReservationViewService service, List<Tour> allTours)
        {
            InitializeComponent();
			selectedTour = newReservation;
            _service = service;
            this.allTours = allTours;
            InitUI();
        }

        private void InitUI()
        {
            TourNameTextBlock.Text = $"Selected tour: {selectedTour.Name}";
            AgeComboBox.ItemsSource = Enumerable.Range(1, 100).ToList();
            DateComboBox.ItemsSource = selectedTour.TourStartTimes;
            DateComboBox.DisplayMemberPath = "DateStart";
            DateComboBox.SelectedIndex = 0;
        }

        private void AddPerson_Click(object sender, RoutedEventArgs e)
        {
            if (!ValidateNumberOfPeople()) return;
            if (eneteredTourists.Count >= numberOfPeople) { Show("You have already entered all people."); return; }

            if (!CreateTourist(out Tourists turist)) return;

			eneteredTourists.Add(turist);
            RefreshPersonListBox();
            ResetInputFields();
        }

        private bool ValidateNumberOfPeople()
        {
            if (_service.ValidatePeopleCount(PeopleCountTextBox.Text, out numberOfPeople)) return true;
            Show("Please enter a valid number of people.");
            return false;
        }

        private bool CreateTourist(out Tourists turist)
        {
            turist = null;
            string name = FirstNameTextBox.Text.Trim();
            string surname = LastNameTextBox.Text.Trim();
            if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(surname))
            {
                Show("All fields must be filled.");
                return false;
            }

            if (!int.TryParse(AgeComboBox.Text, out int age) || age <= 0)
            {
                Show("Please enter a valid age.");
                return false;
            }

            turist = new Tourists
            {
                TouristId = _service.GenerateUniqueTouristId(),
                FirstName = name,
                LastName = surname,
                Age = age
            };
            return true;
        }

        private void ResetInputFields()
        {
            FirstNameTextBox.Text = LastNameTextBox.Text = AgeComboBox.Text = "";
        }

        private void ConfirmReservation_Click(object sender, RoutedEventArgs e)
        {
            if (!ValidateNumberOfPeople()) return;

            if (eneteredTourists.Count != numberOfPeople)
            {
                Show($"You have entered {eneteredTourists.Count} out of {numberOfPeople} people.");
                return;
            }

            var tourSartTime = DateComboBox.SelectedItem as TourStartTime;
            if (tourSartTime == null)
            {
                Show("Please select a tour time.");
                return;
            }

            if (tourSartTime.EmptySpots == 0)
            {
          
                var alternativeTours = _service.GetAlternativeTours(selectedTour.Location, selectedTour, numberOfPeople);

                if (!alternativeTours.Any())
                {
                    
                    MessageBox.Show(
                        "Tour is fully booked. No available alternatives for this destination.",
                        "Fully booked",
                        MessageBoxButton.OK,
                        MessageBoxImage.Information
                    );
                    return; 
                }

                var altWindow = new AlternativeTours(_service, selectedTour.Location, selectedTour, numberOfPeople)
                {
                    Owner = this,
                    WindowStartupLocation = WindowStartupLocation.CenterOwner
                };

                bool? result = altWindow.ShowDialog();

                if (result == true && altWindow.SelectedAlternativeTour != null)
                {
                    var newRes = new TourReservations(altWindow.SelectedAlternativeTour, _service)
                    {
                        Owner = this.Owner,
                        WindowStartupLocation = WindowStartupLocation.CenterOwner
                    };
                    this.Close();
                    newRes.Show();
                }

                return;
            }

            if (numberOfPeople > tourSartTime.EmptySpots)
            {
                MessageBoxResult izbor = MessageBox.Show(
                    $"Unfortunately, there are only {tourSartTime.EmptySpots} available spots.\nDo you want to change the number of people?",
                    "Limited capacity",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Warning
                );

                if (izbor == MessageBoxResult.Yes)
                    return;
                else
                {
                    this.Close();
                    return;
                }
            }

        
            var (success, message) = _service.ConfirmReservation(selectedTour, eneteredTourists, numberOfPeople, tourSartTime);
            Show(message, success ? "Confirmation" : "Error", success ? MessageBoxImage.Information : MessageBoxImage.Warning);

            if (success) Close();
        }

        private void RemovePerson_Click(object sender, RoutedEventArgs e)
        {
            if (PersonListBox.SelectedIndex >= 0)
            {
				eneteredTourists.RemoveAt(PersonListBox.SelectedIndex);
                RefreshPersonListBox();
            }
            else
            {
                Show("Please select a person to remove.");
            }
        }

        private void RefreshPersonListBox()
        {
            PersonListBox.ItemsSource = eneteredTourists
				.Select((t, i) => $"{i + 1}. {t.FirstName} {t.LastName}, {t.Age} years old")
                .ToList();
        }

        private void Show(string msg, string title = "Error", MessageBoxImage img = MessageBoxImage.Warning)
        {
            MessageBox.Show(msg, title, MessageBoxButton.OK, img);
        }

        private void Cancel_Click(object sender, RoutedEventArgs e) => Close();
    }
}
