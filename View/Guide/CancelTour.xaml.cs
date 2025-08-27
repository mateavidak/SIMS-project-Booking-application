using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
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
using BookingApp.Domain.Models;

namespace BookingApp.View.Guide
{
    /// <summary>
    /// Interaction logic for CancelTour.xaml
    /// </summary>
    public partial class CancelTour : Window
    {
        public TourStartTime SelectedStart { get; private set; }

        public CancelTour(List<TourStartTime> startTimes)
        {
            InitializeComponent();
            StartTimesListBox.ItemsSource = startTimes;
            StartTimesListBox.DisplayMemberPath = "DateStart";
        }
        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            if (StartTimesListBox.SelectedItem == null)
            {
                MessageBox.Show("Please select a start date.");
                return;
            }

            SelectedStart = (TourStartTime)StartTimesListBox.SelectedItem;
            this.DialogResult = true;
            this.Close();
        }

        private void Close_Click(object sender, RoutedEventArgs e)
        {
            this.DialogResult = false;
            this.Close();
        }
    }
}
