using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using System.Linq;

namespace BookingApp.ViewModel.Tourist
{
    public class CreateTourRequestViewModel : INotifyPropertyChanged
    {
        private readonly NavigationWindowTouristViewModel _navigationViewModel;

        // Basic request properties
        private string _city;
        private string _state;
        private string _language;
        private string _description;
        private DateTime? _startDate;
        private DateTime? _endDate;
        private string _numberOfPeople;

        // Person input properties
        private string _firstName;
        private string _lastName;
        private string _ageText;

        public string City
        {
            get => _city;
            set
            {
                _city = value;
                OnPropertyChanged();
            }
        }

        public string State
        {
            get => _state;
            set
            {
                _state = value;
                OnPropertyChanged();
            }
        }

        public string Language
        {
            get => _language;
            set
            {
                _language = value;
                OnPropertyChanged();
            }
        }

        public string Description
        {
            get => _description;
            set
            {
                _description = value;
                OnPropertyChanged();
            }
        }

        public DateTime? StartDate
        {
            get => _startDate;
            set
            {
                _startDate = value;
                OnPropertyChanged();
            }
        }


        public DateTime? EndDate
        {
            get => _endDate;
            set
            {
                _endDate = value;
                OnPropertyChanged();
            }

        }

        public string NumberOfPeople
        {
            get => _numberOfPeople;
            set
            {
                _numberOfPeople = value;
                OnPropertyChanged();
            }
        }

        public string FirstName
        {
            get => _firstName;
            set
            {
                _firstName = value;
                OnPropertyChanged();
            }
        }

        public string LastName
        {
            get => _lastName;
            set
            {
                _lastName = value;
                OnPropertyChanged();
            }
        }

        public string AgeText
        {
            get => _ageText;
            set
            {
                _ageText = value;
                OnPropertyChanged();
            }
        }

        // Collection of tourists
        public ObservableCollection<TouristInfo> Tourists { get; set; }

        // Commands
        public ICommand AddPersonCommand { get; }
        public ICommand RemovePersonCommand { get; }
        public ICommand CreateCommand { get; }
        public ICommand CancelCommand { get; }

        public CreateTourRequestViewModel(NavigationWindowTouristViewModel navigationViewModel)
        {
            _navigationViewModel = navigationViewModel;
            Tourists = new ObservableCollection<TouristInfo>();

            // Initialize commands
            AddPersonCommand = new RelayCommand(AddPerson, CanAddPerson);
            RemovePersonCommand = new RelayCommand(RemovePerson);
            CreateCommand = new RelayCommand(CreateRequest, CanCreateRequest);
            CancelCommand = new RelayCommand(Cancel);

            // Initialize default values
            StartDate = DateTime.Now.AddDays(7);
            EndDate = DateTime.Now.AddDays(14);

        }

        private bool CanAddPerson(object parameter)
        {
            return !string.IsNullOrWhiteSpace(FirstName) &&
                   !string.IsNullOrWhiteSpace(LastName) &&
                   int.TryParse(AgeText, out int age) && age > 0 && age < 150;
        }

        private void AddPerson(object parameter)
        {
            if (int.TryParse(AgeText, out int age))
            {
                var tourist = new TouristInfo
                {
                    FirstName = FirstName.Trim(),
                    LastName = LastName.Trim(),
                    Age = age,
                    DisplayIndex = Tourists.Count + 1
                };

                Tourists.Add(tourist);

                // Clear input fields
                FirstName = string.Empty;
                LastName = string.Empty;
                AgeText = string.Empty;

                // Update display indices
                UpdateDisplayIndices();

                // Update NumberOfPeople
                NumberOfPeople = Tourists.Count.ToString();
            }
        }

        private void RemovePerson(object parameter)
        {
            if (parameter is TouristInfo tourist && Tourists.Contains(tourist))
            {
                Tourists.Remove(tourist);
                UpdateDisplayIndices();
                NumberOfPeople = Tourists.Count.ToString();
            }
        }

        private void UpdateDisplayIndices()
        {
            for (int i = 0; i < Tourists.Count; i++)
            {
                Tourists[i].DisplayIndex = i + 1;
            }
        }

        private bool CanCreateRequest(object parameter)
        {
            return !string.IsNullOrWhiteSpace(City) &&
                   !string.IsNullOrWhiteSpace(State) &&
                   !string.IsNullOrWhiteSpace(Language) &&
                   !string.IsNullOrWhiteSpace(Description) &&
                   StartDate.HasValue &&
                   EndDate.HasValue &&
                   StartDate < EndDate &&
                   Tourists.Count > 0;
        }

        private void CreateRequest(object parameter)
        {
            // TODO: Implement actual creation logic
            // For now, just go back to requests view
            System.Windows.MessageBox.Show("Tour request created successfully!", "Success",
                System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Information);

            // Go back to requests view
            _navigationViewModel.RequestsCommand.Execute(null);
        }

        private void Cancel(object parameter)
        {
            // Go back to requests view without saving
            _navigationViewModel.RequestsCommand.Execute(null);
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }

    // Helper class for tourist information
    public class TouristInfo : INotifyPropertyChanged
    {
        private int _displayIndex;

        public string FirstName { get; set; }
        public string LastName { get; set; }
        public int Age { get; set; }

        public int DisplayIndex
        {
            get => _displayIndex;
            set
            {
                _displayIndex = value;
                OnPropertyChanged();
            }
        }

        public string FullInfo => $"{FirstName}, {LastName}, {Age}";

        public event PropertyChangedEventHandler PropertyChanged;

        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

    }
}