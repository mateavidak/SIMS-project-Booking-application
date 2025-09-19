using BookingApp.Domain.Models;
using BookingApp.ViewModel.Tourist;
using BookingApp.ViewModel.Tourist.Interfaces;
using BookingApp.ViewModels;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;

public class TourReservationUIHandlerMock : ITourReservationUIHandler
{
    private ObservableCollection<Tourists> _collection;

    public TourReservationUIHandlerMock(ObservableCollection<Tourists> collection)
    {
        _collection = collection;
    }

    public void RefreshTouristList(List<Tourists> people)
    {
        _collection.Clear();
        foreach (var p in people)
            _collection.Add(p);
    }

    public void ResetInputFields()
    {
        // VM već resetuje polja preko binding-a
    }

    public void ShowMessage(string message, string title = "Info", MessageBoxImage icon = MessageBoxImage.Information)
    {
        MessageBox.Show(message, title, MessageBoxButton.OK, icon);
    }

    public void CloseWindow()
    {
        // Zatvaranje ide preko CloseAction u VM
    }

    public void ShowAlternativeToursWindow(AlternativeToursViewModel viewModel)
    {
        // za mock može biti prazno
    }

    public void ShowTourReservationsWindow(TourReservationsViewModel viewModel)
    {
        // za mock može biti prazno
    }
}
