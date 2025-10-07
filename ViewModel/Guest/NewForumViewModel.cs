using BookingApp.Domain.Models;
using BookingApp.Services;
using BookingApp.Services.DTO;
using BookingApp.ViewModel.Guide;
using BookingApp.ViewModel.Tourist;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Input;

namespace BookingApp.ViewModel.Guest
{
    public class NewForumViewModel : BaseViewModel
    {
        private readonly User _currentUser;
        private readonly ForumService _forumService;
        private readonly LocationService _locationService;

        public List<LocationDTO> AvailableLocations { get; }
        public LocationDTO SelectedLocation { get; set; }
        public string Comment { get; set; }

        public ICommand PostCommand { get; }
        public ICommand OpenDrawerCommand { get; }
        public ICommand GoBackCommand { get; }

        public event Action GoBackRequested;
        public event Action DrawerRequested;



        public NewForumViewModel(User user, ForumService forumService, LocationService locationService)
        {
            _currentUser = user;
            _forumService = forumService;
            _locationService = locationService;

            AvailableLocations = _locationService.GetAll()
                .Select(l => new LocationDTO(l))
                .ToList();

            PostCommand = new RelayCommand<object?>(_ => Post());
            GoBackCommand = new RelayCommand<object?>(_ => GoBackRequested?.Invoke());
            OpenDrawerCommand = new RelayCommand<object?>(_ => DrawerRequested?.Invoke());
        }

        private void Post()
        {
            if (SelectedLocation == null || string.IsNullOrWhiteSpace(Comment))
            {
                MessageBox.Show("Please select a location and write a comment.",
                                "Validation Error",
                                MessageBoxButton.OK,
                                MessageBoxImage.Warning);
                return;
            }

            var result = MessageBox.Show(
                $"Are you sure you want to open a forum for {SelectedLocation.DisplayName}?",
                "Confirm Forum Post",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (result != MessageBoxResult.Yes)
                return;

            _forumService.Create(SelectedLocation.Id, Comment, _currentUser.Username);

            MessageBox.Show($"Forum opened for {SelectedLocation.DisplayName}!",
                            "Success",
                            MessageBoxButton.OK,
                            MessageBoxImage.Information);

            GoBackRequested?.Invoke();
        }

    }
}
