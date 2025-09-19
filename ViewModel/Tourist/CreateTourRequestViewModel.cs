using BookingApp.Domain.Models;
using BookingApp.Repositories;
using BookingApp.ViewModel.Tourist;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;

namespace BookingApp.ViewModel.Tourist
{
    public class CreateTourRequestViewModel : BaseViewModel
    {
        public string City { get; set; }
        public string Country { get; set; }
        public string Description { get; set; }
        public string Language { get; set; }

        private int _numberOfPeople;
        public int NumberOfPeople
        {
            get => _numberOfPeople;
            set
            {
                _numberOfPeople = value;
                OnPropertyChanged();
            }
        }

        public ObservableCollection<Person> EnteredPeople { get; } = new();

        
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public int? Age { get; set; }

        public List<int> AgeOptions { get; } = Enumerable.Range(1, 100).ToList();

       
        public ICommand AddPersonCommand { get; }
        public ICommand SubmitCommand { get; }
        public ICommand RemovePersonCommand { get; }

        
        public Action CloseAction { get; set; }

        public CreateTourRequestViewModel()
        {
            AddPersonCommand = new RelayCommand(_ => AddPerson());
            SubmitCommand = new RelayCommand(_ => Submit());
            RemovePersonCommand = new RelayCommand(param => RemovePerson(param));
        }

        private void AddPerson()
        {
            if (NumberOfPeople <= 0)
            {
                MessageBox.Show("Please enter a valid number of people.", "Validation", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (EnteredPeople.Count >= NumberOfPeople)
            {
                MessageBox.Show("You have already entered all people.", "Validation", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            if (string.IsNullOrWhiteSpace(FirstName) || string.IsNullOrWhiteSpace(LastName) || Age == null || Age <= 0)
            {
                MessageBox.Show("Please fill in all fields correctly.", "Validation", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            EnteredPeople.Add(new Person
            {
                FirstName = FirstName,
                LastName = LastName,
                Age = Age.Value
            });

           
            FirstName = LastName = "";
            Age = null;
            OnPropertyChanged(nameof(FirstName));
            OnPropertyChanged(nameof(LastName));
            OnPropertyChanged(nameof(Age));
        }

        private void RemovePerson(object param)
        {
            if (param is Person person && EnteredPeople.Contains(person))
            {
                EnteredPeople.Remove(person);
            }
        }

        private void Submit()
        {
            if (NumberOfPeople <= 0 || EnteredPeople.Count != NumberOfPeople)
            {
                MessageBox.Show($"You have entered {EnteredPeople.Count} out of {NumberOfPeople} people.", "Validation", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (StartDate == null || EndDate == null)
            {
                MessageBox.Show("Please select both start and end dates.", "Validation", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var newRequest = new TourRequest
            {
                City = City,
                Country = Country,
                Description = Description,
                Language = Language,
                NumberOfPeople = NumberOfPeople,
                StartDate = StartDate.Value,
                EndDate = EndDate.Value,
                PeopleInfo = new List<Person>(EnteredPeople)
            };

            TourRequestRepository.AddRequest(newRequest);
            MessageBox.Show("Request created successfully!", "Success", MessageBoxButton.OK, MessageBoxImage.Information);

            CloseAction?.Invoke();
        }

        
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
    }
}
