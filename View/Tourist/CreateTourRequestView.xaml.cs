using BookingApp.Domain.Models;
using BookingApp.Repositories;
using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;

namespace BookingApp.View.Tourist
{
    public partial class CreateTourRequestView : Window
    {
        public CreateTourRequestView()
        {
            InitializeComponent();
        }

        private void SubmitButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                TourRequest newRequest = new TourRequest
                {
                    City = CityTextBox.Text,
                    Country = CountryTextBox.Text,
                    Description = DescriptionTextBox.Text,
                    Language = LanguageTextBox.Text,
                    NumberOfPeople = int.Parse(NumberOfPeopleTextBox.Text),
                    StartDate = StartDatePicker.SelectedDate.Value,
                    EndDate = EndDatePicker.SelectedDate.Value,
                    PeopleInfo = new List<Tourists>() // sada koristi Tourists
                };

                var requestRepo = new TourRequestRepository();
                requestRepo.Save(newRequest);

                MessageBox.Show("Zahtev kreiran!");
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Greška: " + ex.Message);
            }
        }


    }
}