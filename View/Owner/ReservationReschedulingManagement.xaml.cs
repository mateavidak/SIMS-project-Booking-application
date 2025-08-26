using BookingApp.Domain.Models;
using BookingApp.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace BookingApp.View.Owner
{
    public partial class ReservationReschedulingManagement : Window
    {
        private readonly User _owner;
        private readonly ReservationReschedulingRequestService _reschedulingService;
        private readonly AccommodationReservationService _reservationService;
        private ReservationReschedulingRequest _selectedRequest;

        public ReservationReschedulingManagement(
            User owner,
            ReservationReschedulingRequestService reschedulingService,
            AccommodationReservationService reservationService)
        {
            InitializeComponent();

            _owner = owner;
            _reschedulingService = reschedulingService;
            _reservationService = reservationService;

            LoadRequests();
        }

        private void LoadRequests()
        {
            var monthAgo = DateTime.Now.AddMonths(-1);

            var requests = _reschedulingService.GetRequestsForOwner(_owner.Id)
                .Where(r => r.CreatedAt >= monthAgo)
                .Select(r => new
                {
                    Request = r,
                    GuestUsername = r.Reservation.Guest.Username,
                    AccommodationName = r.Reservation.Accommodation.Name,
                    ReservationDates = $"{r.Reservation.StartDate:dd/MM/yyyy} - {r.Reservation.EndDate:dd/MM/yyyy}",
                    NewDates = $"{r.NewStartDate:dd/MM/yyyy} - {r.NewEndDate:dd/MM/yyyy}",
                    Availability = _reschedulingService.CheckAvailability(r) ? "Available" : "Not Available",
                    r.Status
                })
                .ToList();

            RequestsDataGrid.ItemsSource = requests;
        }


        private void AcceptButton_Click(object sender, RoutedEventArgs e)
        {
            dynamic selected = RequestsDataGrid.SelectedItem;
            if (selected == null) return;

            var request = selected.Request as ReservationReschedulingRequest;
            if (request == null) return;

            if (request.Status != "Pending")
            {
                MessageBox.Show("This request has already been processed.");
                return;
            }

            _reschedulingService.ApproveRequest(request);
            LoadRequests();
        }

        private void DeclineButton_Click(object sender, RoutedEventArgs e)
        {
            dynamic selected = RequestsDataGrid.SelectedItem;
            if (selected == null)
            {
                MessageBox.Show("Please select a request first!");
                return;
            }

            var request = selected.Request as ReservationReschedulingRequest;
            if (request == null) return;

            if (request.Status != "Pending")
            {
                MessageBox.Show("This request has already been processed.");
                return;
            }

            var commentWindow = new CommentWindow();
            bool? result = commentWindow.ShowDialog();

            if (result == true)
            {
                string comment = commentWindow.Comment;
                _reschedulingService.RejectRequest(request, comment);
                LoadRequests();
                AcceptButton.IsEnabled = false;
                DeclineButton.IsEnabled = false;
            }
        }


        private void RequestsDataGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            _selectedRequest = RequestsDataGrid.SelectedItem as ReservationReschedulingRequest;
            bool enableButtons = _selectedRequest != null && _selectedRequest.Status == "Pending";
            AcceptButton.IsEnabled = enableButtons;
            DeclineButton.IsEnabled = enableButtons;     
        }

    }
}
