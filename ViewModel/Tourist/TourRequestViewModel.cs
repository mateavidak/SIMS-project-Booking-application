using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using System.Collections.ObjectModel;

namespace BookingApp.ViewModel.Tourist
{
    public class TourRequestViewModel : INotifyPropertyChanged
    {
        private bool _isSimpleToursSelected = true;
        private bool _isComplexToursSelected = false;

        public bool IsSimpleToursSelected
        {
            get => _isSimpleToursSelected;
            set
            {
                _isSimpleToursSelected = value;
                OnPropertyChanged();
                if (value)
                    IsComplexToursSelected = false;
            }
        }

        public bool IsComplexToursSelected
        {
            get => _isComplexToursSelected;
            set
            {
                _isComplexToursSelected = value;
                OnPropertyChanged();
                if (value)
                    IsSimpleToursSelected = false;
            }
        }

        // Kolekcije za Simple i Complex zahteve
        public ObservableCollection<TourRequestModel> SimpleRequests { get; set; }
        public ObservableCollection<TourRequestModel> ComplexRequests { get; set; }

        // Komande
        public ICommand StatisticsCommand { get; }
        public ICommand CreateNewCommand { get; }
        public ICommand SeeDetailsCommand { get; }

        // Reference na navigation ViewModel
        private NavigationWindowTouristViewModel _navigationViewModel;

        public TourRequestViewModel(NavigationWindowTouristViewModel navigationViewModel = null)
        {
            _navigationViewModel = navigationViewModel;

            // Inicijalizujte kolekcije
            SimpleRequests = new ObservableCollection<TourRequestModel>();
            ComplexRequests = new ObservableCollection<TourRequestModel>();

            // Inicijalizujte komande
            StatisticsCommand = new RelayCommand(ShowStatistics);
            CreateNewCommand = new RelayCommand(CreateNew);
            SeeDetailsCommand = new RelayCommand(SeeDetails);

            // Učitajte podatke
            LoadTourRequests();
        }

        private void ShowStatistics(object parameter)
        {
            // Implementirajte logiku za prikaz opštih statistika svih zahteva
            // TODO: Otvorite statistike za sve zahteve
        }

        private void SeeDetails(object parameter)
        {
            // Implementirajte logiku za prikaz detalja odabranog zahteva
            var request = parameter as TourRequestModel;
            // TODO: Otvorite detalje za odabrani zahtev
        }

        private void CreateNew(object parameter)
        {
            // Proverava koji tab je selektovan i otvara odgovarajući create view
            if (_navigationViewModel != null)
            {
                if (IsSimpleToursSelected)
                {
                    _navigationViewModel.OpenCreateTourRequest();
                }
                else if (IsComplexToursSelected)
                {
                    // TODO: Ovde ćete otvoriti Complex Tour Request view kada ga napravite
                    System.Windows.MessageBox.Show("Complex Tour Request creation will be implemented later.",
                        "Info", System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Information);
                }
            }
        }

        private void LoadTourRequests()
        {
            // TODO: Učitajte podatke iz servisa ili repozitorijuma
            // Privremeni test podaci:
            SimpleRequests.Add(new TourRequestModel
            {
                Description = "City Tour of Belgrade",
                City = "Belgrade",
                Country = "Serbia",
                Language = "English",
                NumberOfTourists = 4,
                StartDate = System.DateTime.Now.AddDays(10),
                EndDate = System.DateTime.Now.AddDays(12),
                Status = "Pending"
            });

            ComplexRequests.Add(new TourRequestModel
            {
                Description = "Multi-city Balkan Tour",
                City = "Belgrade",
                Country = "Serbia",
                Language = "English",
                NumberOfTourists = 6,
                StartDate = System.DateTime.Now.AddDays(20),
                EndDate = System.DateTime.Now.AddDays(30),
                Status = "Approved"
            });
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }

    // Model klasa za TourRequest
    public class TourRequestModel
    {
        public string Description { get; set; }
        public string City { get; set; }
        public string Country { get; set; }
        public string Language { get; set; }
        public int NumberOfTourists { get; set; }
        public System.DateTime StartDate { get; set; }
        public System.DateTime EndDate { get; set; }
        public string Status { get; set; } // "Pending", "Approved", "Expired"
    }
}