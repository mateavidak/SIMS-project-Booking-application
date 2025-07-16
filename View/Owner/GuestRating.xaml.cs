using BookingApp.DTO;
using BookingApp.Model;
using BookingApp.Repository;
using BookingApp.Repository.AccommodationRepositories;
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
using System.Xml.Linq;

namespace BookingApp.View.Owner
{
    public partial class GuestRating : Window
    {
        private readonly int _ownerId;
        private List<GuestReservationDisplayDTO> _reservations;

        public GuestRating(int ownerId)
        {
            InitializeComponent();
            _ownerId = ownerId;
            LoadReservations();
        }

        private void LoadReservations()
        {
            var reservationRepo = new AccommodationReservationRepository();
            var guestRatingRepository = new GuestRatingRepository();
            var today = DateTime.Now;

            var allReservations = reservationRepo.GetByOwnerId(_ownerId);

            _reservations = allReservations
                .Where(r =>
                    !guestRatingRepository.ExistsForReservation(r.Id) && 
                    r.EndDate < today && 
                    (today - r.EndDate).TotalDays <= 5 
                )
                .Select(r => new GuestReservationDisplayDTO
                {
                    ReservationId = r.Id,
                    GuestId = r.Guest.Id,
                    GuestUsername = r.Guest.Username,
                    AccommodationId = r.Accommodation.Id,
                    AccommodationName = r.Accommodation.Name,
                    OwnerId = _ownerId,
                    Period = $"{r.StartDate:dd.MM.yyyy} - {r.EndDate:dd.MM.yyyy}"
                })
                .ToList();

            ReservationComboBox.ItemsSource = _reservations;
        }


        private void SaveRating_Click(object sender, RoutedEventArgs e)
        {
            if (ReservationComboBox.SelectedItem is not GuestReservationDisplayDTO selected)
            {
                MessageBox.Show("Please select a reservation.");
                return;
            }

            int cleanliness = int.Parse(((ComboBoxItem)txtCleanliness.SelectedItem).Content.ToString());
            int ruleCompliance = int.Parse(((ComboBoxItem)txtRuleCompliance.SelectedItem).Content.ToString());
            string comment = txtComment.Text;

            var rating = new Model.GuestRating(
                selected.GuestId,
                _ownerId,
                selected.AccommodationId,
                selected.ReservationId,
                cleanliness,
                ruleCompliance,
                comment
            );

            var repo = new GuestRatingRepository();
            repo.Save(rating);

            MessageBox.Show("Guest successfully rated.");
            Close();
        }
    }
}