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
        private readonly Tour selektovanaTura;
        private int brojOsoba;
        private readonly List<Tourists> uneseniTuristi = new();
        private readonly TourReservationViewService _service;
        private readonly List<Tour> sveTure;


        public TourReservations(Tour tura, TourReservationViewService service)
        {
            InitializeComponent();
            selektovanaTura = tura;
            _service = service;
            sveTure = new List<Tour>(); // prazna lista ako nije prosleđena
            InitUI();
        }


        public TourReservations(Tour tura, TourReservationViewService service, List<Tour> sveTure)
        {
            InitializeComponent();
            selektovanaTura = tura;
            _service = service;
            this.sveTure = sveTure;
            InitUI();
        }

        private void InitUI()
        {
            TourNameTextBlock.Text = $"Selected tour: {selektovanaTura.Name}";
            AgeComboBox.ItemsSource = Enumerable.Range(1, 100).ToList();
            DateComboBox.ItemsSource = selektovanaTura.TourStartTimes;
            DateComboBox.DisplayMemberPath = "DateStart";
            DateComboBox.SelectedIndex = 0;
        }

        private void AddPerson_Click(object sender, RoutedEventArgs e)
        {
            if (!ValidacijaBrojaOsoba()) return;
            if (uneseniTuristi.Count >= brojOsoba) { Show("You have already entered all people."); return; }

            if (!KreirajTuristu(out Tourists turist)) return;

            uneseniTuristi.Add(turist);
            OsveziPersonListBox();
            ResetInputFields();
        }

        private bool ValidacijaBrojaOsoba()
        {
            if (_service.ValidatePeopleCount(PeopleCountTextBox.Text, out brojOsoba)) return true;
            Show("Please enter a valid number of people.");
            return false;
        }

        private bool KreirajTuristu(out Tourists turist)
        {
            turist = null;
            string ime = FirstNameTextBox.Text.Trim();
            string prezime = LastNameTextBox.Text.Trim();
            if (string.IsNullOrWhiteSpace(ime) || string.IsNullOrWhiteSpace(prezime))
            {
                Show("All fields must be filled.");
                return false;
            }

            if (!int.TryParse(AgeComboBox.Text, out int godine) || godine <= 0)
            {
                Show("Please enter a valid age.");
                return false;
            }

            turist = new Tourists
            {
                TouristId = _service.GenerateUniqueTouristId(),
                FirstName = ime,
                LastName = prezime,
                Age = godine
            };
            return true;
        }

        private void ResetInputFields()
        {
            FirstNameTextBox.Text = LastNameTextBox.Text = AgeComboBox.Text = "";
        }

        private void ConfirmReservation_Click(object sender, RoutedEventArgs e)
        {
            if (!ValidacijaBrojaOsoba()) return;

            if (uneseniTuristi.Count != brojOsoba)
            {
                Show($"You have entered {uneseniTuristi.Count} out of {brojOsoba} people.");
                return;
            }

            var termin = DateComboBox.SelectedItem as TourStartTime;
            if (termin == null)
            {
                Show("Please select a tour time.");
                return;
            }

            if (termin.EmptySpots == 0)
            {
                // Dohvati alternativne ture
                var alternativeTours = _service.GetAlternativeTours(selektovanaTura.Location, selektovanaTura, brojOsoba);

                if (!alternativeTours.Any())
                {
                    // Nema alternativa → samo obavesti korisnika
                    MessageBox.Show(
                        "Tour is fully booked. No available alternatives for this destination.",
                        "Fully booked",
                        MessageBoxButton.OK,
                        MessageBoxImage.Information
                    );
                    return; // ostani u trenutnom prozoru
                }

                // Ima alternative → otvori AlternativeTours prozor
                var altWindow = new AlternativeTours(_service, selektovanaTura.Location, selektovanaTura, brojOsoba)
                {
                    Owner = this,
                    WindowStartupLocation = WindowStartupLocation.CenterOwner
                };

                bool? result = altWindow.ShowDialog();

                if (result == true && altWindow.SelectedAlternativeTour != null)
                {
                    var nova = new TourReservations(altWindow.SelectedAlternativeTour, _service)
                    {
                        Owner = this.Owner,
                        WindowStartupLocation = WindowStartupLocation.CenterOwner
                    };
                    this.Close();
                    nova.Show();
                }

                return;
            }

            if (brojOsoba > termin.EmptySpots)
            {
                MessageBoxResult izbor = MessageBox.Show(
                    $"Unfortunately, there are only {termin.EmptySpots} available spots.\nDo you want to change the number of people?",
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

            // Potvrdi rezervaciju
            var (success, message) = _service.ConfirmReservation(selektovanaTura, uneseniTuristi, brojOsoba, termin);
            Show(message, success ? "Confirmation" : "Error", success ? MessageBoxImage.Information : MessageBoxImage.Warning);

            if (success) Close();
        }

        private void RemovePerson_Click(object sender, RoutedEventArgs e)
        {
            if (PersonListBox.SelectedIndex >= 0)
            {
                uneseniTuristi.RemoveAt(PersonListBox.SelectedIndex);
                OsveziPersonListBox();
            }
            else
            {
                Show("Please select a person to remove.");
            }
        }

        private void OsveziPersonListBox()
        {
            PersonListBox.ItemsSource = uneseniTuristi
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
