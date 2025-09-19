using BookingApp.Domain.Models;
using BookingApp.ViewModel.Tourist;
using BookingApp.ViewModels;
using System.Collections.Generic;

namespace BookingApp.ViewModel.Tourist.Interfaces
{
    public interface ITourReservationUIHandler
    {
        void RefreshTouristList(List<Tourists> tourists);
        void ResetInputFields();
        void ShowMessage(string message, string title = "Info", System.Windows.MessageBoxImage icon = System.Windows.MessageBoxImage.Information);
        void CloseWindow();
        void ShowAlternativeToursWindow(AlternativeToursViewModel viewModel);
        void ShowTourReservationsWindow(TourReservationsViewModel viewModel);
    }
}
