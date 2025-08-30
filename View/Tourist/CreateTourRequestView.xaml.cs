using BookingApp.Domain.Models;
using BookingApp.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;

namespace BookingApp.View.Tourist
{
    public partial class CreateTourRequestView : Window
    {
        private List<Person> enteredPeople = new();
        private int numberOfPeople;

        public CreateTourRequestView()
        {
            InitializeComponent();
            AgeComboBox.ItemsSource = Enumerable.Range(1, 100).ToList();
        }

        private void AddPerson_Click(object sender, RoutedEventArgs e)
        {
            if (!int.TryParse(NumberOfPeopleTextBox.Text, out numberOfPeople) || numberOfPeople <= 0)
            {
                MessageBox.Show("Please enter a valid number of people.", "Validation", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (enteredPeople.Count >= numberOfPeople)
            {
                MessageBox.Show("You have already entered all people.", "Validation", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            string firstName = FirstNameTextBox.Text.Trim();
            string lastName = LastNameTextBox.Text.Trim();

            if (string.IsNullOrWhiteSpace(firstName) || string.IsNullOrWhiteSpace(lastName))
            {
                MessageBox.Show("Please fill in all fields.", "Validation", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (!int.TryParse(AgeComboBox.Text, out int age) || age <= 0)
            {
                MessageBox.Show("Please enter a valid age.", "Validation", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            enteredPeople.Add(new Person
            {
                FirstName = firstName,
                LastName = lastName,
                Age = age
            });

            RefreshPersonList();
            FirstNameTextBox.Text = LastNameTextBox.Text = AgeComboBox.Text = "";
        }

        private void RefreshPersonList()
        {
            PersonListBox.ItemsSource = null;
            PersonListBox.ItemsSource = enteredPeople
                .Select((p, i) => $"{i + 1}. {p.FirstName} {p.LastName}, {p.Age} years old")
                .ToList();
        }

        private void SubmitButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (!int.TryParse(NumberOfPeopleTextBox.Text, out numberOfPeople) || numberOfPeople <= 0)
                {
                    MessageBox.Show("Please enter a valid number of people.", "Validation", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                if (enteredPeople.Count != numberOfPeople)
                {
                    MessageBox.Show($"You have entered {enteredPeople.Count} out of {numberOfPeople} people.", "Validation", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                if (StartDatePicker.SelectedDate == null || EndDatePicker.SelectedDate == null)
                {
                    MessageBox.Show("Please select both start and end dates.", "Validation", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                TourRequest newRequest = new TourRequest
                {
                    City = CityTextBox.Text,
                    Country = CountryTextBox.Text,
                    Description = DescriptionTextBox.Text,
                    Language = LanguageTextBox.Text,
                    NumberOfPeople = numberOfPeople,
                    StartDate = StartDatePicker.SelectedDate.Value,
                    EndDate = EndDatePicker.SelectedDate.Value,
                    PeopleInfo = new List<Person>(enteredPeople)
                };

                TourRequestRepository.AddRequest(newRequest);
                MessageBox.Show("Request created successfully!", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Exception", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}