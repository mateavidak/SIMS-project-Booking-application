// BookingApp.ViewModel.Tourist.Wizard/TourWizardViewModel.cs

using BookingApp.ViewModel;
using System.Windows.Input;
using System.Windows.Controls;
using BookingApp.View.Tourist;
using BookingApp.View.Tourist.Wizard;
using BookingApp.Domain.Models;

namespace BookingApp.ViewModel.Tourist.Wizard
{
    public class TourWizardViewModel
    {
        private readonly NavigationWindowTouristViewModel _parentViewModel;

        public ICommand GoToSearchCommand { get; }
        public ICommand GoToReservationsCommand { get; }
        public ICommand GoToRequestsCommand { get; }
        public ICommand FinishWizardCommand { get; }
        public ICommand NextStepCommand { get; }

        public TourWizardViewModel() { } // Za XAML dizajner

        public TourWizardViewModel(NavigationWindowTouristViewModel parentViewModel)
        {
            _parentViewModel = parentViewModel;

            // Komande za navigaciju unutar Wizar-a
            NextStepCommand = new RelayCommand(p => NextStep(p));
            FinishWizardCommand = new RelayCommand(_ => FinishWizard());

            // Komande za prelazak na stvarne View-ove iz StartView-a (ako se klikne)
            // BITNO: Moramo znati tačan tip konstruktora za TourSearchView, MyTours i TourRequestView

            // GoToSearchCommand: Zadržano originalno jer ne znamo konstruktor TourSearchView.
            GoToSearchCommand = new RelayCommand(_ => GoToView(new TourSearchView(_parentViewModel.CurrentUser, _parentViewModel)));

            // FIX za CS1503: Prosleđujemo NavigationWindowTouristViewModel (_parentViewModel)
            // umesto User objekta, jer to očekuje konstruktor klase MyTours.
            GoToReservationsCommand = new RelayCommand(_ => GoToView(new MyTours(_parentViewModel)));

            // FIX za CS1503: Prosleđujemo NavigationWindowTouristViewModel (_parentViewModel)
            // umesto User objekta, jer to očekuje konstruktor klase TourRequestView.
            GoToRequestsCommand = new RelayCommand(_ => GoToView(new TourRequestView(_parentViewModel)));
        }

        // Metoda za navigaciju: Prima View ime i prebacuje CurrentView
        private void NextStep(object parameter)
        {
            if (parameter is string stepName)
            {
                UserControl nextView = null;
                switch (stepName)
                {
                    case "Start": // Iz TourWizardStartView ide na Korak 1
                        // Novi konstruktor: prosledjujemo Navigation VM da bi se omogucila dalja navigacija.
                        nextView = new TourWizardReservationsView(_parentViewModel);
                        break;
                    case "Reservations": // Iz Koraka 1 ide na Korak 2
                        nextView = new TourWizardRequestsView(_parentViewModel);
                        break;
                    case "Requests": // Iz Koraka 2 ide na Završetak
                        // Nema potrebe za posebnim finish view-om, idemo na FinishWizard
                        FinishWizard();
                        return;
                    default:
                        // Prikazuje se poruka o grešci ako je pogrešan parametar
                        System.Windows.MessageBox.Show("Neispravan korak Wizar-a.", "Greška", System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Error);
                        return;
                }

                if (nextView != null)
                {
                    _parentViewModel.CurrentView = nextView;
                }
            }
        }

        private void GoToView(UserControl targetView)
        {
            // Odlazak na stvarni View iz aplikacije (prekida Wizard)
            _parentViewModel.CurrentView = targetView;
        }

        private void FinishWizard()
        {
            _parentViewModel.OpenHome();
            System.Windows.MessageBox.Show("Wizard je završen. Sada možete početi sa korišćenjem aplikacije! Srećno putovanje!", "Wizard Završen", System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Asterisk);
        }
    }
}