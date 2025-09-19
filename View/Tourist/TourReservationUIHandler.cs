using BookingApp.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;

namespace BookingApp.View.Tourist
{
    public class TourReservationUIHandler
    {
        private readonly Window _owner;
        private readonly TextBox _firstNameTextBox;
        private readonly TextBox _lastNameTextBox;
        private readonly ComboBox _ageComboBox;
        private readonly ListBox _personListBox;

        public TourReservationUIHandler(Window owner,
                                        TextBox firstNameTextBox,
                                        TextBox lastNameTextBox,
                                        ComboBox ageComboBox,
                                        ListBox personListBox)
        {
            _owner = owner;
            _firstNameTextBox = firstNameTextBox;
            _lastNameTextBox = lastNameTextBox;
            _ageComboBox = ageComboBox;
            _personListBox = personListBox;
        }

        public void ShowMessage(string msg, string title = "Error", MessageBoxImage img = MessageBoxImage.Warning)
        {
            MessageBox.Show(msg, title, MessageBoxButton.OK, img);
        }

        public void ResetInputFields()
        {
            _firstNameTextBox.Text = _lastNameTextBox.Text = _ageComboBox.Text = "";
        }

        public void RefreshPersonList(List<Tourists> tourists)
        {
            _personListBox.ItemsSource = tourists
                .Select((t, i) => $"{i + 1}. {t.FirstName} {t.LastName}, {t.Age} years old")
                .ToList();
        }

        public void CloseWindow() => _owner.Close();
    }
}