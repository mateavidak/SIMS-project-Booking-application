using BookingApp.Domain.Models;
using BookingApp.Services;
using BookingApp.Services.DTO;
using BookingApp.View.Guest;
using BookingApp.ViewModel.Guide;
using BookingApp.ViewModel.Tourist;
using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows.Input;

namespace BookingApp.ViewModel.Guest
{
    public class SearchForumsViewModel : BaseViewModel
    {
        private readonly ForumService _forumService;
        public ICommand GoBackCommand { get; }
        public ICommand OpenDrawerCommand { get; }
        public ICommand OpenForumCommand { get; }
        private readonly User _currentUser;


        public event Action GoBackRequested;

        public event Action DrawerRequested;
        public ObservableCollection<ForumDTO> Forums { get; set; }
        public string Query { get; }

        public SearchForumsViewModel(string query, ForumService forumService, User currentUser)
        {
            _forumService = forumService;
            _currentUser = currentUser;
            Query = query;

            var allForums = _forumService.GetAll();

            var normalizedQuery = query?.Trim().ToLower() ?? "";

            var results = string.IsNullOrWhiteSpace(normalizedQuery)
                ? allForums
                : allForums.Where(f => !string.IsNullOrEmpty(f.LocationName) &&
                                       f.LocationName.ToLower().Contains(normalizedQuery));


            Forums = new ObservableCollection<ForumDTO>(results);
            GoBackCommand = new RelayCommand<object?>(_ => GoBackRequested?.Invoke());
            OpenDrawerCommand = new RelayCommand<object?>(_ => DrawerRequested?.Invoke());
            OpenForumCommand = new RelayCommand<object?>(OpenForum);
        }

        private void OpenForum(object? p)
        {
            if (p is not int forumId) return;
            var frame = ((MobileAppWindow)System.Windows.Application.Current.MainWindow).MainFrame;
            frame.Navigate(new ForumDetailsPage(forumId, _forumService, _currentUser));
        }
    }
}
