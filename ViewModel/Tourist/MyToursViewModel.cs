using BookingApp.Domain.Models;
using BookingApp.Repositories;
using BookingApp.View.Tourist;
using BookingApp.ViewModel.Tourist;
using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Input;


namespace BookingApp.ViewModels
{
    public class MyToursViewModel : BaseViewModel
    {
        public ObservableCollection<MyTourCard> TourCards { get; } = new();

        // Komande
        public ICommand ReviewCommand { get; }
        public ICommand TrackCommand { get; }
        public ICommand CloseCommand { get; }

        // Zatvaranje prozora iz VM
        public Action CloseAction { get; set; }

        public MyToursViewModel()
        {
            ReviewCommand = new RelayCommand(param => Review(param));
            TrackCommand = new RelayCommand(param => Track(param));
            CloseCommand = new RelayCommand(_ => CloseWindow());

            LoadMyTours();
        }

        private void LoadMyTours()
        {
            var repository = new TourReservationRepository();
            var allReservations = repository.GetAll();

            var cards = allReservations.Select(r => new MyTourCard
            {
                TourName = r.TourName,
                ReservationDate = r.ReservationDate.ToString("dd.MM.yyyy HH:mm"),
                TouristName = r.Tourists.FirstOrDefault() is Tourists t
                    ? $"{t.FirstName} {t.LastName}"
                    : "Unknown",
                ImagePath = r.Tour.Images.FirstOrDefault()?.Path ?? "",
                OriginalReservation = r,
                IsFinished = r.Tour?.TourStartTimes.Any(ts => ts.Finished) == true
            });

            foreach (var c in cards)
                TourCards.Add(c);
        }
        private void Review(object param)
        {
            // param dolazi iz CommandParameter u UI-u
            if (param is MyTourCard card && card.IsFinished && card.OriginalReservation != null)
            {
                // Napravi ViewModel i prosledi mu rezervaciju
                var reviewVM = new TourReviewViewModel(card.OriginalReservation);

                // Kreiraj prozor (View) i postavi DataContext
                var reviewWindow = new BookingApp.View.Tourist.TourReviewView(card.OriginalReservation)
                {
                    DataContext = reviewVM,
                    WindowStartupLocation = WindowStartupLocation.CenterOwner
                };

                // Omogući ViewModel-u da zatvori prozor
                reviewVM.CloseAction = () => reviewWindow.Close();

                reviewWindow.ShowDialog();
            }
        }


        private void Track(object param)
        {
            if (param is MyTourCard card && card.OriginalReservation?.Tour != null)
            {
                var trackingWindow = new TourTrackingView(card.OriginalReservation.Tour);
                trackingWindow.WindowStartupLocation = WindowStartupLocation.CenterOwner;
                trackingWindow.ShowDialog();
            }
        }

        private void CloseWindow()
        {
            CloseAction?.Invoke();
        }
    }
}
