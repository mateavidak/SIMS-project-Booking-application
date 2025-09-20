using BookingApp.Domain.IRepositories;
using BookingApp.Domain.Models;
using BookingApp.Repositories;
using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows.Input;

namespace BookingApp.ViewModel.Tourist
{
    public class CreateTourRequestViewModel : BaseViewModel
    {
        private readonly ITourRequestRepository _tourRequestRepository;

        public ObservableCollection<string> Tourists { get; set; }
        public string NewTourist { get; set; }

        public ICommand AddPersonCommand { get; }
        public ICommand RemovePersonCommand { get; }
        public ICommand SubmitCommand { get; }

        public Action CloseAction { get; set; }

        public CreateTourRequestViewModel()
        {
            _tourRequestRepository = new TourRequestRepository(); 
            Tourists = new ObservableCollection<string>();

            AddPersonCommand = new RelayCommand(_ => AddPerson());
            SubmitCommand = new RelayCommand(_ => Submit());
            RemovePersonCommand = new RelayCommand(param => RemovePerson(param));
        }

        private void AddPerson()
        {
            if (!string.IsNullOrWhiteSpace(NewTourist))
            {
                Tourists.Add(NewTourist);
                NewTourist = string.Empty;
                OnPropertyChanged(nameof(NewTourist));
            }
        }

        private void RemovePerson(object param)
        {
            if (param is string tourist && Tourists.Contains(tourist))
            {
                Tourists.Remove(tourist);
            }
        }

        private void Submit()
        {/*
            var newRequest = new TourRequest
            {
                City = "Belgrade",
                Country = "Serbia",
                Description = "Some description",   
                Language = "English",
                NumberOfPeople = Tourists.Count,
                PeopleInfo = Tourists.Select(t => new Tourists { FirstName = t.Split(' ')[0], LastName = t.Split(' ')[1] }).ToList(),
                StartDate = DateTime.Now.AddDays(7),
                EndDate = DateTime.Now.AddDays(10),
                Status = "pending",
                CreatedAt = DateTime.Now
            };

            _tourRequestRepository.AddRequest(newRequest);*/
        }

    }
}
